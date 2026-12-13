using Penrose.Data.Firebase;

namespace Penrose.Tests;

public class FirebaseHataTests
{
    [Theory]
    [InlineData("EMAIL_EXISTS", "Bu e-posta ile zaten bir hesap var.")]
    [InlineData("INVALID_LOGIN_CREDENTIALS", "E-posta veya şifre hatalı.")]
    [InlineData("INVALID_PASSWORD", "E-posta veya şifre hatalı.")]
    [InlineData("EMAIL_NOT_FOUND", "E-posta veya şifre hatalı.")]
    [InlineData("INVALID_EMAIL", "Geçerli bir e-posta adresi girin.")]
    [InlineData("WEAK_PASSWORD : Password should be at least 6 characters", "Şifre en az 6 karakter olmalı.")]
    [InlineData("TOO_MANY_ATTEMPTS_TRY_LATER : Too many", "Çok fazla deneme yapıldı, biraz sonra tekrar deneyin.")]
    [InlineData("USER_DISABLED", "Bu hesap devre dışı bırakılmış.")]
    [InlineData("TUHAF_KOD", "Beklenmeyen bir hata oluştu (TUHAF_KOD).")]
    public void Kodlar_Turkce_mesaja_cevrilir(string kod, string beklenen) =>
        Assert.Equal(beklenen, FirebaseHataCevirici.Cevir(kod));
}
