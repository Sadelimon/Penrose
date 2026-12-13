using Penrose.Core.Istatistik;
using Penrose.Core.Models;
using static Penrose.Tests.TestVerisi;

namespace Penrose.Tests;

public class IstatistikTests
{
    private static readonly IReadOnlyDictionary<int, string> TurAdlari =
        new Dictionary<int, string> { [18] = "Dram", [35] = "Komedi" };

    private static KutuphaneKaydi K(MedyaTipi tip, int id, IzlemeDurumu d, int? puan, int? sure, params int[] turler) => new()
    {
        TmdbId = id, Tip = tip, Durum = d, Puan = puan, SureDakika = sure, Baslik = $"Y{id}", TurIdleri = [.. turler],
    };

    private static readonly Dictionary<int, IReadOnlyDictionary<BolumAnahtari, long>> BosIzleme = [];

    [Fact]
    public void Istatistik_bos_kutuphanede_sifirlar_ve_ortalama_0()
    {
        var s = ProfilIstatistikleri.Hesapla([], BosIzleme, TurAdlari, Bugun);

        Assert.Equal(0, s.IzlenenFilm);
        Assert.Equal(0, s.IzlenenBolum);
        Assert.Equal(0, s.ToplamDakika);
        Assert.Equal(0, s.OrtalamaPuan);
        Assert.Empty(s.Turler);
        Assert.Equal(12, s.AylikIzleme.Count);
    }

    [Fact]
    public void ToplamDakika_film_suresi_arti_bolum_sureleri()
    {
        var kut = new[]
        {
            K(MedyaTipi.Film, 1, IzlemeDurumu.Izlendi, 8, 120),
            K(MedyaTipi.Film, 2, IzlemeDurumu.Izlenecek, null, 90),
            K(MedyaTipi.Dizi, 3, IzlemeDurumu.Izleniyor, 6, 45),
        };
        var ms = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
        var izleme = new Dictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>
        {
            [3] = new Dictionary<BolumAnahtari, long> { [new(1, 1)] = ms, [new(1, 2)] = ms },
        };
        var s = ProfilIstatistikleri.Hesapla(kut, izleme, TurAdlari, Bugun);

        Assert.Equal(120 + 2 * 45, s.ToplamDakika);
        Assert.Equal(1, s.IzlenenFilm);
        Assert.Equal(2, s.IzlenenBolum);
        Assert.Equal(1, s.TakipEdilenDizi);
        Assert.Equal(7, s.OrtalamaPuan);
        Assert.Equal(2, s.AylikIzleme[^1].Adet);
    }

    [Fact]
    public void Bolum_suresi_bilinmiyorsa_45_dk_sayilir()
    {
        var kut = new[] { K(MedyaTipi.Dizi, 3, IzlemeDurumu.Izleniyor, null, null) };
        var izleme = new Dictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>
        {
            [3] = new Dictionary<BolumAnahtari, long> { [new(1, 1)] = 0 },
        };

        Assert.Equal(45, ProfilIstatistikleri.Hesapla(kut, izleme, TurAdlari, Bugun).ToplamDakika);
    }

    [Fact]
    public void Turler_adet_sirali()
    {
        var kut = new[]
        {
            K(MedyaTipi.Film, 1, IzlemeDurumu.Izlendi, null, null, 35),
            K(MedyaTipi.Film, 2, IzlemeDurumu.Izlendi, null, null, 18, 35),
            K(MedyaTipi.Film, 3, IzlemeDurumu.Izlendi, null, null, 99),
        };
        var s = ProfilIstatistikleri.Hesapla(kut, BosIzleme, TurAdlari, Bugun);

        Assert.Equal(new TurPayi("Komedi", 2), s.Turler[0]);
        Assert.Equal(new TurPayi("Dram", 1), s.Turler[1]);
        Assert.Equal(2, s.Turler.Count);
    }
}
