using System.Collections.Concurrent;
using Penrose.Core.Models;
using Penrose.Core.Servisler;

namespace Penrose.Data.Demo;

/// <summary>Bellek içi kullanıcı verisi: "--demo" kipinde ve testlerde Firebase yerine kullanılır.</summary>
public sealed class BellekUserDataService : IUserDataService
{
    private readonly ConcurrentDictionary<string, KutuphaneKaydi> _kutuphane = new();
    private readonly ConcurrentDictionary<int, ConcurrentDictionary<BolumAnahtari, long>> _bolumler = new();
    private long? _sonKontrol;

    /// <summary>Sunum ve deneme için birkaç dizi/film ve izlenmiş bölümlerle dolu örnek.</summary>
    public static BellekUserDataService DemoIle(long simdiMs)
    {
        var s = new BellekUserDataService();
        const long Gun = 86_400_000;
        void Ekle(int id, MedyaTipi tip, string baslik, IzlemeDurumu durum, int gunOnce, int? puan = null, bool favori = false)
        {
            var k = new KutuphaneKaydi
            {
                TmdbId = id, Tip = tip, Baslik = baslik, Durum = durum, Puan = puan, Favori = favori,
                Eklenme = simdiMs - (gunOnce + 30) * Gun, Guncellenme = simdiMs - gunOnce * Gun,
            };
            s._kutuphane[k.Anahtar] = k;
        }
        void Izle(int diziId, int sezon, int sonBolum, int gunOnce)
        {
            var d = s._bolumler.GetOrAdd(diziId, _ => new());
            for (var b = 1; b <= sonBolum; b++) d[new BolumAnahtari(sezon, b)] = simdiMs - gunOnce * Gun;
        }

        Ekle(94997, MedyaTipi.Dizi, "House of the Dragon", IzlemeDurumu.Izleniyor, 1, 8);
        Izle(94997, 1, 10, 40); Izle(94997, 2, 3, 1);
        Ekle(70523, MedyaTipi.Dizi, "Dark", IzlemeDurumu.Izleniyor, 3, 10, favori: true);
        Izle(70523, 1, 10, 20); Izle(70523, 2, 4, 3);
        Ekle(100088, MedyaTipi.Dizi, "The Last of Us", IzlemeDurumu.Izleniyor, 6, 9);
        Izle(100088, 1, 9, 50); Izle(100088, 2, 2, 6);
        Ekle(1399, MedyaTipi.Dizi, "Game of Thrones", IzlemeDurumu.Bitti, 90, 9);
        for (var se = 1; se <= 8; se++) Izle(1399, se, se < 7 ? 10 : se == 7 ? 7 : 6, 90 + (8 - se) * 20);
        Ekle(66732, MedyaTipi.Dizi, "Stranger Things", IzlemeDurumu.Izlenecek, 10);
        Ekle(4614, MedyaTipi.Dizi, "NCIS", IzlemeDurumu.Izleniyor, 8, 7);          // yayında: yeni bölüm bildirimi
        Ekle(79744, MedyaTipi.Dizi, "The Rookie", IzlemeDurumu.Izleniyor, 12, 8);  // yeni sezon takvimde
        Ekle(27205, MedyaTipi.Film, "Başlangıç", IzlemeDurumu.Izlendi, 15, 10, favori: true);
        Ekle(157336, MedyaTipi.Film, "Yıldızlararası", IzlemeDurumu.Izlendi, 45, 9);
        Ekle(693134, MedyaTipi.Film, "Dune: Çöl Gezegeni Bölüm İki", IzlemeDurumu.Izlenecek, 5);
        return s;
    }

    /// <summary>Demo'da sezon sayısı bilinmeyen diziler: hedef bölüme kadar (dahil) yayınlanmış her şeyi işaretler.</summary>
    public static readonly IReadOnlyList<(int DiziId, BolumAnahtari Hedef)> DemoBurayaKadar =
        [(4614, new BolumAnahtari(24, 7)), (79744, new BolumAnahtari(8, 18))];

