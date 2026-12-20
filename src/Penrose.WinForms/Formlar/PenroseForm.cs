using DevExpress.XtraEditors;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>Formların ortak tabanı: tema ve logo. Tasarımcı formu bu sınıftan açtığı için renkler orada da görünür.</summary>
public class PenroseForm : XtraForm
{
    public PenroseForm()
    {
        PenroseTheme.Uygula();
        IconOptions.SvgImage = Ikonlar.Logo;
    }
}
