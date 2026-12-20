using Penrose.Core.Servisler;

namespace Penrose.WinForms.Formlar;

/// <summary>Yeni hesap oluşturma penceresi.</summary>
public sealed partial class KayitForm : PenroseForm
{
    private readonly IAuthService _auth;

    public KayitForm(IAuthService auth)
    {
        _auth = auth;
        InitializeComponent();
        _kayit.Click += async (_, _) => await KayitAsync();
    }

    /// <summary>İstemci tarafı doğrulama; hata yoksa null.</summary>
    public static string? Dogrula(string ad, string eposta, string sifre, string tekrar)
    {
        if (string.IsNullOrWhiteSpace(ad)) return "Görünen adını gir.";
        if (string.IsNullOrWhiteSpace(eposta) || !eposta.Contains('@')) return "Geçerli bir e-posta adresi girin.";
        if (sifre.Length < 6) return "Şifre en az 6 karakter olmalı.";
        if (sifre != tekrar) return "Şifreler eşleşmiyor.";
        return null;
    }

    private async Task KayitAsync()
    {
        if (Dogrula(_ad.Text, _eposta.Text, _sifre.Text, _tekrar.Text) is { } hata)
        {
            _hata.Text = hata;
            return;
        }

        _kayit.Enabled = false;
        _kayit.Text = "Hesap oluşturuluyor…";
        _hata.Text = "";
        try
        {
            await _auth.KayitAsync(_eposta.Text.Trim(), _sifre.Text, _ad.Text.Trim());
            DialogResult = DialogResult.OK;
        }
        catch (PenroseException ex)
        {
            _hata.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed) { _kayit.Enabled = true; _kayit.Text = "Hesap Oluştur"; }
        }
    }
}
