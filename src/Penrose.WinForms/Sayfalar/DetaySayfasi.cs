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
public sealed class DetaySayfasi : SayfaTemeli
{
    private sealed record Secenek(string Metin, IzlemeDurumu? Durum)
    {
        public override string ToString() => Metin;
    }

    private readonly ITmdbService _tmdb;
    private readonly IUserDataService _veri;
    private readonly UygulamaDurumu _durum;
    private readonly Navigasyon _nav;

    private readonly XtraScrollableControl _kaydirma = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel _yigin = new() { ColumnCount = 1, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.Transparent };
    private readonly DetayBasligi _baslik;
    private readonly ComboBoxEdit _durumKutusu = new() { Width = 210 };
    private readonly CheckButton _favori = new() { Size = new Size(110, 36), Text = "Favori" };
    private readonly RatingControl _puan = new() { Width = 230, Height = 30 };
    private readonly LabelControl _puanEtiket;
    private readonly LabelControl _ozet;
    private readonly LabelControl _ilerlemeEtiket, _bolumlerBaslik;
    private readonly IlerlemeCubugu _ilerlemeCubugu = new() { Height = 8 };
    private readonly Panel _bolumAlani = new() { BackColor = PenroseTheme.Zemin };
    private readonly BolumIzgarasi _izgara = new();
    private readonly BolumPaneli _bolumPaneli;
    private readonly LabelControl _oyuncuBaslik;
    private readonly OyuncuSirasi _oyuncular;
    private readonly PosterSirasi _benzerler;

    private Yapim? _yapim;
    private Dizi? _dizi;
    private HashSet<BolumAnahtari> _izlenenler = [];
    private bool _dolduruluyor;
    private int _surum;

