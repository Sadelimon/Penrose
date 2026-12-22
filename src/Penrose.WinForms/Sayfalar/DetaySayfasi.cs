using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Kontroller.Detay;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Film/dizi detayı: başlık, eylemler (durum, favori, puan), özet, bölüm ızgarası, oyuncular, benzerler.</summary>
public sealed partial class DetaySayfasi : SayfaTemeli
{
    private sealed record Secenek(string Metin, IzlemeDurumu? Durum)
    {
        public override string ToString() => Metin;
    }

    private readonly ITmdbService _tmdb;
    private readonly IUserDataService _veri;
    private readonly UygulamaDurumu _durum;
    private readonly Navigasyon _nav;

    private Yapim? _yapim;
    private Dizi? _dizi;
    private HashSet<BolumAnahtari> _izlenenler = [];
    private bool _dolduruluyor;
    private int _surum;

    public DetaySayfasi(ITmdbService tmdb, IUserDataService veri, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _tmdb = tmdb; _veri = veri; _durum = durum; _nav = nav;
        InitializeComponent();
        _baslik.Bagla(tmdb, gorseller);
        _bolumPaneli.Bagla(tmdb, gorseller);
        _oyuncular.Bagla(tmdb, gorseller);
        _benzerler.Bagla(tmdb, gorseller);

        _izgara.BolumSecildi += b => BolumPaneliniGuncelle(b);
        _izgara.IsaretlemeIstendi += (liste, izlendi) => izlendi ? IsaretleAsync(liste, []) : IsaretleAsync([], liste);
        _izgara.BurayaKadarIstendi += b => _ = BurayaKadarAsync(b);
        _bolumPaneli.IzleTiklandi += (b, izlendi) => _ = izlendi ? IsaretleAsync([b.Anahtar], []) : IsaretleAsync([], [b.Anahtar]);
        _bolumPaneli.BurayaKadarTiklandi += b => _ = BurayaKadarAsync(b);
        _izgara.Resize += (_, _) => BolumAlaniniYerlestir();
        _benzerler.Secildi += y => _ = _nav.DetayaGitAsync(y);
        _kaydirma.Resize += (_, _) => Genislikleri();

        _durumKutusu.SelectedIndexChanged += async (_, _) => { if (!_dolduruluyor) await DurumSecildiAsync(); };
        _favori.CheckedChanged += async (_, _) => { if (!_dolduruluyor) await KaydiDegistirAsync(k => k.Favori = _favori.Checked, varsayilan: IzlemeDurumu.Izlenecek); };
        _puan.EditValueChanged += async (_, _) =>
        {
            if (_dolduruluyor || _yapim is null) return;
            var deger = Convert.ToInt32(_puan.Rating);
            await KaydiDegistirAsync(k => k.Puan = deger == 0 ? null : deger,
                varsayilan: _yapim.Tip == MedyaTipi.Film ? IzlemeDurumu.Izlendi : IzlemeDurumu.Izleniyor);
        };
    }

    public override string Baslik => (_yuklenen ?? _yapim)?.Baslik ?? "Detay";
    private Yapim? _yuklenen;   // yüklemesi süren yapım (yalnız başlık için)

    private static DateOnly Bugun => DateOnly.FromDateTime(DateTime.Now);

    private int IcGenislik => Math.Max(700, _kaydirma.ClientSize.Width - 20);

    private void Genislikleri()
    {
        var w = IcGenislik;
        _baslik.Width = w;
        OzetiBoyutla();
        _ilerlemeCubugu.Width = Math.Min(w - 4, 600);
        _bolumAlani.Width = w;
        _oyuncular.Width = w;
        _benzerler.Width = w;
        _izgara.Width = w - BolumPaneli.Genislik - 24;
        BolumAlaniniYerlestir();
    }

    /// <summary>Özet, sayfa genişliğinde satır kaydırır; yüksekliği metne göre ayarlanır.</summary>
    private void OzetiBoyutla()
    {
        var w = Math.Min(IcGenislik - 4, 980);
        var olcu = TextRenderer.MeasureText(_ozet.Text, _ozet.Appearance.Font, new Size(w - 6, 0), TextFormatFlags.WordBreak);
        _ozet.Size = new Size(w, olcu.Height + 4);
    }

    private void BolumAlaniniYerlestir()
    {
        _izgara.Location = new Point(0, 0);
        _bolumPaneli.Location = new Point(_bolumAlani.Width - BolumPaneli.Genislik, 0);
        _bolumAlani.Height = Math.Max(_izgara.Height, _bolumPaneli.Height);
    }

