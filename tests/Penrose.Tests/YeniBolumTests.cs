using Penrose.Core.Models;
using Penrose.Core.Takip;
using static Penrose.Tests.TestVerisi;

namespace Penrose.Tests;

public class YeniBolumTests
{
    private static readonly DateTime Simdi = new(2026, 12, 13, 12, 0, 0, DateTimeKind.Utc);

    private static long Ms(DateOnly gun) =>
        new DateTimeOffset(gun.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero).ToUnixTimeMilliseconds();

    private static Dizi DiziIle(params Bolum[] bolumler) =>
        new() { TmdbId = 1, Baslik = "Dizi", Sezonlar = [S(1, bolumler)] };

    [Fact]
    public void Ilk_calistirmada_son_7_gun()
    {
        var dizi = DiziIle(B(1, 1, Bugun.AddDays(-10)), B(1, 2, Bugun.AddDays(-3)));
        var yeni = YeniBolumTespiti.Bul([(dizi, Izlenen())], null, Simdi);

        Assert.Equal(["S1B2"], yeni.Select(y => y.Bolum.Kod));
    }

    [Fact]
    public void Son_kontrolden_sonra_yayinlananlar_yeni()
    {
        var dizi = DiziIle(B(1, 1, Bugun.AddDays(-5)), B(1, 2, Bugun.AddDays(-1)));
        var yeni = YeniBolumTespiti.Bul([(dizi, Izlenen())], Ms(Bugun.AddDays(-2)), Simdi);

        Assert.Equal(["S1B2"], yeni.Select(y => y.Bolum.Kod));
    }

    [Fact]
    public void Izlenmis_bolum_yeni_sayilmaz()
    {
        var dizi = DiziIle(B(1, 1, Bugun.AddDays(-1)));
        Assert.Empty(YeniBolumTespiti.Bul([(dizi, Izlenen((1, 1)))], null, Simdi));
    }

    [Fact]
    public void Gelecek_tarihli_yeni_degil()
    {
        var dizi = DiziIle(B(1, 1, Bugun.AddDays(1)));
        Assert.Empty(YeniBolumTespiti.Bul([(dizi, Izlenen())], null, Simdi));
    }

    [Fact]
    public void Tarihi_null_yok_sayilir()
    {
        var dizi = DiziIle(B(1, 1, null));
        Assert.Empty(YeniBolumTespiti.Bul([(dizi, Izlenen())], null, Simdi));
    }

    [Fact]
    public void Ozel_bolumler_yeni_sayilmaz()
    {
        var dizi = new Dizi { TmdbId = 1, Baslik = "Dizi", Sezonlar = [S(0, B(0, 1, Bugun))] };
        Assert.Empty(YeniBolumTespiti.Bul([(dizi, Izlenen())], null, Simdi));
    }

    [Fact]
    public void Yaklasanlar_60_gun_ve_tarih_sirali()
    {
        var dizi = DiziIle(B(1, 1, Bugun.AddDays(-1)), B(1, 2, Bugun.AddDays(20)), B(1, 3, Bugun.AddDays(5)), B(1, 4, Bugun.AddDays(61)));
        var film = new Film { TmdbId = 9, Baslik = "Film", Tarih = Bugun.AddDays(10) };
        var eskiFilm = new Film { TmdbId = 8, Baslik = "Eski", Tarih = Bugun.AddDays(-10) };

        var sonuc = YeniBolumTespiti.Yaklasanlar([dizi], [film, eskiFilm], Bugun);

        Assert.Equal([Bugun.AddDays(5), Bugun.AddDays(10), Bugun.AddDays(20)], sonuc.Select(e => e.Tarih));
        Assert.Equal("S1B3 · Bölüm 3", sonuc[0].Altyazi);
        Assert.Equal("Vizyon", sonuc[1].Altyazi);
    }
}
