using Penrose.Core.Models;

namespace Penrose.Core.Takip;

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

    public static IReadOnlyList<BolumAnahtari> SezonunTumu(Sezon sezon, DateOnly bugun) =>
        sezon.Bolumler.Where(b => b.YayinlandiMi(bugun)).Select(b => b.Anahtar).ToList();

    private static IEnumerable<Bolum> AnaBolumler(IReadOnlyList<Sezon> sezonlar) =>
        sezonlar.Where(s => s.No >= 1)
            .OrderBy(s => s.No)
            .SelectMany(s => s.Bolumler.OrderBy(b => b.No));
}