    public override async Task YukleAsync(object? parametre)
    {
        if (parametre is not Yapim y) return;
        var surum = ++_surum;
        _yuklenen = y;
        // Yükleme bitene (ya da başarısız olana) kadar eylemler eski yapıma yazmasın.
        _yapim = null;
        _dizi = null;
        Genislikleri();
        Yukleniyor(true);
        try
        {
            var detayGorev = _tmdb.DetayAsync(y.Tip, y.TmdbId);
            var diziGorev = y.Tip == MedyaTipi.Dizi ? _tmdb.DiziTumSezonlarAsync(y.TmdbId) : Task.FromResult<Dizi>(null!);
            var izlenenGorev = y.Tip == MedyaTipi.Dizi ? IzlenenleriGetirAsync(y.TmdbId) : Task.FromResult(new HashSet<BolumAnahtari>());
            await Task.WhenAll(detayGorev, diziGorev, izlenenGorev);
            if (surum != _surum) return;

            var detay = detayGorev.Result;
            _yapim = detay.Yapim;
            _yuklenen = null;
            _dizi = diziGorev.Result;
            _izlenenler = izlenenGorev.Result;

            _ = _baslik.DoldurAsync(detay);
            EylemleriDoldur();
            _ozet.Text = string.IsNullOrWhiteSpace(detay.Yapim.Ozet) ? "Bu yapım için özet bulunmuyor." : detay.Yapim.Ozet;
            OzetiBoyutla();

            var diziMi = _dizi is not null;
            _bolumlerBaslik.Visible = _ilerlemeEtiket.Visible = _ilerlemeCubugu.Visible = _bolumAlani.Visible = diziMi;
            if (_dizi is not null)
            {
                _izgara.Doldur(_dizi.Sezonlar, _izlenenler, Bugun);
                var ilerleme = IlerlemeyiGoster();
                _izgara.Sec(ilerleme.Siradaki ?? _dizi.Sezonlar.Where(s => s.No >= 1).SelectMany(s => s.Bolumler).LastOrDefault());
                BolumAlaniniYerlestir();
            }

            _oyuncuBaslik.Visible = _oyuncular.Visible = detay.Oyuncular.Count > 0;
            _oyuncular.Doldur(detay.Oyuncular);
            _benzerler.Doldur(detay.Oneriler.Concat(detay.Benzerler).DistinctBy(x => x.Anahtar).Take(18));
            _kaydirma.VerticalScroll.Value = 0;
        }
        finally
        {
            Yukleniyor(false);
        }
    }

    private async Task<HashSet<BolumAnahtari>> IzlenenleriGetirAsync(int diziId)
    {
        try { return [.. await _veri.IzlenenBolumlerAsync(diziId)]; }
        catch (PenroseException) { return []; }   // veri yoksa ızgara yine görünür
    }

    private DiziIlerlemesi IlerlemeyiGoster()
    {
        var ilerleme = IlerlemeHesaplayici.Hesapla(_dizi!.Sezonlar, _izlenenler, Bugun);
        _ilerlemeEtiket.Text = $"{ilerleme.Izlenen} / {ilerleme.Yayinlanan} bölüm  ·  %{Math.Floor(ilerleme.Yuzde):0}" +
                               (ilerleme.Toplam > ilerleme.Yayinlanan ? $"  ·  {ilerleme.Toplam - ilerleme.Yayinlanan} bölüm henüz yayınlanmadı" : "");
        _ilerlemeCubugu.Oran = ilerleme.Yuzde / 100.0;
        return ilerleme;
    }

    private void BolumPaneliniGuncelle(Bolum? b) =>
        _bolumPaneli.Goster(b, b is not null && _izlenenler.Contains(b.Anahtar), b?.YayinlandiMi(Bugun) == true);

    private void EylemleriDoldur()
    {
        _dolduruluyor = true;
        try
        {
            var kayit = _durum.Bul(_yapim!.Anahtar);
            _durumKutusu.Properties.Items.Clear();
            foreach (var d in IzlemeDurumuUzanti.Secenekler(_yapim.Tip))
                _durumKutusu.Properties.Items.Add(new Secenek(d.Turkce(), d));
            if (kayit is not null) _durumKutusu.Properties.Items.Add(new Secenek("Listeden çıkar", null));
            _durumKutusu.SelectedItem = kayit?.Durum is { } kd
                ? _durumKutusu.Properties.Items.OfType<Secenek>().FirstOrDefault(s => s.Durum == kd)
                : null;
            _favori.Checked = kayit?.Favori == true;
            _puan.Rating = kayit?.Puan ?? 0;
        }
        finally { _dolduruluyor = false; }
    }

