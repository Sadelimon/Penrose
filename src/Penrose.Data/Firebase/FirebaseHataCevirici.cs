namespace Penrose.Data.Firebase;

public static class FirebaseHataCevirici
{
    public const string AgHatasi = "Sunucuya bağlanılamadı. İnternet bağlantınızı kontrol edin.";

    /// <summary>Firebase hata mesajı ("KOD" ya da "KOD : açıklama") → Türkçe kullanıcı mesajı.</summary>
    public static string Cevir(string mesaj)
    {
        var kod = mesaj.Split(':', 2)[0].Trim();
        return kod switch
        {
            "EMAIL_EXISTS" => "Bu e-posta ile zaten bir hesap var.",
            "INVALID_LOGIN_CREDENTIALS" or "INVALID_PASSWORD" or "EMAIL_NOT_FOUND" => "E-posta veya şifre hatalı.",
            "INVALID_EMAIL" => "Geçerli bir e-posta adresi girin.",
            "WEAK_PASSWORD" => "Şifre en az 6 karakter olmalı.",
            "TOO_MANY_ATTEMPTS_TRY_LATER" => "Çok fazla deneme yapıldı, biraz sonra tekrar deneyin.",
            "USER_DISABLED" => "Bu hesap devre dışı bırakılmış.",
            "INVALID_REFRESH_TOKEN" or "TOKEN_EXPIRED" or "INVALID_ID_TOKEN" => "Oturumun süresi doldu, lütfen tekrar giriş yapın.",
            _ => $"Beklenmeyen bir hata oluştu ({kod}).",
        };
    }
}
