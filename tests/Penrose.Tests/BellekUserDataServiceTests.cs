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
