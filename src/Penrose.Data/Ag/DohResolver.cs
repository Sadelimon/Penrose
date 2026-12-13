using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;

namespace Penrose.Data.Ag;

/// <summary>
/// DNS-over-HTTPS çözümleyici. Bazı ağlarda TMDB alan adları DNS seviyesinde engellendiği
/// (127.0.0.1'e yönlendirildiği) için TMDB adları şifreli DNS ile çözülür.
/// </summary>
public sealed class DohResolver(HttpClient dohIstemcisi)
{
    private static readonly string[] Saglayicilar =
    [
        "https://1.1.1.1/dns-query?name={0}&type=A",
        "https://8.8.8.8/resolve?name={0}&type=A",
    ];

    private readonly ConcurrentDictionary<string, (IPAddress[] Ipler, DateTime Bitis)> _onbellek = new();

    public static bool DohGerekir(string host) =>
        host.EndsWith("themoviedb.org", StringComparison.OrdinalIgnoreCase)
        || host.EndsWith("tmdb.org", StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<IPAddress> CevabiCoz(string json) => CevabiCozTtl(json).Ipler;

    private static (IReadOnlyList<IPAddress> Ipler, int Ttl) CevabiCozTtl(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("Answer", out var cevaplar)) return ([], 0);
        var ipler = new List<IPAddress>();
        var ttl = int.MaxValue;
        foreach (var c in cevaplar.EnumerateArray())
        {
            if (c.GetProperty("type").GetInt32() != 1) continue;
            if (IPAddress.TryParse(c.GetProperty("data").GetString(), out var ip))
            {
                ipler.Add(ip);
                ttl = Math.Min(ttl, c.TryGetProperty("TTL", out var t) ? t.GetInt32() : 300);
            }
        }
        return (ipler, ipler.Count == 0 ? 0 : ttl);
    }

    public async Task<IPAddress[]> CozAsync(string host, CancellationToken ct)
    {
        if (_onbellek.TryGetValue(host, out var kayit) && kayit.Bitis > DateTime.UtcNow) return kayit.Ipler;

        foreach (var sablon in Saglayicilar)
        {
            try
            {
                using var istek = new HttpRequestMessage(HttpMethod.Get, string.Format(sablon, host));
                istek.Headers.Accept.ParseAdd("application/dns-json");
                using var yanit = await dohIstemcisi.SendAsync(istek, ct);
                if (!yanit.IsSuccessStatusCode) continue;
                var (ipler, ttl) = CevabiCozTtl(await yanit.Content.ReadAsStringAsync(ct));
                if (ipler.Count == 0) continue;
                var dizi = ipler.ToArray();
                _onbellek[host] = (dizi, DateTime.UtcNow.AddSeconds(Math.Max(60, ttl)));
                return dizi;
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException && !ct.IsCancellationRequested)
            {
                // Sıradaki sağlayıcıyı dene.
            }
        }

        return await Dns.GetHostAddressesAsync(host, ct);
    }
}
