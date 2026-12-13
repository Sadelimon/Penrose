using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;

namespace Penrose.WinForms.Altyapi;

/// <summary>Sayfalar arasında paylaşılan kullanıcı verisi (kütüphane, tür adları, yeni bölümler).</summary>
public sealed class UygulamaDurumu(IUserDataService veri, ITmdbService tmdb)
{
    private List<KutuphaneKaydi> _kutuphane = [];

    public IReadOnlyList<KutuphaneKaydi> Kutuphane => _kutuphane;
    public IReadOnlyDictionary<int, string> TurAdlari { get; private set; } = new Dictionary<int, string>();
    public IReadOnlyList<YeniBolum> YeniBolumler { get; private set; } = [];
    public string? VeriHatasi { get; private set; }

    /// <summary>Kütüphane, bölüm işareti ya da yeni bölüm listesi değiştiğinde.</summary>
    public event Action? Degisti;

    public static long SimdiMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public async Task YenileAsync()
    {
        try { TurAdlari = await tmdb.TurlerAsync(); }
        catch (PenroseException) { /* tür adları olmadan da çalışır */ }

        try
        {
            _kutuphane = [.. await veri.KutuphaneAsync()];
            VeriHatasi = null;
        }
        catch (PenroseException ex)
        {
            _kutuphane = [];
            VeriHatasi = ex.Message;
        }
        Degisti?.Invoke();
    }

    public KutuphaneKaydi? Bul(string anahtar) => _kutuphane.FirstOrDefault(k => k.Anahtar == anahtar);

    public async Task KaydetAsync(KutuphaneKaydi kayit)
    {
        kayit.Guncellenme = SimdiMs;
        if (kayit.Eklenme == 0) kayit.Eklenme = kayit.Guncellenme;
        await veri.KaydetAsync(kayit);
        _kutuphane.RemoveAll(k => k.Anahtar == kayit.Anahtar);
        _kutuphane.Add(kayit);
        Degisti?.Invoke();
    }

    public async Task SilAsync(string anahtar)
    {
        await veri.SilAsync(anahtar);
        _kutuphane.RemoveAll(k => k.Anahtar == anahtar);
        Degisti?.Invoke();
    }

    public void YeniBolumleriAyarla(IReadOnlyList<YeniBolum> liste)
    {
        YeniBolumler = liste;
        Degisti?.Invoke();
    }

    /// <summary>Bölüm işaretlendikten sonra yeni bölüm listesini günceller ve dinleyicileri uyarır.</summary>
    public void BolumlerDegisti(int diziId, IReadOnlySet<BolumAnahtari> izlenenler)
    {
        YeniBolumler = YeniBolumler.Where(y => y.Dizi.TmdbId != diziId || !izlenenler.Contains(y.Bolum.Anahtar)).ToList();
        Degisti?.Invoke();
    }

    public void Temizle()
    {
        _kutuphane = [];
        YeniBolumler = [];
        VeriHatasi = null;
    }
}
