using System.Net;
using System.Net.Sockets;

namespace Penrose.Data.Ag;

public static class HttpClientFabrikasi
{
    public static readonly TimeSpan ZamanAsimi = TimeSpan.FromSeconds(20);

    /// <summary>TMDB alan adlarını DoH ile çözen istemci (TMDB API ve görselleri için).</summary>
    public static HttpClient TmdbIstemcisi(DohResolver resolver)
    {
        var handler = new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            MaxConnectionsPerServer = 8,
            ConnectCallback = async (ctx, ct) =>
            {
                var host = ctx.DnsEndPoint.Host;
                var ipler = DohResolver.DohGerekir(host)
                    ? await resolver.CozAsync(host, ct)
                    : await Dns.GetHostAddressesAsync(host, ct);
                var soket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                try
                {
                    await soket.ConnectAsync(ipler, ctx.DnsEndPoint.Port, ct);
                    return new NetworkStream(soket, ownsSocket: true);
                }
                catch
                {
                    soket.Dispose();
                    throw;
                }
            },
        };
        return new HttpClient(handler) { Timeout = ZamanAsimi };
    }

    public static HttpClient GenelIstemci() => new(new SocketsHttpHandler
    {
        AutomaticDecompression = DecompressionMethods.All,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    }) { Timeout = ZamanAsimi };
}
