namespace Penrose.Core.Models;

public sealed record Sezon(int No, string Ad, int BolumSayisi, string? PosterYolu)
{
    public IReadOnlyList<Bolum> Bolumler { get; init; } = [];
}

public sealed record Bolum(
    int SezonNo, int No, string Ad, string? Ozet, DateOnly? YayinTarihi,
    int? SureDakika, double TmdbPuani, string? GorselYolu)
{
    public bool YayinlandiMi(DateOnly bugun) => YayinTarihi is { } t && t <= bugun;

    public string Kod => $"S{SezonNo}B{No}";

    public BolumAnahtari Anahtar => new(SezonNo, No);
}
