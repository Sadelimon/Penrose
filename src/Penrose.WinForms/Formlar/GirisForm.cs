using Penrose.Core.Servisler;

namespace Penrose.WinForms.Formlar;

/// <summary>E-posta/şifre ile giriş. Başarılıysa DialogResult.OK ile kapanır.</summary>
public sealed partial class GirisForm : PenroseForm
{
    private readonly IAuthService _auth;

    public GirisForm(IAuthService auth)
    {
        _auth = auth;
        InitializeComponent();
        _kayit.HyperlinkClick += (_, _) => KayitAc();
        _giris.Click += async (_, _) => await GirisAsync();
        _sifre.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await GirisAsync(); } };
    }

    private async Task GirisAsync()
    {
        if (string.IsNullOrWhiteSpace(_eposta.Text) || string.IsNullOrEmpty(_sifre.Text))
        {
            _hata.Text = "E-posta ve şifreyi girin.";
            return;
        }

        Mesgul(true);
        try
        {
            await _auth.GirisAsync(_eposta.Text.Trim(), _sifre.Text, _hatirla.Checked);
            DialogResult = DialogResult.OK;
        }
        catch (PenroseException ex)
        {
            _hata.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed) Mesgul(false);
        }
    }

    private void KayitAc()
    {
        using var f = new KayitForm(_auth);
        if (f.ShowDialog(this) == DialogResult.OK) DialogResult = DialogResult.OK;
    }

    private void Mesgul(bool mesgul)
    {
        _giris.Enabled = _eposta.Enabled = _sifre.Enabled = !mesgul;
        _giris.Text = mesgul ? "Giriş yapılıyor…" : "Giriş Yap";
        if (mesgul) _hata.Text = "";
    }
}
