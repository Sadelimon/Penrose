namespace Penrose.Core.Servisler;

public interface IAuthService
{
    KullaniciOturumu? Oturum { get; }
    Task<KullaniciOturumu> GirisAsync(string eposta, string sifre, bool hatirla, CancellationToken ct = default);
    Task<KullaniciOturumu> KayitAsync(string eposta, string sifre, string gorunenAd, CancellationToken ct = default);
    /// <summary>"Beni hatırla" ile saklanan oturumu açar; yoksa ya da geçersizse false.</summary>
    Task<bool> KayitliOturumuAcAsync(CancellationToken ct = default);
    Task<string> GecerliTokenAsync(bool zorlaYenile = false, CancellationToken ct = default);
    void CikisYap();
}

public interface ISessionStore
{
    void Kaydet(string refreshToken);
    string? Oku();
    void Sil();
}
