using Penrose.Core.Models;

namespace Penrose.Tests;

public class BolumAnahtariTests
{
    [Fact]
    public void FirebaseAdi_s_e_bicimindedir() =>
        Assert.Equal("s10_e12", new BolumAnahtari(10, 12).FirebaseAdi);

    [Fact]
    public void Coz_gecerli_adi_cozer() =>
        Assert.Equal(new BolumAnahtari(10, 12), BolumAnahtari.Coz("s10_e12"));

    [Theory]
    [InlineData("x")]
    [InlineData("s1e2")]
    [InlineData("s_e")]
    [InlineData("")]
    public void Coz_gecersiz_adda_null(string ad) => Assert.Null(BolumAnahtari.Coz(ad));

    [Fact]
    public void Yapim_anahtari_tip_ve_id_icerir()
    {
        Assert.Equal("movie_1399", new Film { TmdbId = 1399, Baslik = "x" }.Anahtar);
        Assert.Equal("tv_1399", new Dizi { TmdbId = 1399, Baslik = "x" }.Anahtar);
    }
}
