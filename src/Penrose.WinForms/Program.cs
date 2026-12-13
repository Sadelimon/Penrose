using DevExpress.XtraEditors;

namespace Penrose.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new XtraForm { Text = "Penrose" });
    }
}
