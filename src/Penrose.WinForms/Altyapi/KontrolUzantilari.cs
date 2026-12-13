namespace Penrose.WinForms.Altyapi;

public static class KontrolUzantilari
{
    /// <summary>Alt kontrolleri kaldırır ve dispose eder. (foreach içinde Dispose koleksiyonu değiştirdiği için önce kopyalanır.)</summary>
    public static void TemizleVeAt(this Control.ControlCollection kontroller)
    {
        var eskiler = kontroller.Cast<Control>().ToArray();
        kontroller.Clear();
        foreach (var c in eskiler) c.Dispose();
    }
}
