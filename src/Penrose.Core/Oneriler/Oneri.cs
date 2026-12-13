using Penrose.Core.Models;

namespace Penrose.Core.Oneriler;

public sealed record Oneri(Yapim Yapim, double Skor, string Gerekce);

public sealed record OneriGirdisi(
    IReadOnlyList<KutuphaneKaydi> Kutuphane,
    IReadOnlyDictionary<string, IReadOnlyList<Yapim>> TohumAdaylari,
    IReadOnlyList<Yapim> PopulerYedek,
    IReadOnlyDictionary<int, string> TurAdlari);
