using Penrose.Core.Models;
using Penrose.Data.Ag;
using Penrose.Data.Ayarlar;
using Penrose.Data.Tmdb;

namespace Penrose.Tests;

/// <summary>Gerçek ağa çıkan testler. Varsayılan çalıştırmada hariç: dotnet test --filter Kategori=Canli</summary>
[Trait("Kategori", "Canli")]
public class CanliTests
{
    internal static PenroseAyarlari GercekAyar()
    {
        var klasor = AppContext.BaseDirectory;
        while (klasor is not null && !File.Exists(Path.Combine(klasor, PenroseAyarlari.DosyaAdi)))
            klasor = Path.GetDirectoryName(klasor);
        return PenroseAyarlari.Yukle(klasor ?? throw new InvalidOperationException("appsettings.json yok"));
    }

    [Fact]
    public async Task Tmdb_DoH_ile_trendleri_getirir()
    {
        var http = HttpClientFabrikasi.TmdbIstemcisi(new DohResolver(HttpClientFabrikasi.GenelIstemci()));
        var tmdb = new TmdbService(http, GercekAyar());

        var trendler = await tmdb.TrendlerAsync(null);
        var gorsel = await http.GetAsync(tmdb.GorselUrl(trendler[0].PosterYolu, "w92"));

        Assert.NotEmpty(trendler);
        Assert.True(gorsel.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Tmdb_dizinin_tum_sezonlarini_getirir()
    {
        var http = HttpClientFabrikasi.TmdbIstemcisi(new DohResolver(HttpClientFabrikasi.GenelIstemci()));
        var dizi = await new TmdbService(http, GercekAyar()).DiziTumSezonlarAsync(94997);

        Assert.True(dizi.Sezonlar.Count >= 2);
        Assert.Equal(MedyaTipi.Dizi, dizi.Tip);
    }
}
