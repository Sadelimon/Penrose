namespace Penrose.Core.Servisler;

public sealed record KullaniciOturumu(
    string Uid, string Eposta, string GorunenAd, string IdToken, string RefreshToken, DateTimeOffset BitisZamani);
