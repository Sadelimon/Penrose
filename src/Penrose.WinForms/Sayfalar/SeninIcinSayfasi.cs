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
public sealed class SeninIcinSayfasi : SayfaTemeli
{
    private readonly OneriServisi _oneriler;
    private readonly UygulamaDurumu _durum;
    private readonly RadioGroup _tip = new() { Width = 250, Height = 36 };
    private readonly SimpleButton _yenile = new() { Text = "Yenile", Size = new Size(110, 36) };
    private readonly PosterIzgarasi _izgara;
    private readonly BosDurum _bos = new() { Dock = DockStyle.Top };
    private IReadOnlyList<Oneri> _sonuc = [];

    public SeninIcinSayfasi(OneriServisi oneriler, ITmdbService tmdb, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _oneriler = oneriler;
        _durum = durum;
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 58, BorderStyle = BorderStyles.NoBorder };
        var aciklama = PenroseTheme.Etiket("Puanların, favorilerin ve izlediklerine göre seçildi.", PenroseTheme.Govde(11f), PenroseTheme.Ikincil);
        aciklama.Location = new Point(2, 12);
        _tip.Properties.Items.AddRange([new RadioGroupItem(null, "Hepsi"), new RadioGroupItem(MedyaTipi.Film, "Film"), new RadioGroupItem(MedyaTipi.Dizi, "Dizi")]);
        _tip.Properties.Columns = 3;
        _tip.BorderStyle = BorderStyles.NoBorder;
        _tip.Properties.Appearance.Font = PenroseTheme.Govde(10.5f);
        _tip.Properties.Appearance.Options.UseFont = true;
        _tip.SelectedIndex = 0;
        _tip.SelectedIndexChanged += (_, _) => Goster();
        _yenile.ImageOptions.Image = Cizim.SvgResim(Ikonlar.Yenile, 16);
        PenroseTheme.Dugme(_yenile, birincil: false);
        _yenile.Click += async (_, _) => await GetirAsync(yenile: true);
        ust.Controls.AddRange([aciklama, _tip, _yenile]);
        ust.Resize += (_, _) =>
        {
            _yenile.Location = new Point(ust.Width - _yenile.Width - 4, 6);
            _tip.Location = new Point(_yenile.Left - _tip.Width - 16, 6);
        };

        _izgara = new PosterIzgarasi(tmdb, gorseller) { Dock = DockStyle.Fill };
        _izgara.Secildi += y => _ = nav.DetayaGitAsync(y);
        Controls.Add(_izgara);
        Controls.Add(_bos);
        Controls.Add(ust);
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
