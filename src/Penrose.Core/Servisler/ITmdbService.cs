using Penrose.Core.Models;

namespace Penrose.Core.Servisler;

public interface ITmdbService
{
    /// <param name="tip">null = film ve dizi birlikte.</param>
    Task<IReadOnlyList<Yapim>> TrendlerAsync(MedyaTipi? tip, CancellationToken ct = default);
    Task<IReadOnlyList<Yapim>> EnIyilerAsync(MedyaTipi tip, CancellationToken ct = default);
    /// <summary>Film ve dizi araması; kişi sonuçları atılır.</summary>
    Task<IReadOnlyList<Yapim>> AraAsync(string sorgu, int sayfa = 1, CancellationToken ct = default);
    Task<IReadOnlyList<Yapim>> KesfetAsync(MedyaTipi tip, IReadOnlyList<int> turler, int? yil, int sayfa = 1, CancellationToken ct = default);
    Task<YapimDetay> DetayAsync(MedyaTipi tip, int id, CancellationToken ct = default);
    Task<Sezon> SezonAsync(int diziId, int sezonNo, CancellationToken ct = default);
    /// <summary>Dizi detayı + tüm sezonların bölümleri (0. sezon hariç).</summary>
    Task<Dizi> DiziTumSezonlarAsync(int diziId, CancellationToken ct = default);
    /// <summary>Film ve dizi türleri birleşik (id → Türkçe ad).</summary>
    Task<IReadOnlyDictionary<int, string>> TurlerAsync(CancellationToken ct = default);
    /// <param name="boyut">"w92", "w185", "w342", "w780", "w1280", "original"…</param>
    string? GorselUrl(string? yol, string boyut);
}
