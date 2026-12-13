using System.Globalization;
using Penrose.Core.Models;

namespace Penrose.Data.Tmdb;

internal static class TmdbMapper
{
    public static DateOnly? Tarih(string? s) =>
        DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

    /// <summary>Liste sonucu → Film/Dizi. media_type yoksa varsayılan tip kullanılır; kişi vb. için null.</summary>
    public static Yapim? Yapim(SonucDto d, MedyaTipi? varsayilan)
    {
        MedyaTipi? tip = d.MediaType switch
        {
            "movie" => MedyaTipi.Film,
            "tv" => MedyaTipi.Dizi,
            null => varsayilan,
            _ => null,
        };
        return tip switch
        {
            MedyaTipi.Film => FilmOlustur(d, null),
            MedyaTipi.Dizi => DiziOlustur(d, null, []),
            _ => null,
        };
    }

    public static Film FilmOlustur(SonucDto d, DetayDto? detay) => new()
    {
        TmdbId = d.Id,
        Baslik = d.Title ?? d.Name ?? "",
        OrijinalBaslik = d.OriginalTitle,
        Ozet = Bosa(d.Overview),
        PosterYolu = Bosa(d.PosterPath),
        ArkaPlanYolu = Bosa(d.BackdropPath),
        TmdbPuani = d.VoteAverage,
        OySayisi = d.VoteCount,
        Populerlik = d.Popularity,
        Turler = Turler(d),
        TurIdleri = TurIdleri(d),
        Tarih = Tarih(d.ReleaseDate),
        SureDakika = detay?.Runtime is > 0 ? detay.Runtime : null,
    };

    public static Dizi DiziOlustur(SonucDto d, DetayDto? detay, IReadOnlyList<Sezon> sezonlar) => new()
    {
        TmdbId = d.Id,
        Baslik = d.Name ?? d.Title ?? "",
        OrijinalBaslik = d.OriginalName,
        Ozet = Bosa(d.Overview),
        PosterYolu = Bosa(d.PosterPath),
        ArkaPlanYolu = Bosa(d.BackdropPath),
        TmdbPuani = d.VoteAverage,
        OySayisi = d.VoteCount,
        Populerlik = d.Popularity,
        Turler = Turler(d),
        TurIdleri = TurIdleri(d),
        Tarih = Tarih(d.FirstAirDate),
        Sezonlar = sezonlar,
        SezonSayisi = detay?.NumberOfSeasons ?? 0,
        ToplamBolum = detay?.NumberOfEpisodes ?? 0,
        YayinDurumu = detay?.Status,
        SonrakiBolum = detay?.NextEpisodeToAir is { } s ? Bolum(s) : null,
        SonYayinlananBolum = detay?.LastEpisodeToAir is { } y ? Bolum(y) : null,
        BolumSuresi = detay?.EpisodeRunTime is [var ilk, ..] && ilk > 0 ? ilk : null,
    };

    public static Bolum Bolum(BolumDto b) => new(
        b.SeasonNumber, b.EpisodeNumber, Bosa(b.Name) ?? $"{b.EpisodeNumber}. Bölüm", Bosa(b.Overview),
        Tarih(b.AirDate), b.Runtime is > 0 ? b.Runtime : null, b.VoteAverage, Bosa(b.StillPath));

    public static Sezon SezonOzet(SezonOzetDto s) =>
        new(s.SeasonNumber, Bosa(s.Name) ?? $"Sezon {s.SeasonNumber}", s.EpisodeCount, Bosa(s.PosterPath));

    public static Sezon Sezon(SezonDto s) =>
        new(s.SeasonNumber, Bosa(s.Name) ?? $"Sezon {s.SeasonNumber}", s.Episodes.Count, Bosa(s.PosterPath))
        {
            Bolumler = s.Episodes.Select(Bolum).OrderBy(b => b.No).ToList(),
        };

    public static Oyuncu Oyuncu(OyuncuDto o) =>
        new(o.Id, o.Name ?? "", Bosa(o.Character ?? o.Roles?.FirstOrDefault()?.Character), Bosa(o.ProfilePath));

    public static IReadOnlyList<Platform> Platformlar(PlatformSonucDto? p, string bolge) =>
        p?.Results.GetValueOrDefault(bolge)?.Flatrate?
            .Select(x => new Platform(x.ProviderId, x.ProviderName ?? "", Bosa(x.LogoPath)))
            .ToList() ?? [];

    private static IReadOnlyList<Tur> Turler(SonucDto d) =>
        d.Genres?.Select(g => new Tur(g.Id, g.Name ?? "")).ToList() ?? [];

    private static IReadOnlyList<int> TurIdleri(SonucDto d) =>
        d.GenreIds ?? d.Genres?.Select(g => g.Id).ToList() ?? [];

    private static string? Bosa(string? s) => string.IsNullOrWhiteSpace(s) ? null : s;
}
