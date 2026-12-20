// Penrose kaldırıcı: yalnızca kurulumun yazdığı dosyaları ve bu kuruluma ait kısayolları siler.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Penrose Kaldır")]
[assembly: AssemblyVersion("1.0.0.0")]

internal static class Kaldir
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        var klasor = AppDomain.CurrentDomain.BaseDirectory;
        var liste = Path.Combine(klasor, "kurulum.lst");
        if (!File.Exists(liste)) { MessageBox.Show("Kurulum bilgisi bulunamadı.", "Penrose"); return; }
        if (MessageBox.Show("Penrose bu bilgisayardan kaldırılsın mı?\n\nHesabındaki listelerin silinmez.", "Penrose",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        var exe = Path.Combine(klasor, "Penrose.exe");
        try { File.Delete(exe); }
        catch (Exception) { MessageBox.Show("Penrose açık. Kapatıp yeniden dene.", "Penrose"); return; }

        var ben = Path.GetFileName(Application.ExecutablePath);
        foreach (var ad in File.ReadAllLines(liste).Where(a => !a.Equals(ben, StringComparison.OrdinalIgnoreCase)))
            Sil(Path.Combine(klasor, ad));
        var kisayollar = Path.Combine(klasor, "kisayol.lst");
        if (File.Exists(kisayollar))
            foreach (var yol in File.ReadAllLines(kisayollar).Where(y => Hedefi(y).Equals(exe, StringComparison.OrdinalIgnoreCase)))
                Sil(yol);
        Sil(kisayollar);
        Sil(liste);
        foreach (var alt in Directory.GetDirectories(klasor, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
            BosSil(alt);
        Registry.CurrentUser.DeleteSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Penrose", false);
        MessageBox.Show("Penrose kaldırıldı.", "Penrose");

        // Çalışan exe kendini silemez: kapandıktan sonra kendisi ve (boşsa) klasörü silinir.
        Process.Start(new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & del \"" + Application.ExecutablePath + "\" & cd \\ & rmdir \"" + klasor.TrimEnd('\\') + "\"")
        {
            CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Path.GetTempPath(),
        });
    }

    private static string Hedefi(string kisayol)
    {
        if (!File.Exists(kisayol)) return "";
        dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        return (string)kabuk.CreateShortcut(kisayol).TargetPath;
    }

    private static void Sil(string yol) { try { File.Delete(yol); } catch (Exception) { /* kalan dosya kaldırmayı durdurmasın */ } }

    private static void BosSil(string klasor) { try { Directory.Delete(klasor, false); } catch (Exception) { /* boş değilse kalsın */ } }
}
