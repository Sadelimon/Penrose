using DevExpress.XtraBars.Alerter;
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
public sealed partial class AnaForm : PenroseFluentForm
{
    private readonly Navigasyon _nav;
    private readonly UygulamaDurumu _durum;
    private readonly IAuthService _auth;
    private readonly YeniBolumServisi _yeniBolumler;
    private readonly Dictionary<string, AccordionControlElement> _ogeler;

    public bool CikisYapildi { get; private set; }

    public AnaForm(Navigasyon nav, UygulamaDurumu durum, IAuthService auth, YeniBolumServisi yeniBolumler)
    {
        _nav = nav;
        _durum = durum;
        _auth = auth;
        _yeniBolumler = yeniBolumler;
        InitializeComponent();
        // Menü öğesinin Tag'i sayfa adıdır (tasarımcıda ayarlı).
        _ogeler = _menu.Elements.Where(o => o != _ogeLogo && o.Tag is string).ToDictionary(o => (string)o.Tag);
        _uyari.AlertClick += async (_, e) => { if (e.Info.Tag is Yapim y) { Activate(); await _nav.DetayaGitAsync(y); } };

        _geri.Click += async (_, _) => await _nav.GeriAsync();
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
        _ogeCikis.Click += (_, _) => CikisYap();
        _menu.ElementClick += async (_, e) =>
        {
            if (e.Element.Tag is string ad) await _nav.GitAsync(ad);
        };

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

        KeyDown += async (_, e) => { if (e.Alt && e.KeyCode == Keys.Left) await _nav.GeriAsync(); };
        Shown += async (_, _) => await AcilisAsync();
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
        var n = _durum.YeniBolumler.Select(y => y.Dizi.TmdbId).Distinct().Count();
        _ogeTakip.Text = n > 0 ? $"Takip Ettiklerim ({n})" : "Takip Ettiklerim";
    }

    private void CikisYap()
    {
        if (XtraMessageBox.Show(this, "Oturumu kapatmak istiyor musun?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        CikisYapildi = true;
        Close();
    }
}
