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
