using DevExpress.XtraEditors;
using Penrose.Core.Servisler;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

public sealed class KayitForm : XtraForm
{
    private readonly IAuthService _auth;
    private readonly TextEdit _ad = new(), _eposta = new(), _sifre = new(), _tekrar = new();
    private readonly SimpleButton _kayit = new() { Text = "Hesap Oluştur" };
    private readonly LabelControl _hata;

    public KayitForm(IAuthService auth)
    {
        _auth = auth;
        Text = "Penrose — Kayıt Ol";
        IconOptions.SvgImage = Ikonlar.Logo;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(500, 560);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        Appearance.BackColor = PenroseTheme.Zemin;
        Appearance.Options.UseBackColor = true;

        var baslik = PenroseTheme.Etiket("Penrose'a katıl", PenroseTheme.Baslik(22f), PenroseTheme.Metin);
        var alt = PenroseTheme.Etiket("Listelerin her bilgisayarda seninle.", PenroseTheme.Govde(11f), PenroseTheme.Ikincil);
        _hata = PenroseTheme.Etiket("", PenroseTheme.Kalin(10f), PenroseTheme.Altin);
        _hata.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _hata.Width = 380;
        PenroseTheme.Kutu(_ad, "Görünen ad");
        PenroseTheme.Kutu(_eposta, "E-posta");
        PenroseTheme.Kutu(_sifre, "Şifre (en az 6 karakter)");
        PenroseTheme.Kutu(_tekrar, "Şifre tekrar");
        _sifre.Properties.UseSystemPasswordChar = _tekrar.Properties.UseSystemPasswordChar = true;
        PenroseTheme.Dugme(_kayit, birincil: true);
        _kayit.Height = 42;

        var y = 40;
        foreach (var (c, h) in new (Control, int)[] { (baslik, 44), (alt, 50), (_ad, 52), (_eposta, 52), (_sifre, 52), (_tekrar, 60), (_kayit, 56), (_hata, 40) })
        {
            c.Location = new Point(60, y);
            if (c is not LabelControl) c.Width = 380;
            Controls.Add(c);
            y += h;
        }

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
