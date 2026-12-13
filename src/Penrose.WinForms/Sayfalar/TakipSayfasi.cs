using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Data.Takip;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Takip ettiğin diziler; İzleniyor / İzlenecek / Bitti / Bırakıldı sekmeleri, ilerleme kartları.</summary>
public sealed class TakipSayfasi : SayfaTemeli
{
    private static readonly IzlemeDurumu[] Sekmeler = [IzlemeDurumu.Izleniyor, IzlemeDurumu.Izlenecek, IzlemeDurumu.Bitti, IzlemeDurumu.Birakildi];

    private readonly ITmdbService _tmdb;
    private readonly TakipServisi _takip;
    private readonly TakipIslemleri _islemler;
    private readonly UygulamaDurumu _durum;
    private readonly Navigasyon _nav;
    private readonly GorselYukleyici _gorseller;
    private readonly TabPane _sekmeler = new() { Dock = DockStyle.Fill };
    private readonly Dictionary<IzlemeDurumu, (TabNavigationPage Sayfa, FlowLayoutPanel Akis, BosDurum Bos)> _alanlar = [];
    private Dictionary<int, DiziTakip> _diziler = [];

    public TakipSayfasi(ITmdbService tmdb, TakipServisi takip, TakipIslemleri islemler, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _tmdb = tmdb; _takip = takip; _islemler = islemler; _durum = durum; _nav = nav; _gorseller = gorseller;
        _sekmeler.AppearanceButton.Normal.Font = PenroseTheme.Kalin(11f);
        _sekmeler.AppearanceButton.Normal.Options.UseFont = true;
        _sekmeler.AppearanceButton.Pressed.Font = PenroseTheme.Kalin(11f);
        _sekmeler.AppearanceButton.Pressed.ForeColor = PenroseTheme.Altin;
        _sekmeler.AppearanceButton.Pressed.Options.UseFont = _sekmeler.AppearanceButton.Pressed.Options.UseForeColor = true;
        foreach (var d in Sekmeler)
        {
            var sayfa = new TabNavigationPage { Caption = d.Turkce() };
            var kaydirma = new XtraScrollableControl { Dock = DockStyle.Fill, Padding = new Padding(0, 16, 0, 0) };
            var akis = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.Transparent };
            var bos = new BosDurum { Dock = DockStyle.Top };
            kaydirma.Controls.Add(akis);
            kaydirma.Controls.Add(bos);
            kaydirma.Resize += (_, _) => akis.MaximumSize = new Size(kaydirma.ClientSize.Width - 4, 0);
            sayfa.Controls.Add(kaydirma);
            _sekmeler.Pages.Add(sayfa);
            _alanlar[d] = (sayfa, akis, bos);
        }
        _sekmeler.SelectedPage = _alanlar[IzlemeDurumu.Izleniyor].Sayfa;
        Controls.Add(_sekmeler);
    }

    public override string Baslik => "Takip Ettiklerim";

    public override async Task YukleAsync(object? parametre)
    {
        Yukleniyor(true);
        try
        {
            var diziler = _durum.Kutuphane.Where(k => k.Tip == MedyaTipi.Dizi && k.Durum is not null).ToList();
            _diziler = (await _takip.DizileriGetirAsync(diziler, TakipIslemleri.Bugun)).ToDictionary(d => d.Dizi.TmdbId);
            Doldur();
        }
        finally { Yukleniyor(false); }
    }

    private void Doldur()
    {
        var yeniler = _durum.YeniBolumler.GroupBy(y => y.Dizi.TmdbId).ToDictionary(g => g.Key, g => g.Count());
        foreach (var durum in Sekmeler)
        {
            var (sayfa, akis, bos) = _alanlar[durum];
            akis.SuspendLayout();
            foreach (Control c in akis.Controls) c.Dispose();
            akis.Controls.Clear();
            var liste = _diziler.Values.Where(d => d.Kayit.Durum == durum)
                .OrderByDescending(d => yeniler.ContainsKey(d.Dizi.TmdbId))
                .ThenByDescending(d => d.Kayit.Guncellenme)
                .ToList();
            foreach (var d in liste)
            {
                var kart = new DevamKarti(d.Dizi, d.Ilerleme, _tmdb, _gorseller) { YeniVar = yeniler.ContainsKey(d.Dizi.TmdbId) };
                kart.Tiklandi += dizi => _ = _nav.DetayaGitAsync(dizi);
                kart.Izledim += () => IzledimAsync(kart);
                akis.Controls.Add(kart);
            }
            akis.ResumeLayout();
            var yeniSayisi = liste.Count(d => yeniler.ContainsKey(d.Dizi.TmdbId));
            sayfa.Caption = $"{durum.Turkce()} ({liste.Count})" + (yeniSayisi > 0 ? $" · {yeniSayisi} yeni" : "");
            if (liste.Count > 0) bos.Gizle();
            else if (_durum.VeriHatasi is { } hata) bos.Goster(hata);
            else bos.Goster(BosMesaj(durum), durum == IzlemeDurumu.Izleniyor ? "Keşfet'e git" : null,
                () => _ = _nav.GitAsync(SayfaAdlari.Kesfet));
        }
    }

    private static string BosMesaj(IzlemeDurumu d) => d switch
    {
        IzlemeDurumu.Izleniyor => "Şu an izlediğin bir dizi yok — Keşfet'ten başla.",
        IzlemeDurumu.Izlenecek => "İzleme listen boş. Bir dizinin detayından \"İzlenecek\" seçebilirsin.",
        IzlemeDurumu.Bitti => "Henüz bitirdiğin bir dizi yok.",
        _ => "Bıraktığın dizi yok.",
    };

    private async Task IzledimAsync(DevamKarti kart)
    {
        if (!_diziler.TryGetValue(kart.Dizi.TmdbId, out var d)) return;
        var oncekiDurum = d.Kayit.Durum;
        if (await _islemler.SiradakiniIzleAsync(d, FindForm()) is not { } yeni) return;
        _diziler[d.Dizi.TmdbId] = yeni;
        if (yeni.Kayit.Durum != oncekiDurum) { Doldur(); return; }   // örn. İzlenecek → İzleniyor
        kart.YeniVar = _durum.YeniBolumler.Any(y => y.Dizi.TmdbId == d.Dizi.TmdbId);
        kart.Guncelle(yeni.Ilerleme);
    }
}
