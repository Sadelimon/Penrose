namespace Penrose.Core.Models;

/// <summary>Film ve dizinin ortak taban sınıfı.</summary>
public abstract class Yapim
{
    public int TmdbId { get; init; }
    public required string Baslik { get; init; }
    public string? OrijinalBaslik { get; init; }
    public string? Ozet { get; init; }
    public string? PosterYolu { get; init; }
    public string? ArkaPlanYolu { get; init; }
    public double TmdbPuani { get; init; }
    public int OySayisi { get; init; }
    public double Populerlik { get; init; }
    public IReadOnlyList<Tur> Turler { get; init; } = [];
    public IReadOnlyList<int> TurIdleri { get; init; } = [];
    public DateOnly? Tarih { get; init; }

    public abstract MedyaTipi Tip { get; }

    /// <summary>Kullanıcıya gösterilen kısa süre/kapsam bilgisi.</summary>
    public abstract string SureMetni { get; }

    /// <summary>Film ve dizi aynı TMDB id'sine sahip olabilir; anahtar ikisini ayırır.</summary>
    public string Anahtar => $"{Tip.TmdbAdi()}_{TmdbId}";

    public string Yil => Tarih?.Year.ToString() ?? "";

    public override string ToString() => $"{Baslik} ({Yil})";
}
