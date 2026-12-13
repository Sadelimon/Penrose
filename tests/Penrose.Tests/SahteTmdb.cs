using Penrose.Core.Models;
using Penrose.Core.Servisler;

namespace Penrose.Tests;

/// <summary>Bellekteki dizi/film tanımlarından yanıt veren sahte TMDB.</summary>
internal sealed class SahteTmdb : ITmdbService
{
    public Dictionary<int, Dizi> Diziler { get; } = [];
    public Dictionary<string, YapimDetay> Detaylar { get; } = [];
    public List<Yapim> Trendler { get; } = [];
    public int DiziIstekSayisi, DetayIstekSayisi;

    public Task<Dizi> DiziTumSezonlarAsync(int diziId, CancellationToken ct = default)
    {
        Interlocked.Increment(ref DiziIstekSayisi);
        return Diziler.TryGetValue(diziId, out var d) ? Task.FromResult(d) : throw new PenroseException("yok");
    }

    public Task<YapimDetay> DetayAsync(MedyaTipi tip, int id, CancellationToken ct = default)
    {
        Interlocked.Increment(ref DetayIstekSayisi);
        return
            Detaylar.TryGetValue($"{tip.TmdbAdi()}_{id}", out var d) ? Task.FromResult(d) : throw new PenroseException("yok");
    }

    public Task<IReadOnlyList<Yapim>> TrendlerAsync(MedyaTipi? tip, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Yapim>>(Trendler.Where(y => tip is null || y.Tip == tip).ToList());

    public Task<IReadOnlyList<Yapim>> EnIyilerAsync(MedyaTipi tip, CancellationToken ct = default) => TrendlerAsync(tip, ct);
    public Task<IReadOnlyList<Yapim>> AraAsync(string sorgu, int sayfa = 1, CancellationToken ct = default) => TrendlerAsync(null, ct);
    public Task<IReadOnlyList<Yapim>> KesfetAsync(MedyaTipi tip, IReadOnlyList<int> turler, int? yil, int sayfa = 1, CancellationToken ct = default) => TrendlerAsync(tip, ct);
    public Task<Sezon> SezonAsync(int diziId, int sezonNo, CancellationToken ct = default) => Task.FromResult(Diziler[diziId].Sezonlar.First(s => s.No == sezonNo));
    public Task<IReadOnlyDictionary<int, string>> TurlerAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyDictionary<int, string>>(new Dictionary<int, string>());
    public string? GorselUrl(string? yol, string boyut) => yol;
}
