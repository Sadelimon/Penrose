using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Penrose.Core.Servisler;
using Penrose.Data.Ayarlar;

namespace Penrose.Data.Firebase;

/// <summary>Firebase Authentication (Identity Toolkit REST API) ile e-posta/şifre girişi.</summary>
public sealed class FirebaseAuthService(
    HttpClient http, PenroseAyarlari ayar, ISessionStore store, TimeProvider? zaman = null) : IAuthService
{
    private const string Kimlik = "https://identitytoolkit.googleapis.com/v1/accounts:";
    private const string TokenUrl = "https://securetoken.googleapis.com/v1/token";
    private static readonly TimeSpan YenilemePayi = TimeSpan.FromMinutes(5);
    private readonly TimeProvider _zaman = zaman ?? TimeProvider.System;
    private readonly SemaphoreSlim _kilit = new(1, 1);

    public KullaniciOturumu? Oturum { get; private set; }

    public async Task<KullaniciOturumu> GirisAsync(string eposta, string sifre, bool hatirla, CancellationToken ct = default)
    {
        var y = await PostAsync<KimlikYaniti>($"{Kimlik}signInWithPassword",
            new { email = eposta, password = sifre, returnSecureToken = true }, ct);
        Oturum = OturumOlustur(y.LocalId, y.Email, y.DisplayName, y.IdToken, y.RefreshToken, y.ExpiresIn);
        if (hatirla) store.Kaydet(Oturum.RefreshToken); else store.Sil();
        return Oturum;
    }

    public async Task<KullaniciOturumu> KayitAsync(string eposta, string sifre, string gorunenAd, CancellationToken ct = default)
    {
        var y = await PostAsync<KimlikYaniti>($"{Kimlik}signUp",
            new { email = eposta, password = sifre, returnSecureToken = true }, ct);
        await PostAsync<KimlikYaniti>($"{Kimlik}update",
            new { idToken = y.IdToken, displayName = gorunenAd, returnSecureToken = false }, ct);
        Oturum = OturumOlustur(y.LocalId, y.Email, gorunenAd, y.IdToken, y.RefreshToken, y.ExpiresIn);
        store.Kaydet(Oturum.RefreshToken);
        return Oturum;
    }

    public async Task<bool> KayitliOturumuAcAsync(CancellationToken ct = default)
    {
        var refresh = store.Oku();
        if (string.IsNullOrEmpty(refresh)) return false;
        try
        {
            var t = await YenileAsync(refresh, ct);
            var bilgi = await PostAsync<Arama>($"{Kimlik}lookup", new { idToken = t.IdToken }, ct);
            var k = bilgi.Users.FirstOrDefault();
            Oturum = OturumOlustur(t.UserId, k?.Email ?? "", k?.DisplayName, t.IdToken, t.RefreshToken, t.ExpiresIn);
            store.Kaydet(Oturum.RefreshToken);
            return true;
        }
        catch (PenroseException ex) when (ex.InnerException is HttpRequestException or TaskCanceledException)
        {
            Oturum = null;   // ağ yok: kayıtlı oturum korunur, ağ gelince yeniden denenir
            return false;
        }
        catch (PenroseException)
        {
            store.Sil();
            Oturum = null;
            return false;
        }
    }

    public async Task<string> GecerliTokenAsync(bool zorlaYenile = false, CancellationToken ct = default)
    {
        await _kilit.WaitAsync(ct);
        try
        {
            var o = Oturum ?? throw new PenroseException("Oturum açık değil, lütfen giriş yapın.");
            if (!zorlaYenile && o.BitisZamani - _zaman.GetUtcNow() > YenilemePayi) return o.IdToken;

            var t = await YenileAsync(o.RefreshToken, ct);
            Oturum = o with
            {
                IdToken = t.IdToken,
                RefreshToken = t.RefreshToken,
                BitisZamani = _zaman.GetUtcNow().AddSeconds(Saniye(t.ExpiresIn)),
            };
            if (store.Oku() is not null) store.Kaydet(Oturum.RefreshToken);
            return Oturum.IdToken;
        }
        finally { _kilit.Release(); }
    }

    public void CikisYap()
    {
        Oturum = null;
        store.Sil();
    }

    private async Task<TokenYaniti> YenileAsync(string refreshToken, CancellationToken ct)
    {
        var form = new FormUrlEncodedContent([new("grant_type", "refresh_token"), new("refresh_token", refreshToken)]);
        return await GonderAsync<TokenYaniti>($"{TokenUrl}?key={ayar.FirebaseApiKey}", form, ct);
    }

    private KullaniciOturumu OturumOlustur(string uid, string eposta, string? ad, string id, string refresh, string? sure) =>
        new(uid, eposta, string.IsNullOrWhiteSpace(ad) ? eposta.Split('@')[0] : ad, id, refresh,
            _zaman.GetUtcNow().AddSeconds(Saniye(sure)));

    private static int Saniye(string? s) => int.TryParse(s, out var n) ? n : 3600;

    private Task<T> PostAsync<T>(string url, object govde, CancellationToken ct) =>
        GonderAsync<T>($"{url}?key={ayar.FirebaseApiKey}", JsonContent.Create(govde), ct);

    private async Task<T> GonderAsync<T>(string url, HttpContent icerik, CancellationToken ct)
    {
        HttpResponseMessage yanit;
        try { yanit = await http.PostAsync(url, icerik, ct); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            throw new PenroseException(FirebaseHataCevirici.AgHatasi, ex);
        }

        using (yanit)
        {
            var metin = await yanit.Content.ReadAsStringAsync(ct);
            if (!yanit.IsSuccessStatusCode)
            {
                var kod = HataKodu(metin) ?? $"HTTP_{(int)yanit.StatusCode}";
                throw new PenroseException(FirebaseHataCevirici.Cevir(kod));
            }
            try
            {
                return JsonSerializer.Deserialize<T>(metin) ?? throw new PenroseException("Sunucudan boş yanıt geldi.");
            }
            catch (JsonException ex)
            {
                throw new PenroseException("Sunucudan beklenmeyen bir yanıt geldi. Bağlantınızı kontrol edin.", ex);
            }
        }
    }

    private static string? HataKodu(string json)
    {
        try
        {
            using var d = JsonDocument.Parse(json);
            var e = d.RootElement.GetProperty("error");
            return e.ValueKind == JsonValueKind.String ? e.GetString() : e.GetProperty("message").GetString();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }

    private sealed record KimlikYaniti(
        [property: JsonPropertyName("localId")] string LocalId,
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("displayName")] string? DisplayName,
        [property: JsonPropertyName("idToken")] string IdToken,
        [property: JsonPropertyName("refreshToken")] string RefreshToken,
        [property: JsonPropertyName("expiresIn")] string? ExpiresIn);

    private sealed record TokenYaniti(
        [property: JsonPropertyName("id_token")] string IdToken,
        [property: JsonPropertyName("refresh_token")] string RefreshToken,
        [property: JsonPropertyName("expires_in")] string? ExpiresIn,
        [property: JsonPropertyName("user_id")] string UserId);

    private sealed record Arama([property: JsonPropertyName("users")] List<AramaKullanici> Users);

    private sealed record AramaKullanici(
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("displayName")] string? DisplayName);
}
