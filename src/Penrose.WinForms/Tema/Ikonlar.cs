using System.Text;
using DevExpress.Utils.Svg;

namespace Penrose.WinForms.Tema;

/// <summary>Uygulamanın SVG ikonları ve logosu. Renkler paletle uyumlu sabit tonlar.</summary>
public static class Ikonlar
{
    private const string Ik = "#8FAA9B";

    private static SvgImage Olustur(string govde, int boyut = 24) =>
        SvgImage.FromStream(new MemoryStream(Encoding.UTF8.GetBytes(
            $"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {boyut} {boyut}" width="{boyut}" height="{boyut}">{govde}</svg>""")));

    private static string Cizgi(string d, string renk = Ik, double kalinlik = 1.8) =>
        $"""<path d="{d}" fill="none" stroke="{renk}" stroke-width="{kalinlik.ToString(System.Globalization.CultureInfo.InvariantCulture)}" stroke-linecap="round" stroke-linejoin="round"/>""";

    /// <summary>Logo: iç içe üç renkli Penrose üçgeni (oynat yönünde). Simge dosyası: penrose.ico.</summary>
    public const string LogoSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100" width="100" height="100">
          <g fill="none" stroke-linecap="round" stroke-linejoin="round">
            <path d="M16 12 L16 88 L84 50 Z" stroke="#4CC38A" stroke-width="7"/>
            <path d="M28 30 L28 70 L64 50 L36 34.5" stroke="#2E8A5E" stroke-width="5.5"/>
            <path d="M38 43 L38 58 L51 50.5" stroke="#D9A94E" stroke-width="5"/>
          </g>
        </svg>
        """;

    public static SvgImage Logo => SvgImage.FromStream(new MemoryStream(Encoding.UTF8.GetBytes(LogoSvg)));

    public static SvgImage AnaSayfa => Olustur(Cizgi("M3 11 L12 4 L21 11 M5 9.5 V20 H10 V14 H14 V20 H19 V9.5"));
    public static SvgImage Takip => Olustur(Cizgi("M8 5 V19 L19 12 Z"));
    public static SvgImage SeninIcin => Olustur(Cizgi("M12 3 L13.8 9.2 L20 11 L13.8 12.8 L12 19 L10.2 12.8 L4 11 L10.2 9.2 Z"));
    public static SvgImage Kesfet => Olustur(Cizgi("M10.5 4 A6.5 6.5 0 1 0 10.5 17 A6.5 6.5 0 1 0 10.5 4 M15.5 15.5 L20 20"));
    public static SvgImage Listeler => Olustur(Cizgi("M8 6 H20 M8 12 H20 M8 18 H20 M4 6 H4.5 M4 12 H4.5 M4 18 H4.5"));
    public static SvgImage Takvim => Olustur(Cizgi("M4 6 H20 V20 H4 Z M4 10 H20 M8 3 V7 M16 3 V7"));
    public static SvgImage Profil => Olustur(Cizgi("M12 4 A4 4 0 1 0 12 12 A4 4 0 1 0 12 4 M4.5 20 C5.5 15.5 18.5 15.5 19.5 20"));
    public static SvgImage Cikis => Olustur(Cizgi("M14 4 H19 V20 H14 M10 8 L6 12 L10 16 M6 12 H16"));
    public static SvgImage Geri => Olustur(Cizgi("M15 5 L8 12 L15 19"));
    public static SvgImage Yenile => Olustur(Cizgi("M19 8 A8 8 0 1 0 20 13 M19 3 V8 H14"));
    public static SvgImage Kalp => Olustur(Cizgi("M12 20 C5 15 3 11.5 3 8.5 A4.5 4.5 0 0 1 12 6.5 A4.5 4.5 0 0 1 21 8.5 C21 11.5 19 15 12 20 Z", "#D9A94E"));
    public static SvgImage Onay => Olustur(Cizgi("M5 12.5 L10 17 L19 7", "#1A1205", 2.4));
}
