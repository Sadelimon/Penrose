using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Data.Ayarlar;

namespace Penrose.Data.Firebase;

/// <summary>Kullanıcı verisini Firebase Realtime Database REST API ile okur/yazar.</summary>
public sealed class FirebaseUserDataService(HttpClient http, PenroseAyarlari ayar, IAuthService auth) : IUserDataService
{
    public const string DevreDisiMesaji =
        "Veritabanı şu anda devre dışı. Firebase konsolundan Realtime Database'i etkinleştirin.";

    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private string Uid => auth.Oturum?.Uid ?? throw new PenroseException("Oturum açık değil, lütfen giriş yapın.");

    public async Task<IReadOnlyList<KutuphaneKaydi>> KutuphaneAsync(CancellationToken ct = default)
    {
        var dugum = await IstekAsync(HttpMethod.Get, FirebaseYollari.Kutuphane(Uid), null, ct);
        if (dugum is not JsonObject nesne) return [];
        return nesne.Select(x => x.Value?.Deserialize<KayitDto>(Json)?.Kayit()).OfType<KutuphaneKaydi>().ToList();
    }

    public Task KaydetAsync(KutuphaneKaydi kayit, CancellationToken ct = default) =>
        IstekAsync(HttpMethod.Put, FirebaseYollari.Kayit(Uid, kayit.Anahtar),
            JsonSerializer.Serialize(KayitDto.Olustur(kayit), Json), ct);

    public Task SilAsync(string anahtar, CancellationToken ct = default) =>
        IstekAsync(HttpMethod.Delete, FirebaseYollari.Kayit(Uid, anahtar), null, ct);

    public async Task<IReadOnlySet<BolumAnahtari>> IzlenenBolumlerAsync(int diziId, CancellationToken ct = default) =>
        BolumleriCoz(await IstekAsync(HttpMethod.Get, FirebaseYollari.DiziBolumleri(Uid, diziId), null, ct)).Keys.ToHashSet();

    public async Task<IReadOnlyDictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>> TumBolumIzlemeleriAsync(
        CancellationToken ct = default)
    {
        var sonuc = new Dictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>();
        if (await IstekAsync(HttpMethod.Get, FirebaseYollari.Bolumler(Uid), null, ct) is JsonObject diziler)
            foreach (var (ad, dugum) in diziler)
                if (ad.StartsWith("tv_") && int.TryParse(ad[3..], out var id))
                    sonuc[id] = BolumleriCoz(dugum);
        return sonuc;
    }

    public Task BolumleriIsaretleAsync(int diziId, IEnumerable<BolumAnahtari> bolumler, bool izlendi, CancellationToken ct = default) =>
        izlendi ? BolumleriGuncelleAsync(diziId, bolumler, [], ct) : BolumleriGuncelleAsync(diziId, [], bolumler, ct);

    public Task BolumleriGuncelleAsync(int diziId, IEnumerable<BolumAnahtari> isaretle, IEnumerable<BolumAnahtari> kaldir, CancellationToken ct = default)
    {
        var simdi = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var govde = new JsonObject();
        foreach (var b in isaretle) govde[b.FirebaseAdi] = simdi;
        foreach (var b in kaldir) govde[b.FirebaseAdi] = null;
        return govde.Count == 0
            ? Task.CompletedTask
            : IstekAsync(HttpMethod.Patch, FirebaseYollari.DiziBolumleri(Uid, diziId), govde.ToJsonString(), ct);
    }

    public async Task<long?> SonYeniBolumKontroluAsync(CancellationToken ct = default) =>
        await IstekAsync(HttpMethod.Get, FirebaseYollari.SonKontrol(Uid), null, ct) is JsonValue v && v.TryGetValue<long>(out var ms)
            ? ms : null;

    public Task SonYeniBolumKontroluYazAsync(long ms, CancellationToken ct = default) =>
        IstekAsync(HttpMethod.Put, FirebaseYollari.SonKontrol(Uid), ms.ToString(), ct);

