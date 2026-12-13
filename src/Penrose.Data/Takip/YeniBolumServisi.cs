using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;

namespace Penrose.Data.Takip;

/// <summary>Açılışta yeni bölüm kontrolü ve takvim için yaklaşan bölüm/vizyon listesi.</summary>
public sealed class YeniBolumServisi(ITmdbService tmdb, IUserDataService veri, TimeProvider? zaman = null)
{
    private readonly TakipServisi _takip = new(tmdb, veri);
    private readonly TimeProvider _zaman = zaman ?? TimeProvider.System;

    private DateOnly Bugun => DateOnly.FromDateTime(_zaman.GetLocalNow().DateTime);

    /// <summary>İzleniyor dizilerde son kontrolden beri çıkan, izlenmemiş bölümler. Kontrol zamanı kaydedilir.</summary>
    public async Task<IReadOnlyList<YeniBolum>> KontrolEtAsync(IReadOnlyList<KutuphaneKaydi> kutuphane, CancellationToken ct = default)
    {
        var simdi = _zaman.GetUtcNow();
        var sonKontrol = await veri.SonYeniBolumKontroluAsync(ct);
        var izlenen = kutuphane.Where(k => k.Durum == IzlemeDurumu.Izleniyor && k.Tip == MedyaTipi.Dizi).ToList();
        var takip = await _takip.DizileriGetirAsync(izlenen, Bugun, ct);
        var yeni = YeniBolumTespiti.Bul(takip.Select(t => (t.Dizi, t.Izlenenler)).ToList(), sonKontrol, simdi.UtcDateTime);
        // Bir dizi bile alınamadıysa kontrol zamanı ilerletilmez; o dizinin yeni bölümleri sonraki açılışta bildirilir.
        if (takip.Count == izlenen.Count)
            await veri.SonYeniBolumKontroluYazAsync(simdi.ToUnixTimeMilliseconds(), ct);
        return yeni;
    }

    /// <summary>Önümüzdeki 60 gün: izlenen/izlenecek dizilerin bölümleri ve izlenecek filmlerin vizyon tarihleri.</summary>
    public async Task<IReadOnlyList<YaklasanEtkinlik>> YaklasanlarAsync(IReadOnlyList<KutuphaneKaydi> kutuphane, CancellationToken ct = default)
    {
        var izlenecek = kutuphane.Where(k => k.Durum is IzlemeDurumu.Izleniyor or IzlemeDurumu.Izlenecek).ToList();
        var diziGorev = _takip.DizileriGetirAsync(izlenecek.Where(k => k.Tip == MedyaTipi.Dizi), Bugun, ct);
        var filmGorevleri = izlenecek.Where(k => k.Tip == MedyaTipi.Film).Select(async k =>
        {
            try { return (await tmdb.DetayAsync(MedyaTipi.Film, k.TmdbId, ct)).Yapim as Film; }
            catch (PenroseException) { return null; }
        });
        var filmler = (await Task.WhenAll(filmGorevleri)).OfType<Film>().ToList();
        var diziler = (await diziGorev).Select(t => t.Dizi).ToList();
        return YeniBolumTespiti.Yaklasanlar(diziler, filmler, Bugun);
    }
}
