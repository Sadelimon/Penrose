using Penrose.Core.Models;

namespace Penrose.Core.Takip;

/// <summary>Tek seferde işaretlenecek ve işareti kaldırılacak bölümler.</summary>
public sealed record BolumDegisikligi(IReadOnlyList<BolumAnahtari> Isaretle, IReadOnlyList<BolumAnahtari> Kaldir);

/// <summary>Dizi ilerlemesi ve toplu işaretleme hesapları. 0. sezon (özel bölümler) hiçbir hesaba katılmaz.</summary>
public static class IlerlemeHesaplayici
{
    public static DiziIlerlemesi Hesapla(
        IReadOnlyList<Sezon> sezonlar, IReadOnlySet<BolumAnahtari> izlenenler, DateOnly bugun)
    {
        var bolumler = AnaBolumler(sezonlar).ToList();
        var yayinlanan = bolumler.Where(b => b.YayinlandiMi(bugun)).ToList();
        var izlenen = yayinlanan.Count(b => izlenenler.Contains(b.Anahtar));
        var siradaki = yayinlanan.FirstOrDefault(b => !izlenenler.Contains(b.Anahtar));
        var yuzde = yayinlanan.Count == 0 ? 0 : Math.Round(100.0 * izlenen / yayinlanan.Count, 1);
        return new DiziIlerlemesi(izlenen, yayinlanan.Count, bolumler.Count, siradaki, yuzde);
    }

    /// <summary>Hedef bölüm dahil, ondan önceki tüm yayınlanmış bölümler.</summary>
    public static IReadOnlyList<BolumAnahtari> BurayaKadar(
        IReadOnlyList<Sezon> sezonlar, BolumAnahtari hedef, DateOnly bugun) =>
        AnaBolumler(sezonlar)
            .Where(b => b.YayinlandiMi(bugun) && b.Anahtar.CompareTo(hedef) <= 0)
            .Select(b => b.Anahtar)
            .ToList();

    /// <summary>
    /// İzleme konumunu hedefe getirir: öncesindeki eksikler işaretlenir, sonrasında izlenmiş görünenler kaldırılır.
    /// Zaten izlenmiş bölümler listede yer almaz; izlenme tarihleri değişmez.
    /// </summary>
    public static BolumDegisikligi BurayaKadarDegisikligi(
        IReadOnlyList<Sezon> sezonlar, BolumAnahtari hedef, IReadOnlySet<BolumAnahtari> izlenenler, DateOnly bugun) =>
        new(BurayaKadar(sezonlar, hedef, bugun).Where(a => !izlenenler.Contains(a)).ToList(),
            izlenenler.Where(a => a.Sezon >= 1 && a.CompareTo(hedef) > 0).Order().ToList());

    /// <summary>Bölüm işaretleri değişince dizinin yeni durumu: izlemeye başlandıysa ya da biten diziden geri alındıysa İzleniyor.</summary>
    public static IzlemeDurumu? DurumuGuncelle(IzlemeDurumu? durum, bool isaretlendi, bool kaldirildi) => durum switch
    {
        null or IzlemeDurumu.Izlenecek when isaretlendi => IzlemeDurumu.Izleniyor,
        IzlemeDurumu.Bitti when kaldirildi => IzlemeDurumu.Izleniyor,
        _ => durum,
    };

    public static IReadOnlyList<BolumAnahtari> SezonunTumu(Sezon sezon, DateOnly bugun) =>
        sezon.Bolumler.Where(b => b.YayinlandiMi(bugun)).Select(b => b.Anahtar).ToList();

    private static IEnumerable<Bolum> AnaBolumler(IReadOnlyList<Sezon> sezonlar) =>
        sezonlar.Where(s => s.No >= 1)
            .OrderBy(s => s.No)
            .SelectMany(s => s.Bolumler.OrderBy(b => b.No));
}
