namespace Penrose.Core.Models;

public sealed class Dizi : Yapim
{
    public IReadOnlyList<Sezon> Sezonlar { get; init; } = [];
    public int SezonSayisi { get; init; }
    public int ToplamBolum { get; init; }
    public string? YayinDurumu { get; init; }
    public Bolum? SonrakiBolum { get; init; }
    public Bolum? SonYayinlananBolum { get; init; }

    /// <summary>Ortalama bölüm süresi (dakika), TMDB episode_run_time[0].</summary>
    public int? BolumSuresi { get; init; }

    public override MedyaTipi Tip => MedyaTipi.Dizi;

    public override string SureMetni => SezonSayisi > 0
        ? $"{SezonSayisi} sezon · {ToplamBolum} bölüm"
        : "";

    public bool BittiMi => YayinDurumu is "Ended" or "Canceled";
}
