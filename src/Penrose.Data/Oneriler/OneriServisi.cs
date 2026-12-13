using Penrose.Core.Models;
using Penrose.Core.Oneriler;
using Penrose.Core.Servisler;

namespace Penrose.Data.Oneriler;

/// <summary>Öneri motorunu TMDB verisiyle besler: tohumların önerileri + benzerleri, popüler yedek; 30 dk önbellek.</summary>
public sealed class OneriServisi(ITmdbService tmdb, TimeProvider? zaman = null)
{
    private const int EsZamanli = 4;
    private static readonly TimeSpan Omur = TimeSpan.FromMinutes(30);
    private readonly TimeProvider _zaman = zaman ?? TimeProvider.System;
    private (string Imza, DateTimeOffset Zaman, IReadOnlyList<Oneri> Sonuc)? _onbellek;

    public async Task<IReadOnlyList<Oneri>> GetirAsync(IReadOnlyList<KutuphaneKaydi> kutuphane, bool yenile = false, CancellationToken ct = default)
    {
        // Kütüphane değişince (yeni puan, yeni kayıt) önbellek geçersiz olur.
        var imza = string.Join("|", kutuphane.OrderBy(k => k.Anahtar).Select(k => $"{k.Anahtar}:{k.Durum}:{k.Puan}:{k.Favori}"));
        if (!yenile && _onbellek is { } o && o.Imza == imza && _zaman.GetUtcNow() - o.Zaman < Omur) return o.Sonuc;

        var tohumlar = OneriMotoru.TohumlariSec(kutuphane);
        using var sinir = new SemaphoreSlim(EsZamanli);
        var adayGorevleri = tohumlar.Select(async t =>
        {
            await sinir.WaitAsync(ct);
            try
            {
                var d = await tmdb.DetayAsync(t.Tip, t.TmdbId, ct);
                return (t.Anahtar, Liste: (IReadOnlyList<Yapim>)[.. d.Oneriler, .. d.Benzerler]);
            }
            catch (PenroseException) { return (t.Anahtar, Liste: (IReadOnlyList<Yapim>)[]); }
            finally { sinir.Release(); }
        }).ToList();

        var populerGorev = PopulerAsync(ct);
        var turGorev = TurlerAsync(ct);
        var adaylar = await Task.WhenAll(adayGorevleri);

        var sonuc = OneriMotoru.Hesapla(new OneriGirdisi(
            kutuphane,
            adaylar.ToDictionary(a => a.Anahtar, a => a.Liste),
            await populerGorev,
            await turGorev));
        _onbellek = (imza, _zaman.GetUtcNow(), sonuc);
        return sonuc;
    }

    private async Task<IReadOnlyList<Yapim>> PopulerAsync(CancellationToken ct)
    {
        try { return await tmdb.TrendlerAsync(null, ct); }
        catch (PenroseException) { return []; }
    }

    private async Task<IReadOnlyDictionary<int, string>> TurlerAsync(CancellationToken ct)
    {
        try { return await tmdb.TurlerAsync(ct); }
        catch (PenroseException) { return new Dictionary<int, string>(); }
    }
}
