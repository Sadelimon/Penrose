using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;
using Penrose.Data.Takip;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Vitrin → İzlemeye devam et → Senin için → Bu hafta.</summary>
public sealed class AnaSayfa : SayfaTemeli
{
    private const int EnFazlaDevam = 6;
    private readonly ITmdbService _tmdb;
    private readonly IUserDataService _veri;
    private readonly TakipServisi _takip;
    private readonly UygulamaDurumu _durum;
    private readonly Navigasyon _nav;
    private readonly GorselYukleyici _gorseller;

    private readonly XtraScrollableControl _kaydirma = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel _yigin = new() { ColumnCount = 1, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.Transparent, Location = Point.Empty };
    private readonly VitrinKontrolu _vitrin;
    private readonly LabelControl _devamBaslik;
    private readonly FlowLayoutPanel _devamAkis = new() { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, BackColor = Color.Transparent };
    private readonly BosDurum _devamBos = new();
    private readonly PosterSirasi _seninIcin;
    private readonly LabelControl _haftaBaslik;
    private readonly FlowLayoutPanel _haftaAkis = new() { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, BackColor = Color.Transparent };
    private readonly LabelControl _haftaBos;

    private Dictionary<int, DiziTakip> _diziler = [];

    public AnaSayfa(ITmdbService tmdb, IUserDataService veri, TakipServisi takip, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _tmdb = tmdb; _veri = veri; _takip = takip; _durum = durum; _nav = nav; _gorseller = gorseller;
        Padding = new Padding(28, 4, 12, 12);

        _vitrin = new VitrinKontrolu(tmdb, gorseller) { Margin = new Padding(0, 0, 0, 26) };
        _vitrin.ListedeMi = y => _durum.Bul(y.Anahtar) is not null;
        _vitrin.Detay += y => _ = _nav.DetayaGitAsync(y);
        _vitrin.TakibeAl += y => _ = TakibeAlAsync(y);

        _devamBaslik = Bolum("İzlemeye Devam Et");
        _devamBos.Height = 130;
        _seninIcin = new PosterSirasi(tmdb, gorseller, "Senin İçin", "Şu sıralar popüler") { Margin = new Padding(0, 10, 0, 10) };
        _seninIcin.Secildi += y => _ = _nav.DetayaGitAsync(y);
        _haftaBaslik = Bolum("Bu Hafta");
        _haftaBos = PenroseTheme.Etiket("Takip ettiğin dizilerde bu hafta yeni bölüm yok.", PenroseTheme.Govde(10.5f), PenroseTheme.Ikincil);
        _haftaBos.Margin = new Padding(2, 0, 0, 20);

        _yigin.Controls.AddRange([_vitrin, _devamBaslik, _devamAkis, _devamBos, _seninIcin, _haftaBaslik, _haftaAkis, _haftaBos]);
        _kaydirma.Controls.Add(_yigin);
        _kaydirma.Resize += (_, _) => Genislikleri();
        Controls.Add(_kaydirma);
        _durum.Degisti += () => { if (!IsDisposed) _vitrin.DurumuYenile(); };
    }

    public override string Baslik => "Ana Sayfa";

    private static LabelControl Bolum(string metin)
    {
        var l = PenroseTheme.Etiket(metin, PenroseTheme.Kalin(14f), PenroseTheme.Metin);
        l.Margin = new Padding(0, 4, 0, 10);
        return l;
    }

    private void Genislikleri()
    {
        var w = Math.Max(600, _kaydirma.ClientSize.Width - 20);
        _vitrin.Width = w;
        _seninIcin.Width = w;
        _devamBos.Width = w;
        _devamAkis.MaximumSize = new Size(w, 0);
        _haftaAkis.MaximumSize = new Size(w, 0);
    }

    public override async Task YukleAsync(object? parametre)
    {
        Genislikleri();
        Yukleniyor(true);
        try
        {
            var trendGorev = TrendlerAsync();
            var takipGorev = _takip.DizileriGetirAsync(
                _durum.Kutuphane.Where(k => k.Durum is IzlemeDurumu.Izleniyor or IzlemeDurumu.Izlenecek), Bugun);
            await Task.WhenAll(trendGorev, takipGorev);

            var trendler = trendGorev.Result;
            _vitrin.Doldur(trendler.Where(t => t.ArkaPlanYolu is not null).Take(5).ToList());
            _seninIcin.Doldur(trendler.OfType<Dizi>().Concat<Yapim>(trendler.OfType<Film>()).Skip(5).Take(18));

            _diziler = takipGorev.Result.ToDictionary(d => d.Dizi.TmdbId);
            DevamDoldur();
            HaftaDoldur();
        }
        finally
        {
            Yukleniyor(false);
        }
    }

    private static DateOnly Bugun => DateOnly.FromDateTime(DateTime.Now);

    private async Task<IReadOnlyList<Yapim>> TrendlerAsync()
    {
        try { return await _tmdb.TrendlerAsync(null); }
        catch (PenroseException ex)
        {
            _devamBos.Goster(ex.Message, "Tekrar dene", () => _ = YukleAsync(null));
            return [];
        }
    }

