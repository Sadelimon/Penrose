namespace Penrose.Data.Tmdb;

// TMDB yanıtları (snake_case → SnakeCaseLower adlandırma politikasıyla eşlenir).

internal sealed class SayfaDto<T> { public List<T> Results { get; set; } = []; }

internal sealed class TurDto { public int Id { get; set; } public string? Name { get; set; } }

internal sealed class TurListesiDto { public List<TurDto> Genres { get; set; } = []; }

internal class SonucDto
{
    public int Id { get; set; }
    public string? MediaType { get; set; }
    public string? Title { get; set; }
    public string? Name { get; set; }
    public string? OriginalTitle { get; set; }
    public string? OriginalName { get; set; }
    public string? Overview { get; set; }
    public string? PosterPath { get; set; }
    public string? BackdropPath { get; set; }
    public double VoteAverage { get; set; }
    public int VoteCount { get; set; }
    public double Popularity { get; set; }
    public string? ReleaseDate { get; set; }
    public string? FirstAirDate { get; set; }
    public List<int>? GenreIds { get; set; }
    public List<TurDto>? Genres { get; set; }
}

internal sealed class DetayDto : SonucDto
{
    public int? Runtime { get; set; }
    public List<int>? EpisodeRunTime { get; set; }
    public int NumberOfSeasons { get; set; }
    public int NumberOfEpisodes { get; set; }
    public string? Status { get; set; }
    public BolumDto? LastEpisodeToAir { get; set; }
    public BolumDto? NextEpisodeToAir { get; set; }
    public List<SezonOzetDto>? Seasons { get; set; }
    public KadroDto? Credits { get; set; }
    /// <summary>Dizilerde tüm sezonların kadrosu (credits yalnızca son sezonu verir).</summary>
    public KadroDto? AggregateCredits { get; set; }
    [System.Text.Json.Serialization.JsonPropertyName("watch/providers")]
    public PlatformSonucDto? WatchProviders { get; set; }
    public SayfaDto<SonucDto>? Recommendations { get; set; }
    public SayfaDto<SonucDto>? Similar { get; set; }
}

internal sealed class SezonOzetDto
{
    public int SeasonNumber { get; set; }
    public string? Name { get; set; }
    public int EpisodeCount { get; set; }
    public string? PosterPath { get; set; }
}

internal sealed class SezonDto
{
    public int SeasonNumber { get; set; }
    public string? Name { get; set; }
    public string? PosterPath { get; set; }
    public List<BolumDto> Episodes { get; set; } = [];
}

internal sealed class BolumDto
{
    public int SeasonNumber { get; set; }
    public int EpisodeNumber { get; set; }
    public string? Name { get; set; }
    public string? Overview { get; set; }
    public string? AirDate { get; set; }
    public int? Runtime { get; set; }
    public double VoteAverage { get; set; }
    public string? StillPath { get; set; }
}

internal sealed class KadroDto { public List<OyuncuDto> Cast { get; set; } = []; }

internal sealed class OyuncuDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Character { get; set; }
    public string? ProfilePath { get; set; }
    public List<RolDto>? Roles { get; set; }
}

internal sealed class RolDto { public string? Character { get; set; } }

internal sealed class PlatformSonucDto { public Dictionary<string, BolgePlatformDto> Results { get; set; } = []; }

internal sealed class BolgePlatformDto
{
    public string? Link { get; set; }
    public List<PlatformDto>? Flatrate { get; set; }
}

internal sealed class PlatformDto
{
    public int ProviderId { get; set; }
    public string? ProviderName { get; set; }
    public string? LogoPath { get; set; }
}