    public DetaySayfasi(ITmdbService tmdb, IUserDataService veri, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _tmdb = tmdb; _veri = veri; _durum = durum; _nav = nav;
        Padding = new Padding(28, 4, 12, 12);

        _baslik = new DetayBasligi(tmdb, gorseller) { Margin = new Padding(0) };
        _durumKutusu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _durumKutusu.Properties.NullText = "+ Listeye ekle";
        _durumKutusu.Properties.AutoHeight = false;
        _durumKutusu.Height = 36;
        _durumKutusu.Properties.Appearance.Font = PenroseTheme.Kalin(10.5f);
        _durumKutusu.Properties.Appearance.Options.UseFont = true;
        _favori.ImageOptions.Image = Cizim.SvgResim(Ikonlar.Kalp, 18);
        _favori.Font = PenroseTheme.Kalin(10f);
        _favori.AppearancePressed.BackColor = PenroseTheme.Yuzey;
        _favori.AppearancePressed.ForeColor = PenroseTheme.Altin;
        _favori.AppearancePressed.Options.UseBackColor = _favori.AppearancePressed.Options.UseForeColor = true;
        _puan.Properties.ItemCount = 10;
        _puan.Properties.FillPrecision = DevExpress.XtraEditors.RatingItemFillPrecision.Full;
        _puan.Properties.CheckedGlyph = null;
        _puan.Properties.Appearance.BackColor = PenroseTheme.Zemin;
        _puan.Properties.Appearance.Options.UseBackColor = true;
        _puan.Properties.AllowHtmlDraw = DevExpress.Utils.DefaultBoolean.False;
        _puanEtiket = PenroseTheme.Etiket("Puanın", PenroseTheme.Govde(9.5f), PenroseTheme.Ikincil);
        _baslik.Controls.AddRange([_durumKutusu, _favori, _puanEtiket, _puan]);
        _baslik.Resize += (_, _) => EylemleriYerlestir();

        _ozet = PenroseTheme.Etiket("", PenroseTheme.Govde(11f), PenroseTheme.Metin);
        _ozet.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _ozet.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _ozet.Margin = new Padding(2, 0, 0, 22);

        _bolumlerBaslik = Bolum("Bölümler");
        _ilerlemeEtiket = PenroseTheme.Etiket("", PenroseTheme.Govde(10f), PenroseTheme.Ikincil);
        _ilerlemeEtiket.Margin = new Padding(2, 0, 0, 6);
        _ilerlemeCubugu.Margin = new Padding(2, 0, 0, 16);
        _bolumPaneli = new BolumPaneli(tmdb, gorseller);
        _bolumAlani.Controls.Add(_izgara);
        _bolumAlani.Controls.Add(_bolumPaneli);
        _bolumAlani.Margin = new Padding(0, 0, 0, 24);
        _izgara.BolumSecildi += b => BolumPaneliniGuncelle(b);
        _izgara.IsaretlemeIstendi += (liste, izlendi) => IsaretleAsync(liste, izlendi);
        _bolumPaneli.IzleTiklandi += (b, izlendi) => _ = IsaretleAsync([b.Anahtar], izlendi);
        _bolumPaneli.BurayaKadarTiklandi += b => _ = IsaretleAsync(IlerlemeHesaplayici.BurayaKadar(_dizi!.Sezonlar, b.Anahtar, Bugun), true);
        _izgara.Resize += (_, _) => BolumAlaniniYerlestir();

        _oyuncuBaslik = Bolum("Oyuncular");
        _oyuncular = new OyuncuSirasi(tmdb, gorseller) { Margin = new Padding(0, 0, 0, 14) };
        _benzerler = new PosterSirasi(tmdb, gorseller, "Benzer Yapımlar") { Margin = new Padding(0, 0, 0, 10) };
        _benzerler.Secildi += y => _ = _nav.DetayaGitAsync(y);

        _yigin.Controls.AddRange([_baslik, _ozet, _bolumlerBaslik, _ilerlemeEtiket, _ilerlemeCubugu, _bolumAlani, _oyuncuBaslik, _oyuncular, _benzerler]);
        _kaydirma.Controls.Add(_yigin);
        _kaydirma.Resize += (_, _) => Genislikleri();
        Controls.Add(_kaydirma);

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

    private static LabelControl Bolum(string metin)
    {
        var l = PenroseTheme.Etiket(metin, PenroseTheme.Kalin(14f), PenroseTheme.Metin);
        l.Margin = new Padding(0, 4, 0, 10);
        return l;
    }

    private int IcGenislik => Math.Max(700, _kaydirma.ClientSize.Width - 20);

    private void Genislikleri()
    {
        var w = IcGenislik;
        _baslik.Width = w;
        _ozet.Width = Math.Min(w - 4, 980);
        _ilerlemeCubugu.Width = Math.Min(w - 4, 600);
        _bolumAlani.Width = w;
        _oyuncular.Width = w;
        _benzerler.Width = w;
        _izgara.Width = w - BolumPaneli.Genislik - 24;
        BolumAlaniniYerlestir();
    }

    private void BolumAlaniniYerlestir()
    {
        _izgara.Location = new Point(0, 0);
        _bolumPaneli.Location = new Point(_bolumAlani.Width - BolumPaneli.Genislik, 0);
        _bolumAlani.Height = Math.Max(_izgara.Height, _bolumPaneli.Height);
    }

    private void EylemleriYerlestir()
    {
        var a = _baslik.EylemAlani;
        _durumKutusu.Location = new Point(a.X, a.Y + 8);
        _favori.Location = new Point(_durumKutusu.Right + 10, a.Y + 8);
        _puanEtiket.Location = new Point(a.X + 2, a.Y + 58);
        _puan.Location = new Point(a.X - 4, a.Y + 78);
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
        var kayit = _durum.Bul(_yapim.Anahtar) ?? KutuphaneKaydi.Olustur(_yapim, UygulamaDurumu.SimdiMs);
        kayit.Durum ??= varsayilan;
        degistir(kayit);
        await GuvenliAsync(() => _durum.KaydetAsync(kayit));
        EylemleriDoldur();
    }

    private async Task IsaretleAsync(IReadOnlyList<BolumAnahtari> liste, bool izlendi)
    {
        if (_dizi is not { } dizi || _yapim is not { } yapim || liste.Count == 0) return;
        var surum = _surum;
        var tamam = await GuvenliAsync(() => _veri.BolumleriIsaretleAsync(dizi.TmdbId, liste, izlendi));
        if (!tamam) return;
        if (surum != _surum || !ReferenceEquals(dizi, _dizi))
            return;   // bu arada başka bir yapıma geçildi: kayıt sunucuda, ekrandaki (yeni) diziye dokunma

        foreach (var a in liste) { if (izlendi) _izlenenler.Add(a); else _izlenenler.Remove(a); }
        _izgara.Doldur(_dizi.Sezonlar, _izlenenler, Bugun);
        BolumPaneliniGuncelle(_izgara.Secili);
        var ilerleme = IlerlemeyiGoster();
        _durum.BolumlerDegisti(_dizi.TmdbId, _izlenenler);

        // Bölüm işaretlemek diziyi "İzleniyor" yapar; yayınlanmış her şey izlendiyse ve dizi bittiyse "Bitti" öner.
        var kayit = _durum.Bul(_yapim.Anahtar) ?? KutuphaneKaydi.Olustur(_yapim, UygulamaDurumu.SimdiMs);
        if (izlendi && kayit.Durum is null or IzlemeDurumu.Izlenecek) kayit.Durum = IzlemeDurumu.Izleniyor;
        if (izlendi && _dizi.BittiMi && ilerleme.Yayinlanan > 0 && ilerleme.Izlenen == ilerleme.Yayinlanan && kayit.Durum != IzlemeDurumu.Bitti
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

    /// <summary>İnce, yuvarlak köşeli ilerleme çubuğu.</summary>
    private sealed class IlerlemeCubugu : Control
    {
        private double _oran;

        public IlerlemeCubugu() =>
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        public double Oran { get => _oran; set { _oran = Math.Clamp(value, 0, 1); Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Kaliteli(g);
            g.Clear(PenroseTheme.Zemin);
            using var arka = Cizim.Yuvarlak(new RectangleF(0, 0, Width - 1, Height - 1), (Height - 1) / 2f);
            using (var b = new SolidBrush(PenroseTheme.Yuzey)) g.FillPath(b, arka);
            if (_oran <= 0) return;
            using var dolu = Cizim.Yuvarlak(new RectangleF(0, 0, Math.Max(Height, (float)(_oran * (Width - 1))), Height - 1), (Height - 1) / 2f);
            using var n = new SolidBrush(PenroseTheme.Nane);
            g.FillPath(n, dolu);
        }
    }
}
