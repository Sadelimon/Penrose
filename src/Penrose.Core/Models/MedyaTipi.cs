namespace Penrose.Core.Models;

public enum MedyaTipi { Film, Dizi }

public static class MedyaTipiUzanti
{
    /// <summary>TMDB'nin kullandığı ad: "movie" / "tv".</summary>
    public static string TmdbAdi(this MedyaTipi tip) => tip == MedyaTipi.Film ? "movie" : "tv";

    public static MedyaTipi Parse(string tmdbAdi) => tmdbAdi switch
    {
        "movie" => MedyaTipi.Film,
        "tv" => MedyaTipi.Dizi,
        _ => throw new ArgumentException($"Bilinmeyen medya tipi: {tmdbAdi}", nameof(tmdbAdi)),
    };

    public static string Turkce(this MedyaTipi tip) => tip == MedyaTipi.Film ? "Film" : "Dizi";
}
