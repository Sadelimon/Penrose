using System.ComponentModel;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Başlık, büyük değer ve alt satırdan oluşan istatistik kutusu.</summary>
public sealed class IstatistikKutusu : Control
{
    private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
    private string _baslik = "";
    private string _deger = "—", _alt = "";

    [Category("Penrose"), DefaultValue(""), Description("Kutunun üst yazısı.")]
    public string Etiket { get => _baslik; set { _baslik = value; Invalidate(); } }

    public IstatistikKutusu()
    {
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
        using var degerF = Cizim.Sigdir(g, _deger, PenroseTheme.Baslik, 22f, 12f, Width - 28);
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
