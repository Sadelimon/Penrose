using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;

namespace Penrose.Data.Takip;

public sealed record DiziTakip(KutuphaneKaydi Kayit, Dizi Dizi, IReadOnlySet<BolumAnahtari> Izlenenler, DiziIlerlemesi Ilerleme);

/// <summary>Kütüphanedeki dizilerin tüm sezonlarını ve kullanıcının izleme durumunu birleştirir.</summary>
public sealed class TakipServisi(ITmdbService tmdb, IUserDataService veri)
{
    private const int EsZamanli = 4;

    public async Task<IReadOnlyList<DiziTakip>> DizileriGetirAsync(
        IEnumerable<KutuphaneKaydi> kayitlar, DateOnly bugun, CancellationToken ct = default)
    {
        var diziler = kayitlar.Where(k => k.Tip == MedyaTipi.Dizi).ToList();
        if (diziler.Count == 0) return [];

        var izlemeler = await veri.TumBolumIzlemeleriAsync(ct);
        using var sinir = new SemaphoreSlim(EsZamanli);
        var gorevler = diziler.Select(async k =>
        {
            await sinir.WaitAsync(ct);
            try
            {
                var dizi = await tmdb.DiziTumSezonlarAsync(k.TmdbId, ct);
                IReadOnlySet<BolumAnahtari> izlenen = izlemeler.TryGetValue(k.TmdbId, out var b)
                    ? b.Keys.ToHashSet() : new HashSet<BolumAnahtari>();
                return new DiziTakip(k, dizi, izlenen, IlerlemeHesaplayici.Hesapla(dizi.Sezonlar, izlenen, bugun));
            }
            catch (PenroseException)
            {
                return null;
            }
            finally { sinir.Release(); }
        });
        return (await Task.WhenAll(gorevler)).OfType<DiziTakip>().ToList();
    }
}
