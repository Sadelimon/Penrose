using Penrose.Core.Models;
using Penrose.Data.Demo;
using Penrose.Data.Takip;
using static Penrose.Tests.TestVerisi;

namespace Penrose.Tests;

public class YeniBolumServisiTests
{
    private static readonly DateTimeOffset Simdi = new(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);

    private static (YeniBolumServisi, SahteTmdb, BellekUserDataService) Kur()
    {
        var tmdb = new SahteTmdb();
        tmdb.Diziler[1] = new Dizi { TmdbId = 1, Baslik = "İzlenen", Sezonlar = [S(1, B(1, 1, Bugun.AddDays(-20)), B(1, 2, Bugun.AddDays(-2)), B(1, 3, Bugun.AddDays(5)))] };
        tmdb.Diziler[2] = new Dizi { TmdbId = 2, Baslik = "Listede", Sezonlar = [S(1, B(1, 1, Bugun.AddDays(-1)), B(1, 2, Bugun.AddDays(3)))] };
        tmdb.Detaylar["movie_3"] = new YapimDetay(new Film { TmdbId = 3, Baslik = "Vizyon", Tarih = Bugun.AddDays(10) }, [], [], [], []);
        var veri = new BellekUserDataService();
        return (new YeniBolumServisi(tmdb, veri, new SahteZaman(Simdi)), tmdb, veri);
    }

    private static readonly KutuphaneKaydi[] Kutuphane =
    [
        new() { TmdbId = 1, Tip = MedyaTipi.Dizi, Baslik = "İzlenen", Durum = IzlemeDurumu.Izleniyor },
        new() { TmdbId = 2, Tip = MedyaTipi.Dizi, Baslik = "Listede", Durum = IzlemeDurumu.Izlenecek },
        new() { TmdbId = 3, Tip = MedyaTipi.Film, Baslik = "Vizyon", Durum = IzlemeDurumu.Izlenecek },
    ];

    [Fact]
    public async Task Yalniz_izlenen_dizilerin_yeni_bolumlerini_bulur_ve_kontrol_zamanini_yazar()
    {
        var (s, _, veri) = Kur();
        await veri.BolumleriIsaretleAsync(1, [new(1, 1)], true);

        var yeni = await s.KontrolEtAsync(Kutuphane);

        var b = Assert.Single(yeni);
        Assert.Equal(("İzlenen", "S1B2"), (b.Dizi.Baslik, b.Bolum.Kod));
        Assert.Equal(Simdi.ToUnixTimeMilliseconds(), await veri.SonYeniBolumKontroluAsync());
    }

    [Fact]
    public async Task Yaklasanlar_izlenecek_dizi_ve_filmleri_de_kapsar()
    {
        var (s, _, _) = Kur();

        var liste = await s.YaklasanlarAsync(Kutuphane);

        Assert.Equal(["Listede", "İzlenen", "Vizyon"], liste.Select(e => e.Baslik));
        Assert.Equal("Vizyon", liste[^1].Altyazi);
    }

    [Fact]
    public async Task Dizi_alinamazsa_kontrol_zamani_ilerlemez()
    {
        var (s, tmdb, veri) = Kur();
        tmdb.Diziler.Remove(1);   // TMDB zaman aşımı gibi: dizi getirilemiyor
        await veri.SonYeniBolumKontroluYazAsync(123);

        await s.KontrolEtAsync(Kutuphane);

        Assert.Equal(123, await veri.SonYeniBolumKontroluAsync());
    }
}
