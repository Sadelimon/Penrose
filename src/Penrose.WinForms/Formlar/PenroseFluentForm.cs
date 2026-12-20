using DevExpress.XtraBars.FluentDesignSystem;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>Ana pencerenin tabanı: Fluent tasarım formu + tema ve logo.</summary>
public class PenroseFluentForm : FluentDesignForm
{
    public PenroseFluentForm()
    {
        PenroseTheme.Uygula();
        IconOptions.SvgImage = Ikonlar.Logo;
    }
}