    public static async Task DemoBolumleriniTamamlaAsync(BellekUserDataService veri, ITmdbService tmdb,
        IEnumerable<(int DiziId, BolumAnahtari Hedef)> hedefler, DateOnly bugun)
    {
        foreach (var (id, hedef) in hedefler)
        {
            try
            {
                var dizi = await tmdb.DiziTumSezonlarAsync(id);
                await veri.BolumleriIsaretleAsync(id, Core.Takip.IlerlemeHesaplayici.BurayaKadar(dizi.Sezonlar, hedef, bugun), true);
            }
            catch (PenroseException) { /* çevrimdışı demo: dizi ilerlemesiz kalır */ }
        }
    }

    public Task<IReadOnlyList<KutuphaneKaydi>> KutuphaneAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<KutuphaneKaydi>>(_kutuphane.Values.ToList());

    public Task KaydetAsync(KutuphaneKaydi kayit, CancellationToken ct = default)
    {
        _kutuphane[kayit.Anahtar] = kayit;
        return Task.CompletedTask;
    }

    public Task SilAsync(string anahtar, CancellationToken ct = default)
    {
        _kutuphane.TryRemove(anahtar, out _);
        return Task.CompletedTask;
    }

    public Task<IReadOnlySet<BolumAnahtari>> IzlenenBolumlerAsync(int diziId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlySet<BolumAnahtari>>(
            _bolumler.TryGetValue(diziId, out var b) ? b.Keys.ToHashSet() : new HashSet<BolumAnahtari>());

    public Task<IReadOnlyDictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>> TumBolumIzlemeleriAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyDictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>>(
            _bolumler.Where(x => !x.Value.IsEmpty)
                .ToDictionary(x => x.Key, x => (IReadOnlyDictionary<BolumAnahtari, long>)x.Value.ToDictionary()));

    public Task BolumleriIsaretleAsync(int diziId, IEnumerable<BolumAnahtari> bolumler, bool izlendi, CancellationToken ct = default)
    {
        var d = _bolumler.GetOrAdd(diziId, _ => new());
        var simdi = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        foreach (var b in bolumler)
            if (izlendi) d[b] = simdi; else d.TryRemove(b, out _);
        return Task.CompletedTask;
    }

    public Task<long?> SonYeniBolumKontroluAsync(CancellationToken ct = default) => Task.FromResult(_sonKontrol);

    public Task SonYeniBolumKontroluYazAsync(long ms, CancellationToken ct = default)
    {
        _sonKontrol = ms;
        return Task.CompletedTask;
    }

    public Task ProfilYazAsync(string eposta, string gorunenAd, CancellationToken ct = default) => Task.CompletedTask;
}

/// <summary>Demo kipinde sabit, sahte oturum.</summary>
public sealed class DemoAuthService : IAuthService
{
    public KullaniciOturumu? Oturum { get; private set; } =
        new("demo", "demo@penrose.app", "Demo Kullanıcı", "demo", "demo", DateTimeOffset.MaxValue);

    public Task<KullaniciOturumu> GirisAsync(string eposta, string sifre, bool hatirla, CancellationToken ct = default) =>
        Task.FromResult(Oturum ??= new("demo", eposta, "Demo Kullanıcı", "demo", "demo", DateTimeOffset.MaxValue));

    public Task<KullaniciOturumu> KayitAsync(string eposta, string sifre, string gorunenAd, CancellationToken ct = default) =>
        GirisAsync(eposta, sifre, true, ct);

    public Task<bool> KayitliOturumuAcAsync(CancellationToken ct = default) => Task.FromResult(Oturum is not null);
    public Task<string> GecerliTokenAsync(bool zorlaYenile = false, CancellationToken ct = default) => Task.FromResult("demo");
    public void CikisYap() => Oturum = null;
}
