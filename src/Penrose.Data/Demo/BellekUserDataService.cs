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
