using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using Penrose.Core.Istatistik;
using Penrose.Core.Metin;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Kullanıcı kartı, dört istatistik kutusu, tür dağılımı (halka) ve aylık izleme (sütun) grafikleri.</summary>
public sealed class ProfilSayfasi : SayfaTemeli
{
    private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
    private readonly IUserDataService _veri;
    private readonly IAuthService _auth;
    private readonly UygulamaDurumu _durum;
    private readonly KullaniciKarti _kart = new() { Dock = DockStyle.Top };
    private readonly TableLayoutPanel _kutular = new() { Dock = DockStyle.Top, Height = 120, ColumnCount = 4, RowCount = 1, BackColor = PenroseTheme.Zemin };
    private readonly IstatistikKutusu _sure = new("Toplam izleme süresi"), _bolum = new("İzlenen bölüm"), _film = new("İzlenen film"), _puan = new("Ortalama puanın");
    private readonly ChartControl _turGrafigi = new() { Dock = DockStyle.Fill };
    private readonly ChartControl _ayGrafigi = new() { Dock = DockStyle.Fill };

    public ProfilSayfasi(IUserDataService veri, IAuthService auth, UygulamaDurumu durum)
    {
        _veri = veri; _auth = auth; _durum = durum;
        for (var i = 0; i < 4; i++) _kutular.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        _kutular.Controls.AddRange([_sure, _bolum, _film, _puan]);
        foreach (Control c in _kutular.Controls) { c.Dock = DockStyle.Fill; c.Margin = new Padding(0, 0, 14, 0); }

        GrafikTemasi(_turGrafigi, "Tür dağılımı");
        GrafikTemasi(_ayGrafigi, "Son 12 ay · izlenen bölüm + film");
        var grafikler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = PenroseTheme.Zemin, Padding = new Padding(0, 18, 0, 0) };
        grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        _turGrafigi.Margin = new Padding(0, 0, 14, 0);
        grafikler.Controls.Add(_turGrafigi, 0, 0);
        grafikler.Controls.Add(_ayGrafigi, 1, 0);

