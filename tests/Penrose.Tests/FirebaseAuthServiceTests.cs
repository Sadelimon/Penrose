using System.Net;
using Penrose.Core.Servisler;
using Penrose.Data.Ayarlar;
using Penrose.Data.Firebase;

namespace Penrose.Tests;

internal sealed class SahteZaman(DateTimeOffset simdi) : TimeProvider
{
    public DateTimeOffset Simdi { get; set; } = simdi;
    public override DateTimeOffset GetUtcNow() => Simdi;
}

internal sealed class BellekStore : ISessionStore
{
    public string? Token;
    public void Kaydet(string refreshToken) => Token = refreshToken;
    public string? Oku() => Token;
    public void Sil() => Token = null;
}

public class FirebaseAuthServiceTests
{
    private static readonly PenroseAyarlari Ayar = new("t", "fb-key", "https://db/");
    private readonly SahteZaman _zaman = new(new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero));
    private readonly BellekStore _store = new();

    private const string GirisYaniti = """
        {"localId":"uid1","email":"a@b.com","displayName":"Ali","idToken":"id1","refreshToken":"r1","expiresIn":"3600","registered":true}
        """;

    private (FirebaseAuthService, SahteHttp) Servis(Func<HttpRequestMessage, HttpResponseMessage> yanitla)
    {
        var http = new SahteHttp(yanitla);
        return (new FirebaseAuthService(new HttpClient(http), Ayar, _store, _zaman), http);
    }

    [Fact]
    public async Task Giris_basarili_oturum_doldurur_hatirla_ise_store_kaydeder()
    {
        var (s, http) = Servis(_ => SahteHttp.Json(GirisYaniti));
        var o = await s.GirisAsync("a@b.com", "123456", hatirla: true);

        Assert.Equal("uid1", o.Uid);
        Assert.Equal("Ali", o.GorunenAd);
        Assert.Equal(_zaman.Simdi.AddSeconds(3600), o.BitisZamani);
        Assert.Same(o, s.Oturum);
        Assert.Equal("r1", _store.Token);
        Assert.Equal("/v1/accounts:signInWithPassword", http.Istekler[0].RequestUri!.AbsolutePath);
        Assert.Contains("key=fb-key", http.Istekler[0].RequestUri!.Query);
        Assert.Contains("\"returnSecureToken\":true", http.Govdeler[0]);
    }

    [Fact]
    public async Task Giris_hatirla_degilse_store_bos_kalir()
    {
        var (s, _) = Servis(_ => SahteHttp.Json(GirisYaniti));
        await s.GirisAsync("a@b.com", "123456", hatirla: false);
        Assert.Null(_store.Token);
    }

    [Fact]
    public async Task Giris_400_hata_kodunu_cevirir()
    {
        var (s, _) = Servis(_ => SahteHttp.Json("""{"error":{"code":400,"message":"INVALID_LOGIN_CREDENTIALS"}}""", HttpStatusCode.BadRequest));
        var ex = await Assert.ThrowsAsync<PenroseException>(() => s.GirisAsync("a@b.com", "x", false));
        Assert.Equal("E-posta veya şifre hatalı.", ex.Message);
    }

    [Fact]
    public async Task Ag_hatasi_anlasilir_mesaj()
    {
        var (s, _) = Servis(_ => throw new HttpRequestException("yok"));
        var ex = await Assert.ThrowsAsync<PenroseException>(() => s.GirisAsync("a@b.com", "x", false));
        Assert.Equal("Sunucuya bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex.Message);
    }

    [Fact]
    public async Task Kayit_gorunen_adi_yazar()
    {
        var (s, http) = Servis(r => r.RequestUri!.AbsolutePath.EndsWith("signUp")
            ? SahteHttp.Json("""{"localId":"u2","email":"c@d.com","idToken":"id2","refreshToken":"r2","expiresIn":"3600"}""")
            : SahteHttp.Json("""{"localId":"u2","email":"c@d.com","displayName":"Ceyda"}"""));

        var o = await s.KayitAsync("c@d.com", "123456", "Ceyda");

        Assert.Equal("Ceyda", o.GorunenAd);
        Assert.Equal("/v1/accounts:update", http.Istekler[1].RequestUri!.AbsolutePath);
        Assert.Contains("\"displayName\":\"Ceyda\"", http.Govdeler[1]);
        Assert.Equal("r2", _store.Token);
    }

    [Fact]
    public async Task GecerliToken_suresi_yakinsa_yeniler()
    {
        var (s, http) = Servis(r => r.RequestUri!.Host == "securetoken.googleapis.com"
            ? SahteHttp.Json("""{"id_token":"id-yeni","refresh_token":"r-yeni","expires_in":"3600","user_id":"uid1"}""")
            : SahteHttp.Json(GirisYaniti));
        await s.GirisAsync("a@b.com", "123456", hatirla: true);

        Assert.Equal("id1", await s.GecerliTokenAsync());
        _zaman.Simdi = _zaman.Simdi.AddMinutes(56);
        Assert.Equal("id-yeni", await s.GecerliTokenAsync());
        Assert.Equal("r-yeni", _store.Token);
        Assert.Contains("grant_type=refresh_token", http.Govdeler[^1]);
    }

    [Fact]
    public async Task KayitliOturum_yoksa_false()
    {
        var (s, http) = Servis(_ => throw new InvalidOperationException("istek atılmamalı"));
        Assert.False(await s.KayitliOturumuAcAsync());
        Assert.Empty(http.Istekler);
    }

    [Fact]
    public async Task KayitliOturum_varsa_yenileyip_profili_okur()
    {
        _store.Token = "r1";
        var (s, _) = Servis(r => r.RequestUri!.Host == "securetoken.googleapis.com"
            ? SahteHttp.Json("""{"id_token":"id9","refresh_token":"r9","expires_in":"3600","user_id":"uid1"}""")
            : SahteHttp.Json("""{"users":[{"localId":"uid1","email":"a@b.com","displayName":"Ali"}]}"""));

        Assert.True(await s.KayitliOturumuAcAsync());
        Assert.Equal("a@b.com", s.Oturum!.Eposta);
        Assert.Equal("Ali", s.Oturum.GorunenAd);
        Assert.Equal("r9", _store.Token);
    }

    [Fact]
    public async Task KayitliOturum_gecersizse_false_ve_store_silinir()
    {
        _store.Token = "eski";
        var (s, _) = Servis(_ => SahteHttp.Json("""{"error":{"code":400,"message":"INVALID_REFRESH_TOKEN"}}""", HttpStatusCode.BadRequest));

        Assert.False(await s.KayitliOturumuAcAsync());
        Assert.Null(_store.Token);
    }

    [Fact]
    public async Task Cikis_store_siler()
    {
        var (s, _) = Servis(_ => SahteHttp.Json(GirisYaniti));
        await s.GirisAsync("a@b.com", "123456", hatirla: true);
        s.CikisYap();

        Assert.Null(_store.Token);
        Assert.Null(s.Oturum);
    }
}

