namespace Penrose.Core.Metin;

/// <summary>Özel isimlere Türkçe ek getirme (ünlü uyumu).</summary>
public static class TurkceEk
{
    private const string Unluler = "aıoueiöüAIOUEİÖÜ";

    /// <summary>Belirtme hâli: "Dark" → "Dark'ı", "Lost" → "Lost'u", "Fringe" → "Fringe'i".</summary>
    public static string Belirtme(string ad)
    {
        var son = ad.LastOrDefault(char.IsLetter);
        var sonUnlu = ad.LastOrDefault(c => Unluler.Contains(c));
        var ek = char.ToLowerInvariant(sonUnlu) switch
        {
            'a' or 'ı' => "ı",
            'o' or 'u' => "u",
            'ö' or 'ü' => "ü",
            _ => "i",
        };
        var kaynastirma = son != default && Unluler.Contains(son) ? "y" : "";
        return $"{ad}'{kaynastirma}{ek}";
    }
}
