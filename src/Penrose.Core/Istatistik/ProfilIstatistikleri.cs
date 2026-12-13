using Penrose.Core.Models;

namespace Penrose.Core.Istatistik;

public sealed record TurPayi(string Tur, int Adet);

public sealed record AylikDeger(DateOnly Ay, int Adet);

public sealed record ProfilIstatistikleri(
    int IzlenenFilm, int IzlenenBolum, int ToplamDakika, int TakipEdilenDizi, double OrtalamaPuan,
    IReadOnlyList<TurPayi> Turler, IReadOnlyList<AylikDeger> AylikIzleme)
{
    public const int VarsayilanBolumSuresi = 45;

    public static ProfilIstatistikleri Hesapla(
        IReadOnlyList<KutuphaneKaydi> kutuphane,
        IReadOnlyDictionary<int, IReadOnlyDictionary<BolumAnahtari, long>> bolumIzlemeleri,
        IReadOnlyDictionary<int, string> turAdlari,
        DateOnly bugun)
    {
        var filmler = kutuphane.Where(k => k.Tip == MedyaTipi.Film && k.Durum == IzlemeDurumu.Izlendi).ToList();
        var diziler = kutuphane.Where(k => k.Tip == MedyaTipi.Dizi).ToDictionary(k => k.TmdbId);

        var bolumSayisi = bolumIzlemeleri.Values.Sum(b => b.Count);
        var dakika = filmler.Sum(f => f.SureDakika ?? 0)
            + bolumIzlemeleri.Sum(x => x.Value.Count *
                (diziler.GetValueOrDefault(x.Key)?.SureDakika ?? VarsayilanBolumSuresi));

        var puanlar = kutuphane.Where(k => k.Puan.HasValue).Select(k => k.Puan!.Value).ToList();
        var ortalama = puanlar.Count == 0 ? 0 : Math.Round(puanlar.Average(), 1);

        var turler = kutuphane
            .Where(k => k.Durum is IzlemeDurumu.Izlendi or IzlemeDurumu.Izleniyor or IzlemeDurumu.Bitti || k.Favori)
            .SelectMany(k => k.TurIdleri)
            .Where(turAdlari.ContainsKey)
            .GroupBy(t => t)
            .Select(g => new TurPayi(turAdlari[g.Key], g.Count()))
            .OrderByDescending(t => t.Adet).ThenBy(t => t.Tur)
            .ToList();

        var buAy = new DateOnly(bugun.Year, bugun.Month, 1);
        var aylar = Enumerable.Range(0, 12).Select(i => buAy.AddMonths(i - 11)).ToList();
        var zamanlar = bolumIzlemeleri.Values.SelectMany(b => b.Values)
            .Concat(filmler.Select(f => f.Guncellenme))
            .Select(ms => DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime))
            .Select(d => new DateOnly(d.Year, d.Month, 1))
            .GroupBy(d => d).ToDictionary(g => g.Key, g => g.Count());

        return new ProfilIstatistikleri(
            filmler.Count, bolumSayisi, dakika,
            kutuphane.Count(k => k.Tip == MedyaTipi.Dizi && k.Durum == IzlemeDurumu.Izleniyor),
            ortalama, turler,
            aylar.Select(a => new AylikDeger(a, zamanlar.GetValueOrDefault(a))).ToList());
    }
}