    public Task ProfilYazAsync(string eposta, string gorunenAd, CancellationToken ct = default) =>
        IstekAsync(HttpMethod.Patch, FirebaseYollari.Profil(Uid),
            new JsonObject { ["email"] = eposta, ["displayName"] = gorunenAd,
                             ["guncellenme"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() }.ToJsonString(), ct);

    private static Dictionary<BolumAnahtari, long> BolumleriCoz(JsonNode? dugum)
    {
        var sonuc = new Dictionary<BolumAnahtari, long>();
        if (dugum is JsonObject nesne)
            foreach (var (ad, deger) in nesne)
                if (BolumAnahtari.Coz(ad) is { } a && deger is JsonValue v && v.TryGetValue<long>(out var ms))
                    sonuc[a] = ms;
        return sonuc;
    }

    private async Task<JsonNode?> IstekAsync(HttpMethod yontem, string yol, string? govde, CancellationToken ct)
    {
        for (var deneme = 0; ; deneme++)
        {
            var token = await auth.GecerliTokenAsync(zorlaYenile: deneme > 0, ct);
            using var istek = new HttpRequestMessage(yontem, $"{ayar.FirebaseDatabaseUrl}{yol}.json?auth={token}");
            if (govde is not null) istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

            HttpResponseMessage yanit;
            try { yanit = await http.SendAsync(istek, ct); }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
            {
                throw new PenroseException(FirebaseHataCevirici.AgHatasi, ex);
            }

            using (yanit)
            {
                if (yanit.StatusCode == HttpStatusCode.Unauthorized && deneme == 0) continue;
                if ((int)yanit.StatusCode == 423) throw new PenroseException(DevreDisiMesaji);
                if (yanit.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    throw new PenroseException("Bu veriye erişim izniniz yok. Lütfen tekrar giriş yapın.");
                if (!yanit.IsSuccessStatusCode)
                    throw new PenroseException($"Veritabanı isteği başarısız oldu ({(int)yanit.StatusCode}).");

                var metin = await yanit.Content.ReadAsStringAsync(ct);
                try
                {
                    return string.IsNullOrWhiteSpace(metin) ? null : JsonNode.Parse(metin);
                }
                catch (JsonException ex)
                {
                    throw new PenroseException("Veritabanından beklenmeyen bir yanıt geldi. Bağlantınızı kontrol edin.", ex);
                }
            }
        }
    }

    private sealed class KayitDto
    {
        public int TmdbId { get; set; }
        public string Tip { get; set; } = "movie";
        public string? Durum { get; set; }
        public int? Puan { get; set; }
        public bool Favori { get; set; }
        public long Eklenme { get; set; }
        public long Guncellenme { get; set; }
        public string? Baslik { get; set; }
        public string? PosterYolu { get; set; }
        public List<int>? TurIdleri { get; set; }
        public int? SureDakika { get; set; }

        public static KayitDto Olustur(KutuphaneKaydi k) => new()
        {
            TmdbId = k.TmdbId, Tip = k.Tip.TmdbAdi(), Durum = k.Durum?.ToString(), Puan = k.Puan, Favori = k.Favori,
            Eklenme = k.Eklenme, Guncellenme = k.Guncellenme, Baslik = k.Baslik, PosterYolu = k.PosterYolu,
            TurIdleri = k.TurIdleri, SureDakika = k.SureDakika,
        };

        public KutuphaneKaydi? Kayit()
        {
            MedyaTipi tip;
            try { tip = MedyaTipiUzanti.Parse(Tip); } catch (ArgumentException) { return null; }
            return new KutuphaneKaydi
            {
                TmdbId = TmdbId, Tip = tip,
                Durum = Enum.TryParse<IzlemeDurumu>(Durum, out var d) ? d : null,
                Puan = Puan, Favori = Favori, Eklenme = Eklenme, Guncellenme = Guncellenme,
                Baslik = Baslik ?? "", PosterYolu = PosterYolu, TurIdleri = TurIdleri ?? [], SureDakika = SureDakika,
            };
        }
    }
}
