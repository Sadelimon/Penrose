using Penrose.Core.Models;
using Penrose.Data.Demo;

namespace Penrose.Tests;

public class BellekUserDataServiceTests
{
    [Fact]
    public async Task Kaydet_oku_sil_ve_bolum_isaretleri()
    {
        var s = new BellekUserDataService();
        await s.KaydetAsync(new KutuphaneKaydi { TmdbId = 1, Tip = MedyaTipi.Dizi, Baslik = "Dark", Durum = IzlemeDurumu.Izleniyor });
        await s.BolumleriIsaretleAsync(1, [new(1, 1), new(1, 2)], true);
        await s.BolumleriIsaretleAsync(1, [new(1, 2)], false);
        await s.SonYeniBolumKontroluYazAsync(42);

        Assert.Single(await s.KutuphaneAsync());
        Assert.Equal([new BolumAnahtari(1, 1)], await s.IzlenenBolumlerAsync(1));
        Assert.Single((await s.TumBolumIzlemeleriAsync())[1]);
        Assert.Equal(42, await s.SonYeniBolumKontroluAsync());
        await s.SilAsync("tv_1");
        Assert.Empty(await s.KutuphaneAsync());
    }
}

public class DemoVerisiTests
{
    [Fact]
    public async Task Demo_verisi_izlenen_dizi_ve_bolum_icerir()
    {
        var s = BellekUserDataService.DemoIle(simdiMs: 1_000);
        var kutuphane = await s.KutuphaneAsync();
        Assert.Contains(kutuphane, k => k.Tip == MedyaTipi.Dizi && k.Durum == IzlemeDurumu.Izleniyor);
        Assert.Contains(kutuphane, k => k.Tip == MedyaTipi.Film);
        Assert.NotEmpty(await s.TumBolumIzlemeleriAsync());
    }
}

public class DemoTamamlamaTests
{
    [Fact]
    public async Task Buraya_kadar_hedefleri_gercek_sezonlara_gore_isaretlenir()
    {
        var tmdb = new SahteTmdb();
        tmdb.Diziler[4614] = new Dizi { TmdbId = 4614, Baslik = "NCIS", Sezonlar =
            [TestVerisi.S(1, TestVerisi.Yayinda(1, 1), TestVerisi.Yayinda(1, 2)), TestVerisi.S(2, TestVerisi.Yayinda(2, 1), TestVerisi.Yayinda(2, 2))] };
        var veri = new BellekUserDataService();

        await BellekUserDataService.DemoBolumleriniTamamlaAsync(veri, tmdb, [(4614, new BolumAnahtari(2, 1))], TestVerisi.Bugun);

        Assert.Equal(3, (await veri.IzlenenBolumlerAsync(4614)).Count);
        Assert.DoesNotContain(new BolumAnahtari(2, 2), await veri.IzlenenBolumlerAsync(4614));
    }
}

public class DemoAfisTests
{
    [Fact]
    public async Task Afisi_olmayan_kayitlar_TMDB_afisiyle_tamamlanir()
    {
        var tmdb = new SahteTmdb();
        tmdb.Detaylar["movie_27205"] = new YapimDetay(new Film { TmdbId = 27205, Baslik = "Başlangıç", PosterYolu = "/afis.jpg" }, [], [], [], []);
        var veri = new BellekUserDataService();
        await veri.KaydetAsync(new KutuphaneKaydi { TmdbId = 27205, Tip = MedyaTipi.Film, Baslik = "Başlangıç" });

        await BellekUserDataService.DemoAfisleriniTamamlaAsync(veri, tmdb);

        Assert.Equal("/afis.jpg", Assert.Single(await veri.KutuphaneAsync()).PosterYolu);
    }
}
