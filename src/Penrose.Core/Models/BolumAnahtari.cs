using System.Text.RegularExpressions;

namespace Penrose.Core.Models;

/// <summary>Bir dizinin içindeki bölüm kimliği (sezon + bölüm).</summary>
public sealed partial record BolumAnahtari(int Sezon, int Bolum) : IComparable<BolumAnahtari>
{
    /// <summary>Firebase anahtarı. Tek seviyeli tutulur ki Firebase sayısal anahtarları diziye çevirmesin.</summary>
    public string FirebaseAdi => $"s{Sezon}_e{Bolum}";

    public static BolumAnahtari? Coz(string ad)
    {
        var m = Desen().Match(ad);
        return m.Success ? new BolumAnahtari(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)) : null;
    }

    public int CompareTo(BolumAnahtari? other) =>
        other is null ? 1 : (Sezon, Bolum).CompareTo((other.Sezon, other.Bolum));

    [GeneratedRegex(@"^s(\d+)_e(\d+)$")]
    private static partial Regex Desen();
}
