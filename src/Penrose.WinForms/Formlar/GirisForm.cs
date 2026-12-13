using DevExpress.XtraEditors;
using Penrose.Core.Servisler;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>E-posta/şifre ile giriş. Başarılıysa DialogResult.OK ile kapanır.</summary>
public sealed class GirisForm : XtraForm
{
    private readonly IAuthService _auth;
    private readonly TextEdit _eposta = new();
    private readonly TextEdit _sifre = new();
    private readonly CheckEdit _hatirla = new() { Text = "Beni hatırla", Checked = true, Width = 200 };
    private readonly SimpleButton _giris = new() { Text = "Giriş Yap" };
    private readonly LabelControl _hata;

    public GirisForm(IAuthService auth)
    {
        _auth = auth;
        Text = "Penrose — Giriş";
        IconOptions.SvgImage = Ikonlar.Logo;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 600);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var marka = new MarkaPaneli { Dock = DockStyle.Left, Width = 460 };

        var sag = new PanelControl { Dock = DockStyle.Fill, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        sag.Appearance.BackColor = PenroseTheme.Zemin;
        sag.Appearance.Options.UseBackColor = true;

        var baslik = PenroseTheme.Etiket("Tekrar hoş geldin", PenroseTheme.Baslik(22f), PenroseTheme.Metin);
        var alt = PenroseTheme.Etiket("Takip listen seni bekliyor.", PenroseTheme.Govde(11f), PenroseTheme.Ikincil);
        _hata = PenroseTheme.Etiket("", PenroseTheme.Kalin(10f), PenroseTheme.Altin);
        _hata.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _hata.Width = 380;

        PenroseTheme.Kutu(_eposta, "E-posta");
        PenroseTheme.Kutu(_sifre, "Şifre");
        _sifre.Properties.UseSystemPasswordChar = true;
        PenroseTheme.Dugme(_giris, birincil: true);
        _giris.Height = 42;

        var kayit = new HyperlinkLabelControl { Text = "Hesabın yok mu? <href>Kayıt ol</href>", Cursor = Cursors.Hand };
        kayit.HyperlinkClick += (_, _) => KayitAc();

        var x = 60; var w = 380; var y = 110;
        foreach (var (c, h) in new (Control, int)[] { (baslik, 44), (alt, 46), (_eposta, 52), (_sifre, 50), (_hatirla, 40), (_giris, 56), (_hata, 50), (kayit, 30) })
        {
            c.Location = new Point(x, y);
            if (c is not LabelControl and not CheckEdit and not HyperlinkLabelControl) c.Width = w;
            sag.Controls.Add(c);
            y += h;
        }

        Controls.Add(sag);
        Controls.Add(marka);
        AcceptButton = null;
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