    private async Task DurumSecildiAsync()
    {
        if (_yapim is null || _durumKutusu.SelectedItem is not Secenek s) return;
        if (s.Durum is null)
        {
            if (XtraMessageBox.Show(FindForm(), $"{_yapim.Baslik} listenden çıkarılsın mı? Puan ve favori bilgisi silinir.",
                    "Listeden çıkar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                await GuvenliAsync(() => _durum.SilAsync(_yapim.Anahtar));
            EylemleriDoldur();
            return;
        }
        await KaydiDegistirAsync(k => k.Durum = s.Durum, varsayilan: s.Durum.Value);
    }

    /// <summary>Kaydı (yoksa varsayılan durumla oluşturup) değiştirir ve kaydeder.</summary>
    private async Task KaydiDegistirAsync(Action<KutuphaneKaydi> degistir, IzlemeDurumu varsayilan)
    {
        if (_yapim is null) return;
        var kayit = _durum.Bul(_yapim.Anahtar)?.Kopya() ?? KutuphaneKaydi.Olustur(_yapim, UygulamaDurumu.SimdiMs);   // kopya: kayıt başarısızsa eski hâl kalır
        kayit.Durum ??= varsayilan;
        degistir(kayit);
        await GuvenliAsync(() => _durum.KaydetAsync(kayit));
        EylemleriDoldur();
    }

    private async Task BurayaKadarAsync(Bolum b)
    {
        if (_dizi is not { } dizi) return;
        var d = IlerlemeHesaplayici.BurayaKadarDegisikligi(dizi.Sezonlar, b.Anahtar, _izlenenler, Bugun);
        await IsaretleAsync(d.Isaretle, d.Kaldir);
    }

    private async Task IsaretleAsync(IReadOnlyList<BolumAnahtari> isaretle, IReadOnlyList<BolumAnahtari> kaldir)
    {
        // Zaten izlenmiş bölüm yeniden yazılmaz: izlenme tarihi korunur.
        isaretle = isaretle.Where(a => !_izlenenler.Contains(a)).ToList();
        if (_dizi is not { } dizi || _yapim is not { } yapim || isaretle.Count + kaldir.Count == 0) return;
        var surum = _surum;
        var tamam = await GuvenliAsync(() => _veri.BolumleriGuncelleAsync(dizi.TmdbId, isaretle, kaldir));
        if (!tamam) return;
        if (surum != _surum || !ReferenceEquals(dizi, _dizi))
            return;   // bu arada başka bir yapıma geçildi: kayıt sunucuda, ekrandaki (yeni) diziye dokunma

        _izlenenler.UnionWith(isaretle);
        _izlenenler.ExceptWith(kaldir);
        _izgara.Doldur(_dizi.Sezonlar, _izlenenler, Bugun);
        BolumPaneliniGuncelle(_izgara.Secili);
        var ilerleme = IlerlemeyiGoster();
        _durum.BolumlerDegisti(_dizi.TmdbId, _izlenenler);

        await BolumSonrasiKaydiGuncelleAsync(ilerleme, isaretlendi: isaretle.Count > 0, kaldirildi: kaldir.Count > 0);
    }

    /// <summary>
    /// Bölüm işaretlemek (ya da biten diziden geri almak) diziyi "İzleniyor" yapar; bitmiş dizinin tüm bölümleri izlendiyse "Bitti" önerilir.
    /// </summary>
    private async Task BolumSonrasiKaydiGuncelleAsync(DiziIlerlemesi ilerleme, bool isaretlendi, bool kaldirildi)
    {
        var mevcut = _durum.Bul(_yapim!.Anahtar)?.Kopya();
        if (mevcut is null && !isaretlendi) return;   // listede olmayan dizide yalnız işaret kaldırıldı
        var kayit = mevcut ?? KutuphaneKaydi.Olustur(_yapim, UygulamaDurumu.SimdiMs);
        kayit.Durum = IlerlemeHesaplayici.DurumuGuncelle(kayit.Durum, isaretlendi, kaldirildi);
        var hepsiIzlendi = _dizi!.BittiMi && ilerleme.Yayinlanan > 0 && ilerleme.Izlenen == ilerleme.Yayinlanan;
        if (isaretlendi && hepsiIzlendi && kayit.Durum != IzlemeDurumu.Bitti
            && XtraMessageBox.Show(FindForm(), $"{_dizi.Baslik} dizisinin tüm bölümlerini izledin. \"Bitti\" olarak işaretlensin mi?",
                "Tebrikler!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            kayit.Durum = IzlemeDurumu.Bitti;
        await GuvenliAsync(() => _durum.KaydetAsync(kayit));
        EylemleriDoldur();
    }

    private async Task<bool> GuvenliAsync(Func<Task> is_)
    {
        try { await is_(); return true; }
        catch (PenroseException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
