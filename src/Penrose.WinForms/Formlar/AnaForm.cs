using DevExpress.XtraEditors;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

public sealed class AnaForm : XtraForm
{
    public bool CikisYapildi { get; private set; }

    public AnaForm()
    {
        Text = "Penrose";
        IconOptions.SvgImage = Ikonlar.Logo;
        ClientSize = new Size(1360, 860);
        StartPosition = FormStartPosition.CenterScreen;
    }
}
