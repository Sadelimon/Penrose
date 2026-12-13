using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Data.Takip;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Sayfalar;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Formlar;

/// <summary>Ana pencere: Fluent tasarım formu, solda Accordion menü, üstte arama, içerikte NavigationFrame.</summary>
public sealed class AnaForm : FluentDesignForm
{
    private readonly Navigasyon _nav;
    private readonly UygulamaDurumu _durum;
    private readonly IAuthService _auth;
    private readonly YeniBolumServisi _yeniBolumler;
    private readonly AlertControl _uyari = new() { AutoFormDelay = 8000, FormShowingEffect = AlertFormShowingEffect.SlideHorizontal, FormMaxCount = 6 };
    private readonly AccordionControl _menu = new();
    private readonly NavigationFrame _cerceve = new() { Dock = DockStyle.Fill };
    private readonly Dictionary<string, AccordionControlElement> _ogeler = [];
    private readonly LabelControl _baslik;
    private readonly SimpleButton _geri = new() { Width = 36, Height = 36 };
    private readonly ButtonEdit _arama = new() { Width = 340 };
    private AccordionControlElement? _takipOgesi;

    public bool CikisYapildi { get; private set; }

    public AnaForm(Navigasyon nav, UygulamaDurumu durum, IAuthService auth, YeniBolumServisi yeniBolumler)
    {
        _nav = nav;
        _durum = durum;
        _auth = auth;
        _yeniBolumler = yeniBolumler;
        _uyari.AppearanceCaption.Font = PenroseTheme.Kalin(10.5f);
        _uyari.AppearanceCaption.Options.UseFont = true;
        _uyari.AppearanceText.Font = PenroseTheme.Govde(9.5f);
        _uyari.AppearanceText.Options.UseFont = true;
        _uyari.AlertClick += async (_, e) => { if (e.Info.Tag is Yapim y) { Activate(); await _nav.DetayaGitAsync(y); } };
        Text = "Penrose";
        IconOptions.SvgImage = Ikonlar.Logo;
        ClientSize = new Size(1400, 880);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;

        var kap = new FluentDesignFormContainer { Dock = DockStyle.Fill };
        var ust = UstCubuk();
        kap.Controls.Add(_cerceve);
        kap.Controls.Add(ust);
        MenuKur();

        var cubuk = new FluentDesignFormControl { FluentDesignForm = this };
        ControlContainer = kap;
        NavigationControl = _menu;
        FluentDesignFormControl = cubuk;
        Controls.Add(kap);
        Controls.Add(_menu);
        Controls.Add(cubuk);

        _baslik = (LabelControl)ust.Controls["baslik"]!;
        _nav.Baglan(_cerceve);
        _nav.Kaydet<AnaSayfa>(SayfaAdlari.AnaSayfa);
        _nav.Kaydet<TakipSayfasi>(SayfaAdlari.Takip);
        _nav.Kaydet<SeninIcinSayfasi>(SayfaAdlari.SeninIcin);
        _nav.Kaydet<KesfetSayfasi>(SayfaAdlari.Kesfet);
        _nav.Kaydet<ListelerSayfasi>(SayfaAdlari.Listeler);
        _nav.Kaydet<TakvimSayfasi>(SayfaAdlari.Takvim);
        _nav.Kaydet<ProfilSayfasi>(SayfaAdlari.Profil);
        _nav.Kaydet<DetaySayfasi>(SayfaAdlari.Detay);
        _nav.SayfaDegisti += SayfaDegisti;
        _durum.Degisti += RozetiGuncelle;

        KeyPreview = true;
        KeyDown += async (_, e) => { if (e.Alt && e.KeyCode == Keys.Left) await _nav.GeriAsync(); };
        Shown += async (_, _) => await AcilisAsync();
    }

