using DevExpress.XtraBars.Navigation;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>İzlenecekler, Favoriler ve İzlenenler poster ızgaraları.</summary>
public sealed partial class ListelerSayfasi : SayfaTemeli
{
    private readonly UygulamaDurumu _durum;
    private readonly List<(TabNavigationPage Sayfa, string Ad, Func<KutuphaneKaydi, bool> Filtre, PosterIzgarasi Izgara, BosDurum Bos, string BosMesaj)> _listeler = [];

    public ListelerSayfasi(ITmdbService tmdb, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _durum = durum;
        InitializeComponent();

        void Ekle(TabNavigationPage sayfa, PosterIzgarasi izgara, BosDurum bos, string ad, Func<KutuphaneKaydi, bool> filtre, string bosMesaj)
        {
            izgara.Bagla(tmdb, gorseller);
            izgara.Secildi += y => _ = nav.DetayaGitAsync(y);
            _listeler.Add((sayfa, ad, filtre, izgara, bos, bosMesaj));
        }

        Ekle(_izleneceklerSayfa, _izleneceklerIzgara, _izleneceklerBos, "İzlenecekler", k => k.Durum == IzlemeDurumu.Izlenecek, "İzleme listen boş. Beğendiğin bir yapımda \"+ Listeye ekle\"yi kullan.");
        Ekle(_favorilerSayfa, _favorilerIzgara, _favorilerBos, "Favoriler", k => k.Favori, "Henüz favorin yok. Detay sayfasındaki kalp düğmesiyle ekleyebilirsin.");
        Ekle(_izlenenlerSayfa, _izlenenlerIzgara, _izlenenlerBos, "İzlenenler", k => k.Durum is IzlemeDurumu.Izlendi or IzlemeDurumu.Bitti, "İzlediğin film ya da bitirdiğin dizi yok.");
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
