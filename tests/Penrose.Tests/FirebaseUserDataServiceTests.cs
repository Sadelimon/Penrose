using System.Net;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Data.Ayarlar;
using Penrose.Data.Firebase;

namespace Penrose.Tests;

internal sealed class SahteAuth : IAuthService
{
    public int YenilemeSayisi;
    public KullaniciOturumu? Oturum { get; } = new("u1", "a@b.com", "Ali", "eski", "r", DateTimeOffset.MaxValue);
    public Task<string> GecerliTokenAsync(bool zorlaYenile = false, CancellationToken ct = default)
    {
        if (zorlaYenile) YenilemeSayisi++;
        return Task.FromResult(zorlaYenile ? "yeni" : "eski");
    }
    public Task<KullaniciOturumu> GirisAsync(string e, string s, bool h, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<KullaniciOturumu> KayitAsync(string e, string s, string g, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<bool> KayitliOturumuAcAsync(CancellationToken ct = default) => throw new NotImplementedException();
    public void CikisYap() { }
}

public class FirebaseYollariTests
{
    [Fact]
    public void Yol_anahtar_film_ve_dizi_ayrisir()
    {
        Assert.Equal("users/u1/library/movie_1399", FirebaseYollari.Kayit("u1", "movie_1399"));
        Assert.NotEqual(FirebaseYollari.Kayit("u1", "movie_1399"), FirebaseYollari.Kayit("u1", "tv_1399"));
    }

    [Fact]
    public void Bolum_yollari_dizi_onekli() =>
        Assert.Equal("users/u1/episodes/tv_94997", FirebaseYollari.DiziBolumleri("u1", 94997));
}

public class FirebaseUserDataServiceTests
{
    private static readonly PenroseAyarlari Ayar = new("t", "k", "https://db.example/");
    private readonly SahteAuth _auth = new();

    private (FirebaseUserDataService, SahteHttp) Servis(Func<HttpRequestMessage, HttpResponseMessage> yanitla)
    {
        var http = new SahteHttp(yanitla);
        return (new FirebaseUserDataService(new HttpClient(http), Ayar, _auth), http);
    }

    [Fact]
    public async Task Kutuphane_null_govde_bos_liste()
    {
        var (s, http) = Servis(_ => SahteHttp.Json("null"));
        Assert.Empty(await s.KutuphaneAsync());
        Assert.Equal("https://db.example/users/u1/library.json?auth=eski", http.Istekler[0].RequestUri!.ToString());
    }

    [Fact]
    public async Task Kutuphane_kayitlari_okunur()
    {
        var (s, _) = Servis(_ => SahteHttp.Json("""
            {"tv_1":{"tmdbId":1,"tip":"tv","durum":"Izleniyor","puan":9,"favori":true,"eklenme":5,"guncellenme":6,
                     "baslik":"Dark","posterYolu":"/p.jpg","turIdleri":[18,9648],"sureDakika":50},
             "movie_2":{"tmdbId":2,"tip":"movie","baslik":"Film"}}
            """));
        var k = await s.KutuphaneAsync();

        var dark = k.Single(x => x.Anahtar == "tv_1");
        Assert.Equal(IzlemeDurumu.Izleniyor, dark.Durum);
        Assert.Equal(9, dark.Puan);
        Assert.True(dark.Favori);
        Assert.Equal([18, 9648], dark.TurIdleri);
        Assert.Equal(50, dark.SureDakika);
        var film = k.Single(x => x.Anahtar == "movie_2");
        Assert.Null(film.Durum);
        Assert.Equal(MedyaTipi.Film, film.Tip);
    }

    [Fact]
    public async Task Kaydet_PUT_ve_camelCase_govde()
    {
        var (s, http) = Servis(_ => SahteHttp.Json("{}"));
        await s.KaydetAsync(new KutuphaneKaydi { TmdbId = 1, Tip = MedyaTipi.Dizi, Durum = IzlemeDurumu.Bitti, Baslik = "Dark" });

        Assert.Equal(HttpMethod.Put, http.Istekler[0].Method);
        Assert.Equal("/users/u1/library/tv_1.json", http.Istekler[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"durum\":\"Bitti\"", http.Govdeler[0]);
        Assert.Contains("\"tip\":\"tv\"", http.Govdeler[0]);
    }

    [Fact]
    public async Task Sil_DELETE()
    {
        var (s, http) = Servis(_ => SahteHttp.Json("null"));
        await s.SilAsync("movie_5");
        Assert.Equal(HttpMethod.Delete, http.Istekler[0].Method);
        Assert.Equal("/users/u1/library/movie_5.json", http.Istekler[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task BolumleriIsaretle_tek_PATCH_ve_null_ile_kaldirir()
    {
        var (s, http) = Servis(_ => SahteHttp.Json("{}"));
        await s.BolumleriIsaretleAsync(7, [new(1, 1), new(1, 2)], izlendi: true);
        await s.BolumleriIsaretleAsync(7, [new(1, 2)], izlendi: false);

        Assert.Equal(2, http.Istekler.Count);
        Assert.All(http.Istekler, r => Assert.Equal(HttpMethod.Patch, r.Method));
        Assert.Equal("/users/u1/episodes/tv_7.json", http.Istekler[0].RequestUri!.AbsolutePath);
        Assert.Matches("\"s1_e1\":\\d{13}", http.Govdeler[0]);
        Assert.Equal("{\"s1_e2\":null}", http.Govdeler[1]);
    }

    [Fact]
    public async Task BolumleriGuncelle_isaretleme_ve_kaldirmayi_tek_PATCH_ile_yapar()
    {
        var (s, http) = Servis(_ => SahteHttp.Json("{}"));
        await s.BolumleriGuncelleAsync(7, isaretle: [new(1, 1)], kaldir: [new(1, 2), new(2, 1)]);
        await s.BolumleriGuncelleAsync(7, [], []);

        Assert.Single(http.Istekler);
        Assert.Matches("^\\{\"s1_e1\":\\d{13},\"s1_e2\":null,\"s2_e1\":null\\}$", http.Govdeler[0]);
    }

    [Fact]
    public async Task IzlenenBolumler_ve_TumIzlemeler_okunur()
    {
        var (s, _) = Servis(r => r.RequestUri!.AbsolutePath.EndsWith("tv_7.json")
            ? SahteHttp.Json("""{"s1_e1":100,"s2_e3":200,"bozuk":1}""")
            : SahteHttp.Json("""{"tv_7":{"s1_e1":100},"tv_9":{"s3_e4":300}}"""));

        Assert.Equal([new BolumAnahtari(1, 1), new BolumAnahtari(2, 3)], (await s.IzlenenBolumlerAsync(7)).Order());
        var tum = await s.TumBolumIzlemeleriAsync();
        Assert.Equal(300, tum[9][new BolumAnahtari(3, 4)]);
        Assert.Equal(2, tum.Count);
    }

    [Fact]
    public async Task SonKontrol_okuma_yazma()
    {
        var (s, http) = Servis(r => r.Method == HttpMethod.Get ? SahteHttp.Json("1234") : SahteHttp.Json("5678"));
        Assert.Equal(1234, await s.SonYeniBolumKontroluAsync());
        await s.SonYeniBolumKontroluYazAsync(5678);
        Assert.Equal("/users/u1/meta/lastNewEpisodeCheck.json", http.Istekler[1].RequestUri!.AbsolutePath);
        Assert.Equal("5678", http.Govdeler[1]);
    }

    [Fact]
    public async Task Token_401_ise_yenileyip_bir_kez_tekrarlar()
    {
        var (s, http) = Servis(r => r.RequestUri!.Query.Contains("auth=eski")
            ? SahteHttp.Json("""{"error":"Auth token is expired"}""", HttpStatusCode.Unauthorized)
            : SahteHttp.Json("null"));

        Assert.Empty(await s.KutuphaneAsync());
        Assert.Equal(2, http.Istekler.Count);
        Assert.Equal(1, _auth.YenilemeSayisi);
    }

    [Fact]
    public async Task Devre_disi_veritabani_423_anlasilir_mesaj()
    {
        var (s, _) = Servis(_ => SahteHttp.Json("""{"error":"The Firebase database has been deactivated."}""", (HttpStatusCode)423));
        var ex = await Assert.ThrowsAsync<PenroseException>(() => s.KutuphaneAsync());
        Assert.Equal("Veritabanı şu anda devre dışı. Firebase konsolundan Realtime Database'i etkinleştirin.", ex.Message);
    }

    [Fact]
    public async Task Ag_hatasi_anlasilir_mesaj()
    {
        var (s, _) = Servis(_ => throw new HttpRequestException("x"));
        var ex = await Assert.ThrowsAsync<PenroseException>(() => s.KutuphaneAsync());
        Assert.Equal(FirebaseHataCevirici.AgHatasi, ex.Message);
    }

    [Fact]
    public async Task Bozuk_json_yaniti_PenroseException_olur()
    {
        var (s, _) = Servis(_ => SahteHttp.Json("<html>giriş sayfası</html>"));
        await Assert.ThrowsAsync<Penrose.Core.Servisler.PenroseException>(() => s.KutuphaneAsync());
    }
}
