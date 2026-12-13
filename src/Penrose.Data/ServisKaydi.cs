using Microsoft.Extensions.DependencyInjection;
using Penrose.Core.Servisler;
using Penrose.Data.Ag;
using Penrose.Data.Ayarlar;
using Penrose.Data.Firebase;
using Penrose.Data.Tmdb;

namespace Penrose.Data;

public static class ServisKaydi
{
    /// <summary>Veri katmanı servislerini (TMDB, Firebase, oturum) tekil olarak kaydeder.</summary>
    public static IServiceCollection AddPenroseData(this IServiceCollection s, PenroseAyarlari ayar, bool demo = false)
    {
        var genel = HttpClientFabrikasi.GenelIstemci();
        var tmdbIstemcisi = HttpClientFabrikasi.TmdbIstemcisi(new DohResolver(genel));

        s.AddSingleton(ayar);
        s.AddSingleton<ISessionStore>(_ => new DpapiSessionStore());
        s.AddSingleton<ITmdbService>(_ => new TmdbService(tmdbIstemcisi, ayar));
        if (demo)
        {
            s.AddSingleton<IAuthService, Demo.DemoAuthService>();
            s.AddSingleton<IUserDataService>(_ => Demo.BellekUserDataService.DemoIle(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
        }
        else
        {
            s.AddSingleton<IAuthService>(sp => new FirebaseAuthService(genel, ayar, sp.GetRequiredService<ISessionStore>()));
            s.AddSingleton<IUserDataService>(sp => new FirebaseUserDataService(genel, ayar, sp.GetRequiredService<IAuthService>()));
        }
        s.AddSingleton<Takip.TakipServisi>();
        s.AddSingleton(sp => new Takip.YeniBolumServisi(sp.GetRequiredService<ITmdbService>(), sp.GetRequiredService<IUserDataService>()));
        s.AddSingleton(sp => new Oneriler.OneriServisi(sp.GetRequiredService<ITmdbService>()));
        // Görseller de TMDB'den geldiği için aynı DoH istemcisi kullanılır.
        s.AddKeyedSingleton("tmdb", tmdbIstemcisi);
        return s;
    }
}
