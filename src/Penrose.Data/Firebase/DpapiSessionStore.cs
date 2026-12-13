using System.Security.Cryptography;
using System.Text;
using Penrose.Core.Servisler;

namespace Penrose.Data.Firebase;

/// <summary>"Beni hatırla" refresh token'ını Windows DPAPI ile (yalnızca bu kullanıcı çözebilir) saklar.</summary>
public sealed class DpapiSessionStore(string? dosya = null) : ISessionStore
{
    private readonly string _dosya = dosya ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Penrose", "session.bin");

    private static readonly byte[] Entropi = "Penrose.Oturum.v1"u8.ToArray();

    public void Kaydet(string refreshToken)
    {
        if (!OperatingSystem.IsWindows()) return;
        Directory.CreateDirectory(Path.GetDirectoryName(_dosya)!);
        File.WriteAllBytes(_dosya, ProtectedData.Protect(Encoding.UTF8.GetBytes(refreshToken), Entropi, DataProtectionScope.CurrentUser));
    }

    public string? Oku()
    {
        if (!OperatingSystem.IsWindows() || !File.Exists(_dosya)) return null;
        try
        {
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(_dosya), Entropi, DataProtectionScope.CurrentUser));
        }
        catch (CryptographicException)
        {
            Sil();
            return null;
        }
    }

    public void Sil()
    {
        if (File.Exists(_dosya)) File.Delete(_dosya);
    }
}
