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

    /// <summary>Logo: üç tonda üç çubuğun birbirine geçtiği Penrose üçgeni (oynat yönünde). Simge dosyası: penrose.ico.</summary>
    public const string LogoSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100" width="100" height="100">
          <path d="M19.5 92.9 L19.5 95 L19.4 95.7 L19.2 96.3 L18.9 96.9 L18.5 97.5 L17.9 97.9 L17.3 98.2 L16.7 98.4 L16 98.5 L15.3 98.4 L14.7 98.2 L14.1 97.9 L13.5 97.5 L13.1 96.9 L12.9 96.6 Z" fill="#4CC38A"/>
          <path d="M12.5 12 L12.6 11.3 L12.8 10.7 L13.1 10.1 L13.5 9.5 L14.1 9.1 L14.7 8.8 L15.3 8.6 L16 8.5 L16.7 8.6 L17.3 8.8 L17.9 9.1 L18.5 9.5 L18.9 10.1 L19.2 10.7 L19.4 11.3 L19.5 12 L19.5 79.2 L12.5 83.1 Z" fill="#4CC38A"/>
          <path d="M86.6 44.6 L88.4 43.5 L89 43.3 L89.7 43.1 L90.4 43.1 L91.1 43.2 L91.7 43.5 L92.3 43.8 L92.8 44.3 L93.2 44.9 L93.4 45.5 L93.6 46.2 L93.6 46.9 L93.5 47.5 L93.2 48.2 L93.2 48.3 Z" fill="#2E8A5E"/>
          <path d="M17.7 91.1 L17.1 91.3 L16.4 91.5 L15.7 91.5 L15 91.4 L14.4 91.1 L13.8 90.7 L13.3 90.3 L12.9 89.7 L12.7 89.1 L12.5 88.4 L12.5 87.7 L12.6 87 L12.9 86.4 L13.3 85.8 L13.7 85.3 L14.3 84.9 L74.3 51.4 L81.4 55.4 Z" fill="#2E8A5E"/>
          <path d="M10 12.7 L8.2 11.6 L7.6 11.3 L7.1 10.8 L6.8 10.2 L6.5 9.5 L6.4 8.9 L6.4 8.2 L6.6 7.5 L6.8 6.9 L7.2 6.3 L7.7 5.8 L8.3 5.5 L8.9 5.2 L9.6 5.1 L10 5.1 Z" fill="#7FDDB0"/>
          <path d="M85.7 46.9 L86.3 47.3 L86.7 47.8 L87.1 48.4 L87.4 49 L87.5 49.7 L87.5 50.4 L87.3 51.1 L87.1 51.7 L86.7 52.3 L86.2 52.7 L85.6 53.1 L85 53.4 L84.3 53.5 L83.6 53.5 L82.9 53.3 L82.3 53.1 L22 19.4 L22 11.3 Z" fill="#7FDDB0"/>
          <g fill="none" stroke-linecap="round" stroke-linejoin="round">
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
