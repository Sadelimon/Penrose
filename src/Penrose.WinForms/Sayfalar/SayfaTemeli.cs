using System.ComponentModel;
using DevExpress.XtraEditors;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>
/// Sayfaların ortak tabanı: koyu zemin, iç boşluk ve yükleniyor göstergesi.
/// Soyut değildir: Visual Studio tasarımcısı bir sayfayı açarken taban sınıfın örneğini oluşturur.
/// </summary>
public class SayfaTemeli : XtraUserControl, ISayfa
{
    private IDisposable? _yukleniyor;

    public SayfaTemeli()
    {
        PenroseTheme.Uygula();
        AutoScaleMode = AutoScaleMode.None;
        Appearance.BackColor = PenroseTheme.Zemin;
        Appearance.Options.UseBackColor = true;
        Padding = new Padding(28, 18, 28, 12);
    }

    [Browsable(false)]
    public virtual string Baslik => "";

    public virtual Task YukleAsync(object? parametre) => Task.CompletedTask;

    /// <summary>Sayfanın üstünde DevExpress overlay "yükleniyor" göstergesi.</summary>
    protected void Yukleniyor(bool acik)
    {
        if (acik && _yukleniyor is null && IsHandleCreated && Visible)
            _yukleniyor = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(this, new DevExpress.XtraSplashScreen.OverlayWindowOptions(
                backColor: PenroseTheme.Zemin, opacity: 0.6, fadeIn: false, fadeOut: false));
        else if (!acik && _yukleniyor is not null)
        {
            _yukleniyor.Dispose();
            _yukleniyor = null;
        }
    }
}
