namespace Penrose.Core.Models;

public enum IzlemeDurumu { Izlenecek, Izleniyor, Bitti, Birakildi, Izlendi }

public static class IzlemeDurumuUzanti
{
    public static string Turkce(this IzlemeDurumu d) => d switch
    {
        IzlemeDurumu.Izlenecek => "İzlenecek",
        IzlemeDurumu.Izleniyor => "İzleniyor",
        IzlemeDurumu.Bitti => "Bitti",
        IzlemeDurumu.Birakildi => "Bırakıldı",
        IzlemeDurumu.Izlendi => "İzlendi",
        _ => d.ToString(),
    };

    /// <summary>Bu yapım tipinde seçilebilecek durumlar.</summary>
    public static IReadOnlyList<IzlemeDurumu> Secenekler(MedyaTipi tip) => tip == MedyaTipi.Film
        ? [IzlemeDurumu.Izlenecek, IzlemeDurumu.Izlendi]
        : [IzlemeDurumu.Izleniyor, IzlemeDurumu.Izlenecek, IzlemeDurumu.Bitti, IzlemeDurumu.Birakildi];
}

/// <summary>Kullanıcının bir yapımla ilişkisi (Firebase'de saklanır).</summary>
public sealed class KutuphaneKaydi
{
    public int TmdbId { get; set; }
    public MedyaTipi Tip { get; set; }
    public IzlemeDurumu? Durum { get; set; }
    public int? Puan { get; set; }
    public bool Favori { get; set; }
    public long Eklenme { get; set; }
    public long Guncellenme { get; set; }
    public string Baslik { get; set; } = "";
    public string? PosterYolu { get; set; }
    public List<int> TurIdleri { get; set; } = [];

    /// <summary>Film süresi ya da dizinin ortalama bölüm süresi (dakika).</summary>
    public int? SureDakika { get; set; }

    public string Anahtar => $"{Tip.TmdbAdi()}_{TmdbId}";

    /// <summary>Değişiklik kaydedilene kadar üzerinde çalışılacak bağımsız kopya.</summary>
    public KutuphaneKaydi Kopya()
    {
        var k = (KutuphaneKaydi)MemberwiseClone();
        k.TurIdleri = [.. TurIdleri];
        return k;
    }

    /// <summary>Liste ekranlarında poster kartı için hafif yapım nesnesi.</summary>
    public Yapim YapimOlustur() => Tip == MedyaTipi.Film
        ? new Film { TmdbId = TmdbId, Baslik = Baslik, PosterYolu = PosterYolu, TurIdleri = TurIdleri, SureDakika = SureDakika }
        : new Dizi { TmdbId = TmdbId, Baslik = Baslik, PosterYolu = PosterYolu, TurIdleri = TurIdleri, BolumSuresi = SureDakika };

    public static KutuphaneKaydi Olustur(Yapim y, long simdiMs) => new()
    {
        TmdbId = y.TmdbId,
        Tip = y.Tip,
        Baslik = y.Baslik,
        PosterYolu = y.PosterYolu,
        TurIdleri = [.. y.TurIdleri],
        SureDakika = y switch { Film f => f.SureDakika, Dizi d => d.BolumSuresi, _ => null },
        Eklenme = simdiMs,
        Guncellenme = simdiMs,
    };
}
