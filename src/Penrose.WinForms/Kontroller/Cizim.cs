using System.Drawing.Drawing2D;
using DevExpress.Utils.Svg;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Özel çizim yardımcıları.</summary>
public static class Cizim
{
    /// <summary>Metin tek satırda sığana kadar punto küçültülmüş yazı tipi (en az <paramref name="enKucuk"/>).</summary>
    public static Font Sigdir(Graphics g, string metin, Func<float, Font> yaziTipi, float punto, float enKucuk, float genislik)
    {
        var f = yaziTipi(punto);
        while (punto > enKucuk && g.MeasureString(metin, f).Width > genislik)
        {
            f.Dispose();
            f = yaziTipi(punto = Math.Max(enKucuk, punto - 1));
        }
        return f;
    }

    public static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
    {
        var p = new GraphicsPath();
        if (yaricap <= 0) { p.AddRectangle(r); return p; }
        var d = yaricap * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void Kaliteli(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    }

    public static Image SvgResim(SvgImage svg, int boyut)
    {
        var bmp = SvgBitmap.Create(svg);
        return bmp.Render(null, boyut / (float)Math.Max(1, svg.Width));
    }

    /// <summary>
    /// Visual Studio tasarımcısında, içeriği çalışırken gelen kontrollerin yerini kesikli çerçeve ve adıyla gösterir.
    /// Uygulama çalışırken hiçbir şey çizmez ve false döner.
    /// </summary>
    public static bool TasarimYazisi(Control k, Graphics g)
    {
        if (k.Site?.DesignMode != true) return false;
        var alan = k.ClientRectangle;
        using var kalem = new Pen(PenroseTheme.Cizgi) { DashStyle = DashStyle.Dash };
        g.DrawRectangle(kalem, 0, 0, alan.Width - 1, alan.Height - 1);
        using var yazi = PenroseTheme.Govde(11f);
        using var firca = new SolidBrush(PenroseTheme.Ikincil);
        using var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(k.GetType().Name, yazi, firca, alan, orta);
        return true;
    }

    /// <summary>Görseli hedef alana "cover" kipinde (kırparak, oranı koruyarak) çizer.</summary>
    public static void Kapla(Graphics g, Image resim, RectangleF hedef)
    {
        var oran = Math.Max(hedef.Width / resim.Width, hedef.Height / resim.Height);
        var w = hedef.Width / oran; var h = hedef.Height / oran;
        var kaynak = new RectangleF((resim.Width - w) / 2, (resim.Height - h) / 2, w, h);
        g.DrawImage(resim, hedef, kaynak, GraphicsUnit.Pixel);
    }
}
