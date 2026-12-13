using DevExpress.XtraBars.Navigation;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>İzlenecekler, Favoriler ve İzlenenler poster ızgaraları.</summary>
public sealed class ListelerSayfasi : SayfaTemeli
{
    private readonly UygulamaDurumu _durum;
    private readonly TabPane _sekmeler = new() { Dock = DockStyle.Fill };
    private readonly List<(TabNavigationPage Sayfa, string Ad, Func<KutuphaneKaydi, bool> Filtre, PosterIzgarasi Izgara, BosDurum Bos, string BosMesaj)> _listeler = [];

    public ListelerSayfasi(ITmdbService tmdb, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _durum = durum;
        _sekmeler.AppearanceButton.Normal.Font = PenroseTheme.Kalin(11f);
        _sekmeler.AppearanceButton.Normal.Options.UseFont = true;
        _sekmeler.AppearanceButton.Pressed.Font = PenroseTheme.Kalin(11f);
        _sekmeler.AppearanceButton.Pressed.ForeColor = PenroseTheme.Altin;
        _sekmeler.AppearanceButton.Pressed.Options.UseFont = _sekmeler.AppearanceButton.Pressed.Options.UseForeColor = true;

        void Ekle(string ad, Func<KutuphaneKaydi, bool> filtre, string bosMesaj)
        {
            var sayfa = new TabNavigationPage { Caption = ad, Padding = new Padding(0, 16, 0, 0) };
            var izgara = new PosterIzgarasi(tmdb, gorseller) { Dock = DockStyle.Fill };
            izgara.Secildi += y => _ = nav.DetayaGitAsync(y);
            var bos = new BosDurum { Dock = DockStyle.Top };
            sayfa.Controls.Add(izgara);
            sayfa.Controls.Add(bos);
            _sekmeler.Pages.Add(sayfa);
            _listeler.Add((sayfa, ad, filtre, izgara, bos, bosMesaj));
        }

        Ekle("İzlenecekler", k => k.Durum == IzlemeDurumu.Izlenecek, "İzleme listen boş. Beğendiğin bir yapımda \"+ Listeye ekle\"yi kullan.");
        Ekle("Favoriler", k => k.Favori, "Henüz favorin yok. Detay sayfasındaki kalp düğmesiyle ekleyebilirsin.");
        Ekle("İzlenenler", k => k.Durum is IzlemeDurumu.Izlendi or IzlemeDurumu.Bitti, "İzlediğin film ya da bitirdiğin dizi yok.");
        Controls.Add(_sekmeler);
    }

    public override string Baslik => "Listelerim";

    public override Task YukleAsync(object? parametre)
    {
        foreach (var (sayfa, ad, filtre, izgara, bos, bosMesaj) in _listeler)
        {
            var kayitlar = _durum.Kutuphane.Where(filtre).OrderByDescending(k => k.Guncellenme).ToList();
            izgara.Doldur(kayitlar.Select(k => (k.YapimOlustur(),
                k.Puan is { } p ? $"Puanın {p}" : null,
                (string?)$"{k.Tip.Turkce()} · {k.Durum?.Turkce() ?? "Listede"}")));
            sayfa.Caption = $"{ad} ({kayitlar.Count})";
            if (kayitlar.Count > 0) bos.Gizle();
            else bos.Goster(_durum.VeriHatasi ?? bosMesaj);
        }
        return Task.CompletedTask;
    }
}
