using Penrose.Core.Models;

namespace Penrose.Tests;

internal static class TestVerisi
{
    public static readonly DateOnly Bugun = new(2026, 12, 13);

    public static Bolum B(int sezon, int no, DateOnly? tarih) =>
        new(sezon, no, $"Bölüm {no}", null, tarih, 45, 8.0, null);

    public static Bolum Yayinda(int sezon, int no) => B(sezon, no, Bugun.AddDays(-30 + no));

    public static Sezon S(int no, params Bolum[] bolumler) =>
        new(no, $"Sezon {no}", bolumler.Length, null) { Bolumler = bolumler };

    public static HashSet<BolumAnahtari> Izlenen(params (int s, int b)[] liste) =>
        liste.Select(x => new BolumAnahtari(x.s, x.b)).ToHashSet();
}
