using DevExpress.XtraSplashScreen;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>DevExpress SplashScreen: logo ve yükleniyor metni.</summary>
public sealed partial class AcilisEkrani : SplashScreen
{
    public AcilisEkrani()
    {
        PenroseTheme.Uygula();
        InitializeComponent();
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var arka = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle, PenroseTheme.Phthalo, PenroseTheme.Zemin, 45f);
        e.Graphics.FillRectangle(arka, ClientRectangle);
    }

    protected override void OnPaint(PaintEventArgs e) => OnPaintBackground(e);
}