    private void DevamDoldur()
    {
        _devamAkis.SuspendLayout();
        foreach (Control c in _devamAkis.Controls) c.Dispose();
        _devamAkis.Controls.Clear();

        var yeniDiziler = _durum.YeniBolumler.Select(y => y.Dizi.TmdbId).ToHashSet();
        var izlenenler = _diziler.Values
            .Where(d => d.Kayit.Durum == IzlemeDurumu.Izleniyor)
            .OrderByDescending(d => d.Kayit.Guncellenme)
            .Take(EnFazlaDevam);
        foreach (var d in izlenenler)
        {
            var kart = new DevamKarti(d.Dizi, d.Ilerleme, _tmdb, _gorseller) { YeniVar = yeniDiziler.Contains(d.Dizi.TmdbId) };
            kart.Tiklandi += dizi => _ = _nav.DetayaGitAsync(dizi);
            kart.Izledim += () => IzledimAsync(kart);
            _devamAkis.Controls.Add(kart);
        }
        _devamAkis.ResumeLayout();

        var yeniSayisi = _durum.YeniBolumler.Count;
        _devamBaslik.Text = yeniSayisi > 0 ? $"İzlemeye Devam Et  ·  {yeniSayisi} yeni bölüm" : "İzlemeye Devam Et";
        if (_devamAkis.Controls.Count == 0)
        {
            if (_durum.VeriHatasi is { } hata) _devamBos.Goster(hata);
            else _devamBos.Goster("Takip ettiğin dizi yok — Keşfet'ten başla", "Keşfet'e git", () => _ = _nav.GitAsync(SayfaAdlari.Kesfet));
        }
        else _devamBos.Gizle();
    }

    private async Task IzledimAsync(DevamKarti kart)
    {
        if (!_diziler.TryGetValue(kart.Dizi.TmdbId, out var d) || d.Ilerleme.Siradaki is not { } siradaki) return;
        try
        {
            await _veri.BolumleriIsaretleAsync(d.Dizi.TmdbId, [siradaki.Anahtar], true);
            var izlenen = new HashSet<BolumAnahtari>(d.Izlenenler) { siradaki.Anahtar };
            var yeni = d with { Izlenenler = izlenen, Ilerleme = IlerlemeHesaplayici.Hesapla(d.Dizi.Sezonlar, izlenen, Bugun) };
            _diziler[d.Dizi.TmdbId] = yeni;
            kart.Guncelle(yeni.Ilerleme);
            _durum.BolumlerDegisti(d.Dizi.TmdbId, izlenen);
            kart.YeniVar = _durum.YeniBolumler.Any(y => y.Dizi.TmdbId == d.Dizi.TmdbId);
            await _durum.KaydetAsync(d.Kayit);   // Guncellenme'yi tazeler (sıralama için)
        }
        catch (PenroseException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HaftaDoldur()
    {
        _haftaAkis.SuspendLayout();
        foreach (Control c in _haftaAkis.Controls) c.Dispose();
        _haftaAkis.Controls.Clear();
        var etkinlikler = YeniBolumTespiti.Yaklasanlar(_diziler.Values.Select(d => d.Dizi).ToList(), [], Bugun, gun: 7);
        foreach (var e in etkinlikler.Take(12))
        {
            var kart = new HaftaKarti(e);
            kart.Click += (_, _) => _ = _nav.DetayaGitAsync(e.Yapim);
            _haftaAkis.Controls.Add(kart);
        }
        _haftaAkis.ResumeLayout();
        _haftaBos.Visible = _haftaAkis.Controls.Count == 0;
    }

    private async Task TakibeAlAsync(Yapim y)
    {
        if (_durum.Bul(y.Anahtar) is not null) return;
        var kayit = KutuphaneKaydi.Olustur(y, UygulamaDurumu.SimdiMs);
        kayit.Durum = IzlemeDurumu.Izlenecek;
        try { await _durum.KaydetAsync(kayit); }
        catch (PenroseException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>"Bu hafta" listesindeki küçük tarih kartı.</summary>
    private sealed class HaftaKarti : Control
    {
        private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
        private readonly YaklasanEtkinlik _e;
        private bool _uzerinde;

        public HaftaKarti(YaklasanEtkinlik e)
        {
            _e = e;
            Size = new Size(300, 64);
            Margin = new Padding(0, 0, 12, 12);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            var g = pe.Graphics;
            Cizim.Kaliteli(g);
            using (var z = new SolidBrush(PenroseTheme.Zemin)) g.FillRectangle(z, ClientRectangle);
            using var yol = Cizim.Yuvarlak(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 8);
            using (var b = new SolidBrush(PenroseTheme.Zemin2)) g.FillPath(b, yol);
            using (var k = new Pen(_uzerinde ? PenroseTheme.Altin : PenroseTheme.Cizgi)) g.DrawPath(k, yol);

            var tarih = new RectangleF(8, 8, 48, 48);
            using (var tp = Cizim.Yuvarlak(tarih, 6))
            using (var b = new SolidBrush(PenroseTheme.Phthalo)) g.FillPath(b, tp);
            using var gunF = PenroseTheme.Kalin(15f);
            using var adF = PenroseTheme.Kalin(7.5f);
            using var altin = new SolidBrush(PenroseTheme.Altin);
            using var metin = new SolidBrush(PenroseTheme.Metin);
            using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
            var orta = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(_e.Tarih.ToString("ddd", Tr).ToUpper(Tr), adF, altin, new RectangleF(8, 11, 48, 14), orta);
            g.DrawString(_e.Tarih.Day.ToString(), gunF, metin, new RectangleF(8, 24, 48, 28), orta);

            var tek = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            using var baslikF = PenroseTheme.Kalin(10.5f);
            using var altF = PenroseTheme.Govde(9f);
            g.DrawString(_e.Baslik, baslikF, metin, new RectangleF(66, 12, Width - 76, 20), tek);
            g.DrawString(_e.Altyazi, altF, ikincil, new RectangleF(66, 34, Width - 76, 18), tek);
        }
    }
}
