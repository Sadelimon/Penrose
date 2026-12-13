using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Data.Ayarlar;

namespace Penrose.Data.Tmdb;

/// <summary>TMDB REST API istemcisi. Yanıtlar 10 dakika bellekte tutulur.</summary>
public sealed class TmdbService(HttpClient http, PenroseAyarlari ayar) : ITmdbService
{
    private const string Taban = "https://api.themoviedb.org/3/";
    private const string GorselTaban = "https://image.tmdb.org/t/p/";
    private const string Dil = "tr-TR", YedekDil = "en-US", Bolge = "TR";
    private static readonly TimeSpan OnbellekSuresi = TimeSpan.FromMinutes(10);

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    private readonly ConcurrentDictionary<string, (DateTime Bitis, object Deger)> _onbellek = new();

    public async Task<IReadOnlyList<Yapim>> TrendlerAsync(MedyaTipi? tip, CancellationToken ct = default) =>
        Liste(await GetAsync<SayfaDto<SonucDto>>($"trending/{tip?.TmdbAdi() ?? "all"}/week", [], ct), tip);

    public async Task<IReadOnlyList<Yapim>> EnIyilerAsync(MedyaTipi tip, CancellationToken ct = default) =>
        Liste(await GetAsync<SayfaDto<SonucDto>>($"{tip.TmdbAdi()}/top_rated", [], ct), tip);

    public async Task<IReadOnlyList<Yapim>> AraAsync(string sorgu, int sayfa = 1, CancellationToken ct = default) =>
        Liste(await GetAsync<SayfaDto<SonucDto>>("search/multi",
            [("query", sorgu), ("page", sayfa.ToString()), ("include_adult", "false")], ct), null);

    public async Task<IReadOnlyList<Yapim>> KesfetAsync(MedyaTipi tip, IReadOnlyList<int> turler, int? yil,
        int sayfa = 1, CancellationToken ct = default)
    {
        var p = new List<(string, string)> { ("sort_by", "popularity.desc"), ("page", sayfa.ToString()), ("include_adult", "false") };
        if (turler.Count > 0) p.Add(("with_genres", string.Join(",", turler)));
        if (yil is { } y) p.Add((tip == MedyaTipi.Film ? "primary_release_year" : "first_air_date_year", y.ToString()));
        return Liste(await GetAsync<SayfaDto<SonucDto>>($"discover/{tip.TmdbAdi()}", p, ct), tip);
    }

    public async Task<YapimDetay> DetayAsync(MedyaTipi tip, int id, CancellationToken ct = default)
    {
        var yol = $"{tip.TmdbAdi()}/{id}";
        var kadro = tip == MedyaTipi.Dizi ? "aggregate_credits" : "credits";
        var d = await GetAsync<DetayDto>(yol, [("append_to_response", $"{kadro},watch/providers,recommendations,similar")], ct);
        if (string.IsNullOrWhiteSpace(d.Overview))
        {
            var en = await GetAsync<DetayDto>(yol, [], ct, YedekDil);
            d.Overview = en.Overview;
        }

        Yapim yapim = tip == MedyaTipi.Film
            ? TmdbMapper.FilmOlustur(d, d)
            : TmdbMapper.DiziOlustur(d, d, d.Seasons?.Select(TmdbMapper.SezonOzet).OrderBy(s => s.No).ToList() ?? []);

        return new YapimDetay(
            yapim,
            (d.AggregateCredits ?? d.Credits)?.Cast.Take(20).Select(TmdbMapper.Oyuncu).ToList() ?? [],
            TmdbMapper.Platformlar(d.WatchProviders, Bolge),
            Liste(d.Recommendations, tip),
            Liste(d.Similar, tip));
    }

    public async Task<Sezon> SezonAsync(int diziId, int sezonNo, CancellationToken ct = default) =>
        TmdbMapper.Sezon(await GetAsync<SezonDto>($"tv/{diziId}/season/{sezonNo}", [], ct));

    public async Task<Dizi> DiziTumSezonlarAsync(int diziId, CancellationToken ct = default)
    {
        var d = await GetAsync<DetayDto>($"tv/{diziId}", [], ct);
        var numaralar = d.Seasons?.Where(s => s.SeasonNumber >= 1).Select(s => s.SeasonNumber).Order().ToList() ?? [];
        var sezonlar = await Task.WhenAll(numaralar.Select(n => SezonAsync(diziId, n, ct)));
        return TmdbMapper.DiziOlustur(d, d, sezonlar);
    }

    public async Task<IReadOnlyDictionary<int, string>> TurlerAsync(CancellationToken ct = default)
    {
        var film = GetAsync<TurListesiDto>("genre/movie/list", [], ct);
        var dizi = GetAsync<TurListesiDto>("genre/tv/list", [], ct);
        var sonuc = new Dictionary<int, string>();
        foreach (var t in (await film).Genres.Concat((await dizi).Genres))
            sonuc.TryAdd(t.Id, t.Name ?? "");
        return sonuc;
    }

    public string? GorselUrl(string? yol, string boyut) =>
        string.IsNullOrWhiteSpace(yol) ? null : $"{GorselTaban}{boyut}{yol}";

    private static IReadOnlyList<Yapim> Liste(SayfaDto<SonucDto>? sayfa, MedyaTipi? varsayilan) =>
        sayfa?.Results.Select(r => TmdbMapper.Yapim(r, varsayilan)).OfType<Yapim>()
            .Where(y => !string.IsNullOrEmpty(y.Baslik)).ToList() ?? [];

    private async Task<T> GetAsync<T>(string yol, IReadOnlyList<(string Ad, string Deger)> parametreler,
        CancellationToken ct, string dil = Dil)
    {
        var sorgu = string.Join("&", parametreler.Prepend(("language", dil)).Prepend(("api_key", ayar.TmdbApiKey))
            .Select(p => $"{p.Item1}={Uri.EscapeDataString(p.Item2)}"));
        var url = $"{Taban}{yol}?{sorgu}";
        if (_onbellek.TryGetValue(url, out var o) && o.Bitis > DateTime.UtcNow) return (T)o.Deger;

        HttpResponseMessage yanit;
        try
        {
            yanit = await http.GetAsync(url, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            throw new PenroseException("TMDB'ye bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }

        using (yanit)
        {
            if (yanit.StatusCode == HttpStatusCode.Unauthorized)
                throw new PenroseException("TMDB API anahtarı geçersiz. appsettings.json dosyasını kontrol edin.");
            if (!yanit.IsSuccessStatusCode)
                throw new PenroseException($"TMDB isteği başarısız oldu ({(int)yanit.StatusCode}).");

            T deger;
            try
            {
                deger = await JsonSerializer.DeserializeAsync<T>(await yanit.Content.ReadAsStreamAsync(ct), Json, ct)
                    ?? throw new PenroseException("TMDB'den boş yanıt geldi.");
            }
            catch (JsonException ex)
            {
                throw new PenroseException("TMDB'den beklenmeyen bir yanıt geldi. Bağlantınızı kontrol edin.", ex);
            }
            _onbellek[url] = (DateTime.UtcNow + OnbellekSuresi, deger);
            return deger;
        }
    }
}
