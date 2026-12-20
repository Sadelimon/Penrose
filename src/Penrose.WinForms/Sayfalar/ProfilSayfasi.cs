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
public sealed partial class ProfilSayfasi : SayfaTemeli
{
    private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
    private readonly IUserDataService _veri;
    private readonly IAuthService _auth;
    private readonly UygulamaDurumu _durum;

    public ProfilSayfasi(IUserDataService veri, IAuthService auth, UygulamaDurumu durum)
    {
        _veri = veri; _auth = auth; _durum = durum;
        InitializeComponent();
        GrafikTemasi(_turGrafigi, "Tür dağılımı");
        GrafikTemasi(_ayGrafigi, "Son 12 ay · izlenen bölüm + film");
    }

    public override string Baslik => "Profil";

    private static void GrafikTemasi(ChartControl c, string baslik)
    {
        c.Titles.Add(new ChartTitle { Text = baslik, TextColor = PenroseTheme.Metin, Font = PenroseTheme.Kalin(12f), Alignment = StringAlignment.Near, Dock = ChartTitleDockStyle.Top });
        c.Legend.Font = PenroseTheme.Govde(9.5f);
        c.PaletteRepository.Add("Penrose", new Palette("Penrose",
        [
            new PaletteEntry(PenroseTheme.Nane), new PaletteEntry(PenroseTheme.Altin), new PaletteEntry(ColorTranslator.FromHtml("#2E8B62")),
            new PaletteEntry(ColorTranslator.FromHtml("#9AD9B8")), new PaletteEntry(ColorTranslator.FromHtml("#B88A33")), new PaletteEntry(ColorTranslator.FromHtml("#1F6B4A")),
            new PaletteEntry(ColorTranslator.FromHtml("#F0C978")), new PaletteEntry(ColorTranslator.FromHtml("#5E7A6B")), new PaletteEntry(ColorTranslator.FromHtml("#3D5A4A")),
        ]));
        c.PaletteName = "Penrose";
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
}