public class DpapiSessionStoreTests
{
    [Fact]
    public void Kaydet_oku_sil_dongusu_ve_dosya_duz_metin_degil()
    {
        var dosya = Path.Combine(Directory.CreateTempSubdirectory("penrose-ss").FullName, "s.bin");
        var store = new DpapiSessionStore(dosya);

        store.Kaydet("gizli-token");
        Assert.Equal("gizli-token", store.Oku());
        Assert.DoesNotContain("gizli-token", File.ReadAllText(dosya));
        store.Sil();
        Assert.Null(store.Oku());
    }
}

public class KayitliOturumAgHatasiTests
{
    [Fact]
    public async Task KayitliOturum_ag_hatasinda_store_korunur()
    {
        var store = new BellekStore();
        store.Kaydet("r1");
        var http = new SahteHttp(_ => throw new HttpRequestException("ağ yok"));
        var s = new FirebaseAuthService(new HttpClient(http), new PenroseAyarlari("t", "fb-key", "https://db/"), store);

        Assert.False(await s.KayitliOturumuAcAsync());
        Assert.Equal("r1", store.Oku());
    }

    [Fact]
    public async Task Bozuk_json_yaniti_PenroseException_olur()
    {
        var http = new SahteHttp(_ => SahteHttp.Json("<html>giriş sayfası</html>"));
        var s = new FirebaseAuthService(new HttpClient(http), new PenroseAyarlari("t", "fb-key", "https://db/"), new BellekStore());
        await Assert.ThrowsAsync<Penrose.Core.Servisler.PenroseException>(() => s.GirisAsync("a@b.com", "123456", false));
    }
}
