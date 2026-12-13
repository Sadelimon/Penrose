using Penrose.Core.Models;
using Penrose.Data.Demo;
using Penrose.Data.Takip;
using static Penrose.Tests.TestVerisi;

namespace Penrose.Tests;

public class TakipServisiTests
{
    [Fact]
    public async Task Dizilerin_ilerlemesini_ve_siradaki_bolumu_hesaplar()
    {
        var tmdb = new SahteTmdb();
        tmdb.Diziler[1] = new Dizi { TmdbId = 1, Baslik = "A", Sezonlar = [S(1, Yayinda(1, 1), Yayinda(1, 2))] };
        tmdb.Diziler[2] = new Dizi { TmdbId = 2, Baslik = "B", Sezonlar = [S(1, Yayinda(1, 1))] };
        var veri = new BellekUserDataService();
        await veri.BolumleriIsaretleAsync(1, [new(1, 1)], true);
        var kayitlar = new[]
        {
            new KutuphaneKaydi { TmdbId = 1, Tip = MedyaTipi.Dizi, Baslik = "A", Durum = IzlemeDurumu.Izleniyor },
            new KutuphaneKaydi { TmdbId = 2, Tip = MedyaTipi.Dizi, Baslik = "B", Durum = IzlemeDurumu.Izleniyor },
        };

        var sonuc = await new TakipServisi(tmdb, veri).DizileriGetirAsync(kayitlar, Bugun);

        var a = sonuc.Single(x => x.Dizi.TmdbId == 1);
        Assert.Equal(50, a.Ilerleme.Yuzde);
        Assert.Equal("S1B2", a.Ilerleme.Siradaki?.Kod);
        Assert.Contains(new BolumAnahtari(1, 1), a.Izlenenler);
        Assert.Equal(0, sonuc.Single(x => x.Dizi.TmdbId == 2).Ilerleme.Izlenen);
    }

    [Fact]
    public async Task Getirilemeyen_dizi_atlanir()
    {
        var tmdb = new SahteTmdb();
        var kayit = new KutuphaneKaydi { TmdbId = 99, Tip = MedyaTipi.Dizi, Baslik = "Yok" };
        Assert.Empty(await new TakipServisi(tmdb, new BellekUserDataService()).DizileriGetirAsync([kayit], Bugun));
    }

    [Fact]
    public async Task Filmler_yok_sayilir()
    {
        var tmdb = new SahteTmdb();
        var film = new KutuphaneKaydi { TmdbId = 5, Tip = MedyaTipi.Film, Baslik = "F" };
        Assert.Empty(await new TakipServisi(tmdb, new BellekUserDataService()).DizileriGetirAsync([film], Bugun));
        Assert.Equal(0, tmdb.DiziIstekSayisi);
    }
}
