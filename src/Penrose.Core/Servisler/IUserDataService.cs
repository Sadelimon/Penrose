using Penrose.Core.Models;

namespace Penrose.Core.Servisler;

/// <summary>Oturum açmış kullanıcının verisi. Arayüz Firebase'i bilmez.</summary>
public interface IUserDataService
{
    Task<IReadOnlyList<KutuphaneKaydi>> KutuphaneAsync(CancellationToken ct = default);
    Task KaydetAsync(KutuphaneKaydi kayit, CancellationToken ct = default);
    Task SilAsync(string anahtar, CancellationToken ct = default);
    Task<IReadOnlySet<BolumAnahtari>> IzlenenBolumlerAsync(int diziId, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, IReadOnlyDictionary<BolumAnahtari, long>>> TumBolumIzlemeleriAsync(CancellationToken ct = default);
    Task BolumleriIsaretleAsync(int diziId, IEnumerable<BolumAnahtari> bolumler, bool izlendi, CancellationToken ct = default);

    /// <summary>İşaretleme ve kaldırmayı tek istekte yapar; yarım kalmış kayıt oluşmaz.</summary>
    Task BolumleriGuncelleAsync(int diziId, IEnumerable<BolumAnahtari> isaretle, IEnumerable<BolumAnahtari> kaldir, CancellationToken ct = default);
    Task<long?> SonYeniBolumKontroluAsync(CancellationToken ct = default);
    Task SonYeniBolumKontroluYazAsync(long ms, CancellationToken ct = default);
    Task ProfilYazAsync(string eposta, string gorunenAd, CancellationToken ct = default);
}
