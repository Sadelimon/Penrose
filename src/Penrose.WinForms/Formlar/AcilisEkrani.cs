using DevExpress.XtraSplashScreen;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>DevExpress SplashScreen: logo ve yükleniyor metni.</summary>
public sealed class AcilisEkrani : SplashScreen
{
    private readonly Image _logo = Cizim.SvgResim(Ikonlar.Logo, 96);

    public AcilisEkrani()
    {
        ClientSize = new Size(440, 260);
        ShowIcon = false;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.None;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        using var arka = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle, PenroseTheme.Phthalo, PenroseTheme.Zemin, 45f);
        g.FillRectangle(arka, ClientRectangle);
        g.DrawImage(_logo, 40, 70, 96, 96);
        using var b = PenroseTheme.Baslik(30f);
        using var k = PenroseTheme.Govde(11f);
        using var metin = new SolidBrush(PenroseTheme.Metin);
        using var ik = new SolidBrush(PenroseTheme.Ikincil);
        g.DrawString("Penrose", b, metin, 150, 82);
        g.DrawString("Yükleniyor…", k, ik, 156, 132);
        using var altin = new SolidBrush(PenroseTheme.Altin);
        g.FillRectangle(altin, 0, Height - 4, Width, 4);
    }
}