        Controls.Add(grafikler);
        Controls.Add(_kutular);
        Controls.Add(_kart);
    }

    public override string Baslik => "Profil";

    private static void GrafikTemasi(ChartControl c, string baslik)
    {
        c.BackColor = PenroseTheme.Zemin2;
        c.BorderOptions.Visibility = DefaultBoolean.False;
        c.Titles.Add(new ChartTitle { Text = baslik, TextColor = PenroseTheme.Metin, Font = PenroseTheme.Kalin(12f), Alignment = StringAlignment.Near, Dock = ChartTitleDockStyle.Top });
        c.Legend.BackColor = Color.Transparent;
        c.Legend.TextColor = PenroseTheme.Ikincil;
        c.Legend.Font = PenroseTheme.Govde(9.5f);
        c.Legend.Border.Visibility = DefaultBoolean.False;
        c.PaletteRepository.Add("Penrose", new Palette("Penrose",
        [
            new PaletteEntry(PenroseTheme.Nane), new PaletteEntry(PenroseTheme.Altin), new PaletteEntry(ColorTranslator.FromHtml("#2E8B62")),
            new PaletteEntry(ColorTranslator.FromHtml("#9AD9B8")), new PaletteEntry(ColorTranslator.FromHtml("#B88A33")), new PaletteEntry(ColorTranslator.FromHtml("#1F6B4A")),
            new PaletteEntry(ColorTranslator.FromHtml("#F0C978")), new PaletteEntry(ColorTranslator.FromHtml("#5E7A6B")), new PaletteEntry(ColorTranslator.FromHtml("#3D5A4A")),
        ]));
        c.PaletteName = "Penrose";
        c.EmptyChartText.Text = "Henüz veri yok";
        c.EmptyChartText.TextColor = PenroseTheme.Ikincil;
    }

    public override async Task YukleAsync(object? parametre)
    {
        Yukleniyor(true);
        try
        {
            IReadOnlyDictionary<int, IReadOnlyDictionary<Penrose.Core.Models.BolumAnahtari, long>> izlemeler;
            try { izlemeler = await _veri.TumBolumIzlemeleriAsync(); }
            catch (PenroseException) { izlemeler = new Dictionary<int, IReadOnlyDictionary<Penrose.Core.Models.BolumAnahtari, long>>(); }

            var ist = ProfilIstatistikleri.Hesapla(_durum.Kutuphane, izlemeler, _durum.TurAdlari, DateOnly.FromDateTime(DateTime.Now));
            var oturum = _auth.Oturum;
            var ilk = _durum.Kutuphane.Select(k => k.Eklenme).Where(e => e > 0).DefaultIfEmpty(0).Min();
            _kart.Doldur(oturum?.GorunenAd ?? "", oturum?.Eposta ?? "",
                ilk > 0 ? $"İlk kayıt: {DateTimeOffset.FromUnixTimeMilliseconds(ilk).LocalDateTime.ToString("MMMM yyyy", Tr)}" : "Henüz kayıt yok",
                $"{_durum.Kutuphane.Count} yapım · {ist.TakipEdilenDizi} dizi takipte");

            _sure.Ayarla(SureBicimi.Uzun(ist.ToplamDakika), $"{ist.ToplamDakika / 60:N0} saat");
            _bolum.Ayarla(ist.IzlenenBolum.ToString("N0", Tr), $"{ist.TakipEdilenDizi} dizide");
            _film.Ayarla(ist.IzlenenFilm.ToString("N0", Tr), "film");
            _puan.Ayarla(ist.OrtalamaPuan > 0 ? ist.OrtalamaPuan.ToString("0.0", Tr) : "—", "10 üzerinden");

            TurlariCiz(ist.Turler);
            AylariCiz(ist.AylikIzleme);
        }
        finally { Yukleniyor(false); }
    }

    private void TurlariCiz(IReadOnlyList<TurPayi> turler)
    {
        _turGrafigi.Series.Clear();
        if (turler.Count == 0) return;
        var s = new Series("Türler", ViewType.Doughnut);
        var ilk = turler.OrderByDescending(t => t.Adet).Take(8).ToList();
        foreach (var t in ilk) s.Points.Add(new SeriesPoint(t.Tur, t.Adet));
        var diger = turler.Sum(t => t.Adet) - ilk.Sum(t => t.Adet);
        if (diger > 0) s.Points.Add(new SeriesPoint("Diğer", diger));
        var gorunum = (DoughnutSeriesView)s.View;
        gorunum.HoleRadiusPercent = 58;
        gorunum.Border.Visibility = DefaultBoolean.False;
        s.Label.TextPattern = "{VP:p0}";
        s.Label.TextColor = PenroseTheme.Zemin;
        s.Label.BackColor = Color.Transparent;
        s.Label.Border.Visibility = DefaultBoolean.False;
        ((PieSeriesLabel)s.Label).Position = PieSeriesLabelPosition.Inside;
        s.LegendTextPattern = "{A}";
        _turGrafigi.Series.Add(s);
        _turGrafigi.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        _turGrafigi.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
    }

    private void AylariCiz(IReadOnlyList<AylikDeger> aylar)
    {
        _ayGrafigi.Series.Clear();
        var s = new Series("İzleme", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var a in aylar) s.Points.Add(new SeriesPoint(a.Ay.ToString("MMM yy", Tr), a.Adet));
        var gorunum = (BarSeriesView)s.View;
        gorunum.Color = PenroseTheme.Nane;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.Border.Visibility = DefaultBoolean.False;
        gorunum.BarWidth = 0.6;
        s.Label.TextColor = PenroseTheme.Metin;
        s.LabelsVisibility = DefaultBoolean.False;
        _ayGrafigi.Series.Add(s);
        _ayGrafigi.Legend.Visibility = DefaultBoolean.False;
        if (_ayGrafigi.Diagram is XYDiagram d)
        {
            d.DefaultPane.BackColor = PenroseTheme.Zemin2;
            d.DefaultPane.BorderVisible = false;
            d.AxisX.Label.TextColor = d.AxisY.Label.TextColor = PenroseTheme.Ikincil;
            d.AxisX.Color = d.AxisY.Color = PenroseTheme.Cizgi;
            d.AxisY.GridLines.Color = Color.FromArgb(60, PenroseTheme.Cizgi);
            d.AxisY.Visibility = DefaultBoolean.True;
            d.AxisX.Tickmarks.Visible = d.AxisX.Tickmarks.MinorVisible = false;
        }
    }

    /// <summary>Avatar (baş harfler), ad, e-posta ve kısa bilgi satırı.</summary>
    private sealed class KullaniciKarti : Control
    {
        private string _ad = "", _eposta = "", _uyelik = "", _ozet = "";

        public KullaniciKarti()
        {
            Height = 120;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        public void Doldur(string ad, string eposta, string uyelik, string ozet)
        {
            (_ad, _eposta, _uyelik, _ozet) = (ad, eposta, uyelik, ozet);
            Invalidate();
        }

        private string BasHarfler => string.Concat(_ad.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => char.ToUpper(p[0], Tr)));

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Kaliteli(g);
            g.Clear(PenroseTheme.Zemin);
            var daire = new RectangleF(2, 10, 84, 84);
            using (var b = new SolidBrush(PenroseTheme.Phthalo)) g.FillEllipse(b, daire);
            using (var k = new Pen(PenroseTheme.Altin, 2f)) g.DrawEllipse(k, daire);
            using var harfF = PenroseTheme.Baslik(24f);
            using var adF = PenroseTheme.Baslik(20f);
            using var epF = PenroseTheme.Govde(10.5f);
            using var metin = new SolidBrush(PenroseTheme.Metin);
            using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
            using var altin = new SolidBrush(PenroseTheme.Altin);
            g.DrawString(BasHarfler.Length > 0 ? BasHarfler : "?", harfF, altin, daire, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            g.DrawString(_ad, adF, metin, 108, 12);
            g.DrawString(_eposta, epF, ikincil, 110, 50);
            g.DrawString($"{_uyelik}   ·   {_ozet}", epF, ikincil, 110, 72);
        }
    }

    /// <summary>Başlık, büyük değer ve alt satırdan oluşan istatistik kutusu.</summary>
    private sealed class IstatistikKutusu : Control
    {
        private readonly string _baslik;
        private string _deger = "—", _alt = "";

        public IstatistikKutusu(string baslik)
        {
            _baslik = baslik;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        public void Ayarla(string deger, string alt) { _deger = deger; _alt = alt; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Kaliteli(g);
            g.Clear(PenroseTheme.Zemin);
            using var yol = Cizim.Yuvarlak(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 12);
            using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle, PenroseTheme.Zemin2, PenroseTheme.Phthalo, 45f)) g.FillPath(b, yol);
            using (var k = new Pen(PenroseTheme.Cizgi)) g.DrawPath(k, yol);
            using var baslikF = PenroseTheme.Govde(10f);
            using var degerF = PenroseTheme.Baslik(22f);
            using var altF = PenroseTheme.Govde(9f);
            using var metin = new SolidBrush(PenroseTheme.Metin);
            using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
            using var altin = new SolidBrush(PenroseTheme.Altin);
            using var etiketF = PenroseTheme.Kalin(8.5f);
            g.DrawString(_baslik.ToUpper(Tr), etiketF, altin, 18, 16);
            g.DrawString(_deger, degerF, metin, 16, 36);
            g.DrawString(_alt, altF, ikincil, 18, Height - 30);
        }
    }
}
