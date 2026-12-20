using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Avatar (baş harfler), ad, e-posta ve kısa bilgi satırı.</summary>
public sealed class KullaniciKarti : Control
{
    private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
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
