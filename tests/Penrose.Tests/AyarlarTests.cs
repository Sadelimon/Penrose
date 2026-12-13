using Penrose.Core.Servisler;
using Penrose.Data.Ayarlar;

namespace Penrose.Tests;

public class AyarlarTests
{
    private static string Klasor(string? json)
    {
        var k = Directory.CreateTempSubdirectory("penrose-ayar").FullName;
        if (json is not null) File.WriteAllText(Path.Combine(k, "appsettings.json"), json);
        return k;
    }

    [Fact]
    public void Gecerli_dosya_okunur()
    {
        var a = PenroseAyarlari.Yukle(Klasor("""{"Tmdb":{"ApiKey":"t"},"Firebase":{"ApiKey":"f","DatabaseUrl":"https://x.firebasedatabase.app"}}"""));

        Assert.Equal("t", a.TmdbApiKey);
        Assert.Equal("https://x.firebasedatabase.app/", a.FirebaseDatabaseUrl);
    }

    [Fact]
    public void Dosya_yoksa_anlasilir_hata()
    {
        var ex = Assert.Throws<PenroseException>(() => PenroseAyarlari.Yukle(Klasor(null)));
        Assert.Contains("appsettings.json", ex.Message);
    }

    [Fact]
    public void Yer_tutucu_deger_hatadir()
    {
        var ex = Assert.Throws<PenroseException>(() => PenroseAyarlari.Yukle(Klasor(
            """{"Tmdb":{"ApiKey":"TMDB_API_ANAHTARINIZ"},"Firebase":{"ApiKey":"f","DatabaseUrl":"https://x"}}""")));
        Assert.Contains("Tmdb:ApiKey", ex.Message);
    }
}
