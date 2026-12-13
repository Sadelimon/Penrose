using Penrose.Core.Models;

namespace Penrose.Core.Takip;

public sealed record YeniBolum(Dizi Dizi, Bolum Bolum);

public sealed record YaklasanEtkinlik(DateOnly Tarih, string Baslik, string Altyazi, Yapim Yapim);

public static class YeniBolumTespiti
{
    public static readonly TimeSpan IlkKontrolPenceresi = TimeSpan.FromDays(7);

    /// <summary>
    /// Son kontrolden sonra yayınlanmış ve henüz izlenmemiş bölümler.
    /// Son kontrol bilinmiyorsa son 7 gün esas alınır (ilk açılışta bildirim yağmuru olmasın diye).
    /// </summary>
    public static IReadOnlyList<YeniBolum> Bul(
        IReadOnlyList<(Dizi Dizi, IReadOnlySet<BolumAnahtari> Izlenenler)> takip,
        long? sonKontrolMs, DateTime simdiUtc)
    {
        var bugun = DateOnly.FromDateTime(simdiUtc);
        var esik = sonKontrolMs is { } ms
            ? DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime
            : simdiUtc - IlkKontrolPenceresi;

        return takip
            .SelectMany(t => t.Dizi.Sezonlar.Where(s => s.No >= 1)
                .SelectMany(s => s.Bolumler)
                .Where(b => b.YayinTarihi is { } tarih
                            && tarih.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) > esik
                            && b.YayinlandiMi(bugun)
                            && !t.Izlenenler.Contains(b.Anahtar))
                .Select(b => new YeniBolum(t.Dizi, b)))
            .OrderBy(y => y.Bolum.YayinTarihi)
            .ToList();
    }

    public static IReadOnlyList<YaklasanEtkinlik> Yaklasanlar(
        IReadOnlyList<Dizi> diziler, IReadOnlyList<Film> filmler, DateOnly bugun, int gun = 60)
    {
        var son = bugun.AddDays(gun);
        bool Aralikta(DateOnly? t) => t is { } d && d >= bugun && d <= son;

        var bolumler = diziler.SelectMany(d => d.Sezonlar.Where(s => s.No >= 1)
            .SelectMany(s => s.Bolumler)
            .Where(b => Aralikta(b.YayinTarihi))
            .Select(b => new YaklasanEtkinlik(b.YayinTarihi!.Value, d.Baslik, $"{b.Kod} · {b.Ad}", d)));
        var vizyonlar = filmler.Where(f => Aralikta(f.Tarih))
            .Select(f => new YaklasanEtkinlik(f.Tarih!.Value, f.Baslik, "Vizyon", f));

        return bolumler.Concat(vizyonlar).OrderBy(e => e.Tarih).ThenBy(e => e.Baslik).ToList();
    }
}
