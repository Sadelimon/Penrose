using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Penrose.Core.Models;
using Penrose.Core.Oneriler;
using Penrose.Core.Servisler;
using Penrose.Data.Oneriler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Kişisel öneriler: puanlar, favoriler ve izlenenlerden; her kartın altında gerekçe.</summary>
public sealed partial class SeninIcinSayfasi : SayfaTemeli
{
    private readonly OneriServisi _oneriler;
    private readonly UygulamaDurumu _durum;
    private IReadOnlyList<Oneri> _sonuc = [];

    public SeninIcinSayfasi(OneriServisi oneriler, ITmdbService tmdb, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _oneriler = oneriler;
        _durum = durum;
        InitializeComponent();
        _bos.Gizle();
        _tip.SelectedIndex = 0;
        _izgara.Bagla(tmdb, gorseller);
        _tip.SelectedIndexChanged += (_, _) => Goster();
        _yenile.Click += async (_, _) => await GetirAsync(yenile: true);
        _izgara.Secildi += y => _ = nav.DetayaGitAsync(y);
    }

    public override string Baslik => "Senin İçin";

    public override Task YukleAsync(object? parametre) => GetirAsync(yenile: false);

    private async Task GetirAsync(bool yenile)
    {
        Yukleniyor(true);
        try
        {
            _sonuc = await _oneriler.GetirAsync(_durum.Kutuphane, yenile);
            Goster();
        }
        catch (PenroseException ex)
        {
            _bos.Goster(ex.Message, "Tekrar dene", () => _ = GetirAsync(true));
        }
        finally { Yukleniyor(false); }
    }

    private void Goster()
    {
        var tip = _tip.EditValue as MedyaTipi?;
        var liste = _sonuc.Where(o => tip is null || o.Yapim.Tip == tip).ToList();
        _izgara.Doldur(liste.Select(o => (o.Yapim, (string?)null, (string?)o.Gerekce)));
        if (liste.Count > 0) _bos.Gizle();
        else _bos.Goster("Henüz öneri yok. Birkaç yapımı puanla ya da favorine ekle.");
    }
}
