using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Penrose.WinForms.Altyapi;

/// <summary>TMDB görsellerini indirir; diskte (%LOCALAPPDATA%\Penrose\cache) ve bellekte önbelleğe alır.</summary>
public sealed class GorselYukleyici(HttpClient http)
{
    private const int BellekKapasitesi = 300;
    private readonly string _klasor = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Penrose", "cache");
    private readonly ConcurrentDictionary<string, Task<Image?>> _bekleyen = new();
    private readonly LinkedList<string> _sira = new();
    private readonly Dictionary<string, Image> _bellek = [];
    private readonly Lock _kilit = new();

    /// <summary>Görseli getirir; url null ya da indirilemezse null döner (çağıran yer tutucu çizer).</summary>
    public async Task<Image?> YukleAsync(string? url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        lock (_kilit)
        {
            if (_bellek.TryGetValue(url, out var var))
            {
                _sira.Remove(url);
                _sira.AddFirst(url);
                return var;
            }
        }

        var gorev = _bekleyen.GetOrAdd(url, u => Task.Run(() => IndirAsync(u)));
        var resim = await gorev;
        _bekleyen.TryRemove(url, out _);
        if (resim is not null)
        {
            lock (_kilit)
            {
                if (!_bellek.ContainsKey(url))
                {
                    _bellek[url] = resim;
                    _sira.AddFirst(url);
                    while (_sira.Count > BellekKapasitesi)
                    {
                        var eski = _sira.Last!.Value;
                        _sira.RemoveLast();
                        _bellek.Remove(eski);
                    }
                }
            }
        }
        return resim;
    }

    private async Task<Image?> IndirAsync(string url)
    {
        var dosya = Path.Combine(_klasor, Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(url))) + ".img");
        try
        {
            byte[] veri;
            if (File.Exists(dosya))
            {
                veri = await File.ReadAllBytesAsync(dosya);
            }
            else
            {
                veri = await http.GetByteArrayAsync(url);
                Directory.CreateDirectory(_klasor);
                // Önce geçici dosyaya: uygulama indirme sırasında kapanırsa önbellekte yarım görsel kalmaz.
                var gecici = $"{dosya}.{Guid.NewGuid():N}.tmp";
                await File.WriteAllBytesAsync(gecici, veri);
                File.Move(gecici, dosya, overwrite: true);
            }
            try
            {
                using var ms = new MemoryStream(veri);
                return new Bitmap(Image.FromStream(ms));
            }
            catch (ArgumentException)
            {
                File.Delete(dosya);   // bozuk önbellek: sonraki istekte yeniden indirilir
                return null;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
