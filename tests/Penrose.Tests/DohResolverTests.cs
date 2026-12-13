using System.Net;
using Penrose.Data.Ag;

namespace Penrose.Tests;

public class DohResolverTests
{
    [Fact]
    public void DohCevabi_A_kayitlarini_ayiklar()
    {
        var ipler = DohResolver.CevabiCoz(SahteHttp.Fixture("doh_cevap.json"));

        Assert.Equal(4, ipler.Count);
        Assert.Contains(IPAddress.Parse("3.160.57.82"), ipler);
    }

    [Fact]
    public async Task Ilk_saglayici_basarisizsa_ikinciyi_dener()
    {
        var http = new SahteHttp(r => r.RequestUri!.Host == "1.1.1.1"
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : SahteHttp.Json(SahteHttp.Fixture("doh_cevap.json")));
        var resolver = new DohResolver(new HttpClient(http));

        var ipler = await resolver.CozAsync("api.themoviedb.org", default);

        Assert.Equal(4, ipler.Length);
        Assert.Equal("8.8.8.8", http.Istekler[^1].RequestUri!.Host);
    }

    [Fact]
    public async Task Sonuc_onbellege_alinir()
    {
        var http = new SahteHttp(_ => SahteHttp.Json(SahteHttp.Fixture("doh_cevap.json")));
        var resolver = new DohResolver(new HttpClient(http));

        await resolver.CozAsync("api.themoviedb.org", default);
        await resolver.CozAsync("api.themoviedb.org", default);

        Assert.Single(http.Istekler);
    }

    [Theory]
    [InlineData("api.themoviedb.org", true)]
    [InlineData("image.tmdb.org", true)]
    [InlineData("identitytoolkit.googleapis.com", false)]
    public void Yalniz_TMDB_adlari_DoH_ile_cozulur(string host, bool beklenen) =>
        Assert.Equal(beklenen, DohResolver.DohGerekir(host));
}
