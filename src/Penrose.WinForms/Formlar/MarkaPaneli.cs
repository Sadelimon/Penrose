using System.Drawing.Drawing2D;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>Giriş/kayıt ekranının sol tarafı: yeşil degrade, logo ve slogan.</summary>
public sealed class MarkaPaneli : Control
{
    private readonly Image _logo = Cizim.SvgResim(Ikonlar.Logo, 120);

    public MarkaPaneli()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        using (var arka = new LinearGradientBrush(ClientRectangle, PenroseTheme.Phthalo, PenroseTheme.Zemin, 60f))
            g.FillRectangle(arka, ClientRectangle);

        // Arka planda soluk, büyük üçgen deseni.
        using (var kalem = new Pen(Color.FromArgb(28, PenroseTheme.Nane), 18f) { LineJoin = LineJoin.Round })
        {
            var w = Width; var h = Height;
            g.DrawPolygon(kalem, [new PointF(w * 0.55f, h * 0.05f), new PointF(w * 0.55f, h * 0.95f), new PointF(w * 1.25f, h * 0.5f)]);
            g.DrawPolygon(kalem, [new PointF(w * 0.68f, h * 0.27f), new PointF(w * 0.68f, h * 0.73f), new PointF(w * 1.05f, h * 0.5f)]);
        }

        var x = 48;
        var y = Height / 2 - 150;
        g.DrawImage(_logo, x, y, 96, 96);
        using var baslik = PenroseTheme.Baslik(34f);
        using var alt = PenroseTheme.Govde(13f);
        using var metin = new SolidBrush(PenroseTheme.Metin);
        using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
        using var altin = new SolidBrush(PenroseTheme.Altin);
        g.DrawString("Penrose", baslik, metin, x - 4, y + 110);
        g.DrawString("Dizini bölüm bölüm takip et,", alt, ikincil, x, y + 170);
        g.DrawString("bir sonraki favorini keşfet.", alt, ikincil, x, y + 194);
        g.FillRectangle(altin, x, y + 236, 48, 3);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _logo.Dispose();
        base.Dispose(disposing);
    }
}