    private PanelControl UstCubuk()
    {
        var p = new PanelControl { Dock = DockStyle.Top, Height = 64, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        p.Appearance.BackColor = PenroseTheme.Zemin;
        p.Appearance.Options.UseBackColor = true;

        _geri.ImageOptions.Image = Cizim.SvgResim(Ikonlar.Geri, 20);
        _geri.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
        _geri.Location = new Point(18, 14);
        _geri.ToolTip = "Geri (Alt+←)";
        _geri.Click += async (_, _) => await _nav.GeriAsync();

        var baslik = PenroseTheme.Etiket("", PenroseTheme.Baslik(16f), PenroseTheme.Metin);
        baslik.Name = "baslik";
        baslik.Location = new Point(64, 18);

        PenroseTheme.Kutu(_arama, "Film ya da dizi ara…");
        _arama.Properties.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Search;
        _arama.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(_arama.Text)) return;
            e.SuppressKeyPress = true;
            await _nav.GitAsync(SayfaAdlari.Kesfet, _arama.Text.Trim());
        };
        _arama.ButtonClick += async (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_arama.Text)) await _nav.GitAsync(SayfaAdlari.Kesfet, _arama.Text.Trim());
        };
        p.Resize += (_, _) => _arama.Location = new Point(p.Width - _arama.Width - 28, 13);

        p.Controls.AddRange([_geri, baslik, _arama]);
        return p;
    }

    private void MenuKur()
    {
        _menu.Dock = DockStyle.Left;
        _menu.ViewType = AccordionControlViewType.HamburgerMenu;
        _menu.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.True;
        _menu.OptionsHamburgerMenu.DisplayMode = AccordionControlDisplayMode.Inline;
        _menu.Width = 240;
        _menu.Appearance.AccordionControl.BackColor = PenroseTheme.Phthalo;
        _menu.Appearance.AccordionControl.Options.UseBackColor = true;
        _menu.Appearance.Item.Normal.Font = PenroseTheme.Govde(11f);
        _menu.Appearance.Item.Normal.ForeColor = PenroseTheme.Ikincil;
        _menu.Appearance.Item.Hovered.ForeColor = PenroseTheme.Metin;
        _menu.Appearance.Item.Pressed.ForeColor = PenroseTheme.Altin;
        _menu.Appearance.Item.Normal.Options.UseFont = _menu.Appearance.Item.Normal.Options.UseForeColor = true;
        _menu.Appearance.Item.Hovered.Options.UseForeColor = _menu.Appearance.Item.Pressed.Options.UseForeColor = true;

        AccordionControlElement Oge(string ad, string metin, DevExpress.Utils.Svg.SvgImage ikon)
        {
            var o = new AccordionControlElement(ElementStyle.Item) { Text = metin, Tag = ad, Height = 46 };
            o.ImageOptions.Image = Cizim.SvgResim(ikon, 22);
            _ogeler[ad] = o;
            return o;
        }

        var logo = new AccordionControlElement(ElementStyle.Item) { Text = "Penrose", Height = 64 };
        logo.ImageOptions.Image = Cizim.SvgResim(Ikonlar.Logo, 30);
        logo.Appearance.Normal.Font = logo.Appearance.Hovered.Font = logo.Appearance.Pressed.Font = PenroseTheme.Baslik(15f);
        logo.Appearance.Normal.ForeColor = logo.Appearance.Hovered.ForeColor = logo.Appearance.Pressed.ForeColor = PenroseTheme.Metin;
        logo.Appearance.Normal.Options.UseFont = logo.Appearance.Normal.Options.UseForeColor = true;
        logo.Appearance.Hovered.Options.UseFont = logo.Appearance.Hovered.Options.UseForeColor = true;
        logo.Appearance.Pressed.Options.UseFont = logo.Appearance.Pressed.Options.UseForeColor = true;
        logo.Click += async (_, _) => await _nav.GitAsync(SayfaAdlari.AnaSayfa);

        _takipOgesi = Oge(SayfaAdlari.Takip, "Takip Ettiklerim", Ikonlar.Takip);
        var cikis = new AccordionControlElement(ElementStyle.Item) { Text = "Çıkış Yap", Height = 46 };
        cikis.ImageOptions.Image = Cizim.SvgResim(Ikonlar.Cikis, 22);
        cikis.Click += (_, _) => CikisYap();

        _menu.Elements.AddRange([
            logo,
            Oge(SayfaAdlari.AnaSayfa, "Ana Sayfa", Ikonlar.AnaSayfa),
            _takipOgesi,
            Oge(SayfaAdlari.SeninIcin, "Senin İçin", Ikonlar.SeninIcin),
            Oge(SayfaAdlari.Kesfet, "Keşfet", Ikonlar.Kesfet),
            Oge(SayfaAdlari.Listeler, "Listelerim", Ikonlar.Listeler),
            Oge(SayfaAdlari.Takvim, "Takvim", Ikonlar.Takvim),
            Oge(SayfaAdlari.Profil, "Profil", Ikonlar.Profil),
            new AccordionControlSeparator(),
            cikis,
        ]);
        _menu.ElementClick += async (_, e) =>
        {
            if (e.Element.Tag is string ad) await _nav.GitAsync(ad);
        };
    }

    private async Task AcilisAsync()
    {
        _baslik.Text = $"Merhaba, {_auth.Oturum?.GorunenAd}";
        await _durum.YenileAsync();
        if (_durum.VeriHatasi is { } hata)
            XtraMessageBox.Show(this, $"{hata}\n\nKeşfet ve detay sayfaları çalışır; listelerin kaydedilemez.",
                "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        _ = YeniBolumleriKontrolEtAsync();
        await _nav.GitAsync(SayfaAdlari.AnaSayfa);
        await BaslangicSayfasiAsync();
    }

    /// <summary>"--sayfa=Kesfet" ya da "--detay=tv_70523" ile belirli bir sayfada açılır (sunum/ekran görüntüsü için).</summary>
    private async Task BaslangicSayfasiAsync()
    {
        foreach (var arg in Environment.GetCommandLineArgs())
        {
            if (arg.StartsWith("--sayfa=") && arg["--sayfa=".Length..].Split(':', 2) is var p)
                await _nav.GitAsync(p[0], p.Length > 1 ? p[1] : null);
            else if (arg.StartsWith("--detay=") && arg["--detay=".Length..].Split('_') is [var tip, var id] && int.TryParse(id, out var no))
                await _nav.DetayaGitAsync(MedyaTipiUzanti.Parse(tip) == MedyaTipi.Dizi
                    ? new Dizi { TmdbId = no, Baslik = "" }
                    : new Film { TmdbId = no, Baslik = "" });
        }
    }

    /// <summary>Arka planda yeni bölüm kontrolü; en çok 5 bildirim, fazlası tek özet bildirimde.</summary>
    private async Task YeniBolumleriKontrolEtAsync()
    {
        if (_durum.VeriHatasi is not null) return;
        IReadOnlyList<Penrose.Core.Takip.YeniBolum> yeni;
        try { yeni = await _yeniBolumler.KontrolEtAsync(_durum.Kutuphane); }
        catch (PenroseException) { return; }   // bildirim gelmezse uygulama yine çalışır
        if (IsDisposed) return;
        _durum.YeniBolumleriAyarla(yeni);
        var ikon = Cizim.SvgResim(Ikonlar.Logo, 32);
        foreach (var y in yeni.Take(5))
            _uyari.Show(this, new AlertInfo(y.Dizi.Baslik, $"{y.Bolum.Kod} · {y.Bolum.Ad} yayınlandı", ikon) { Tag = y.Dizi });
        if (yeni.Count > 5)
            _uyari.Show(this, new AlertInfo("Penrose", $"ve {yeni.Count - 5} bölüm daha yayınlandı — Takip Ettiklerim'e bak.", ikon));
    }

    private void SayfaDegisti(string ad, string baslik)
    {
        _baslik.Text = baslik;
        _geri.Visible = _nav.GeriGidebilir;
        _baslik.Left = _geri.Visible ? 64 : 24;
        if (_ogeler.TryGetValue(ad, out var oge)) _menu.SelectElement(oge);
    }

    private void RozetiGuncelle()
    {
        if (_takipOgesi is null) return;
        var n = _durum.YeniBolumler.Select(y => y.Dizi.TmdbId).Distinct().Count();
        _takipOgesi.Text = n > 0 ? $"Takip Ettiklerim ({n})" : "Takip Ettiklerim";
    }

    private void CikisYap()
    {
        if (XtraMessageBox.Show(this, "Oturumu kapatmak istiyor musun?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        CikisYapildi = true;
        Close();
    }
}
