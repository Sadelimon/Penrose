namespace Penrose.Core.Models;

public sealed class Film : Yapim
{
    public int? SureDakika { get; init; }

    public override MedyaTipi Tip => MedyaTipi.Film;

    public override string SureMetni => SureDakika is > 0 and var d
        ? (d >= 60 ? $"{d / 60} sa {d % 60} dk" : $"{d} dk")
        : "";
}
