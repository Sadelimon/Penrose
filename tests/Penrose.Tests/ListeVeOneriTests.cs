using Penrose.Core.Models;
using Penrose.Core.Oneriler;
using Penrose.Data.Demo;
using Penrose.Data.Oneriler;
using Penrose.Data.Takip;
using static Penrose.Tests.TestVerisi;

namespace Penrose.Tests;

public class KutuphaneYapimTests
{
    [Fact]
    public void Kayit_tipine_gore_yapima_donusur()
    {
        var dizi = new KutuphaneKaydi { TmdbId = 7, Tip = MedyaTipi.Dizi, Baslik = "Dark", PosterYolu = "/p.jpg", TurIdleri = [9648] }.YapimOlustur();
        var film = new KutuphaneKaydi { TmdbId = 8, Tip = MedyaTipi.Film, Baslik = "Başlangıç", SureDakika = 148 }.YapimOlustur();

        var d = Assert.IsType<Dizi>(dizi);
        Assert.Equal((7, "Dark", "/p.jpg"), (d.TmdbId, d.Baslik, d.PosterYolu));
        Assert.Equal([9648], d.TurIdleri);
        Assert.Equal(148, Assert.IsType<Film>(film).SureDakika);
    }
}

public class SiradakiniIzleTests
{
    [Fact]
    public async Task Siradaki_bolumu_isaretler_ve_ilerlemeyi_yeniler()
    {
        var tmdb = new SahteTmdb();
        tmdb.Diziler[1] = new Dizi { TmdbId = 1, Baslik = "A", Sezonlar = [S(1, Yayinda(1, 1), Yayinda(1, 2))] };
        var veri = new BellekUserDataService();
        var servis = new TakipServisi(tmdb, veri);
        var kayit = new KutuphaneKaydi { TmdbId = 1, Tip = MedyaTipi.Dizi, Baslik = "A", Durum = IzlemeDurumu.Izleniyor };
        var d = (await servis.DizileriGetirAsync([kayit], Bugun)).Single();

        var yeni = await servis.SiradakiniIzleAsync(d, Bugun);

        Assert.Equal("S1B2", yeni.Ilerleme.Siradaki?.Kod);
        Assert.Contains(new BolumAnahtari(1, 1), await veri.IzlenenBolumlerAsync(1));
        var guncel = yeni with { Ilerleme = yeni.Ilerleme with { Siradaki = null } };
        Assert.Same(guncel, await servis.SiradakiniIzleAsync(guncel, Bugun));
    }
}

public class OneriServisiTests
{
    private static Dizi D(int id, params int[] turler) => new() { TmdbId = id, Baslik = $"D{id}", TurIdleri = turler, TmdbPuani = 7, OySayisi = 500 };
    private static YapimDetay Detay(Yapim y, params Yapim[] oneriler) => new(y, [], [], oneriler, []);

    [Fact]
    public async Task Tohumlarin_onerilerini_gerekceyle_getirir_ve_onbellege_alir()
    {
        var tmdb = new SahteTmdb();
        tmdb.Detaylar["tv_1"] = Detay(D(1), D(10, 18), D(11, 18));
        tmdb.Trendler.Add(D(50));
        var kutuphane = new[] { new KutuphaneKaydi { TmdbId = 1, Tip = MedyaTipi.Dizi, Baslik = "Dark", Puan = 9, Durum = IzlemeDurumu.Bitti, TurIdleri = [18] } };
        var servis = new OneriServisi(tmdb);

        var sonuc = await servis.GetirAsync(kutuphane);
        Assert.Contains(sonuc, o => o.Yapim.TmdbId == 10 && o.Gerekce == "Dark'ı sevdiğin için");
        Assert.DoesNotContain(sonuc, o => o.Yapim.TmdbId == 1);

        await servis.GetirAsync(kutuphane);
        Assert.Equal(1, tmdb.DetayIstekSayisi);
        await servis.GetirAsync(kutuphane, yenile: true);
        Assert.Equal(2, tmdb.DetayIstekSayisi);
    }

    [Fact]
    public async Task Detayi_alinamayan_tohum_atlanir_kutuphane_bossa_populer_gelir()
    {
        var tmdb = new SahteTmdb();
        tmdb.Trendler.Add(D(50));
        var kayit = new KutuphaneKaydi { TmdbId = 99, Tip = MedyaTipi.Dizi, Baslik = "Yok", Puan = 10, Durum = IzlemeDurumu.Bitti };

        var tohumHatali = await new OneriServisi(tmdb).GetirAsync([kayit]);
        var bos = await new OneriServisi(tmdb).GetirAsync([]);

        Assert.All(bos, o => Assert.Equal(OneriMotoru.PopulerGerekce, o.Gerekce));
        Assert.Contains(bos, o => o.Yapim.TmdbId == 50);
        Assert.NotNull(tohumHatali);
    }
}
