using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Arama ve filtreli keşif: metin, tip, tür, yıl; 400 ms gecikmeli arama, sayfalama.</summary>
public sealed partial class KesfetSayfasi : SayfaTemeli
{
    private readonly ITmdbService _tmdb;
    private readonly UygulamaDurumu _durum;
    private int _sayfa = 1;
    private int _istekNo;
    private bool _ekleniyor;

    public KesfetSayfasi(ITmdbService tmdb, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _durum = durum;

        InitializeComponent();
        _bos.Gizle();
        _tip.SelectedIndex = 0;
        _cubuk.Resize += (_, _) => CubuguSigdir();
        _yil.Properties.MaxValue = DateTime.Now.Year + 2;
        _izgara.Bagla(tmdb, gorseller);
        _izgara.Secildi += y => _ = nav.DetayaGitAsync(y);
        _izgara.DahaFazla += () => _ = AraAsync(ekle: true);

        _gecikme.Tick += (_, _) => { _gecikme.Stop(); _ = AraAsync(ekle: false); };
        void Degisti(object? s, EventArgs e) { _gecikme.Stop(); _gecikme.Start(); }
        _sorgu.EditValueChanged += Degisti;
        _tip.SelectedIndexChanged += Degisti;
        _turler.EditValueChanged += Degisti;
        _yil.EditValueChanged += Degisti;
        _temizle.Click += (_, _) =>
        {
            _sorgu.Text = "";
            SuzgecleriTemizle();
        };
    }

    /// <summary>Dar pencerede "Yıl" ve "Temizle" dışarıda kalmasın: arama ve tür kutuları daralır.</summary>
    private void CubuguSigdir()
    {
        var sabit = _cubuk.Controls.Cast<Control>().Sum(c => c.Margin.Horizontal) + _tip.Width + _yil.Width + _temizle.Width;
        var kalan = _cubuk.ClientSize.Width - sabit;
        _turler.Width = Math.Clamp(kalan * 43 / 100, 120, 230);
        _sorgu.Width = Math.Clamp(kalan - _turler.Width, 120, 300);
    }

    private void SuzgecleriTemizle()
    {
        _tip.SelectedIndex = 0;
        _turler.SetEditValue(null);
        _yil.EditValue = null;
    }

    public override string Baslik => "Keşfet";

    public override async Task YukleAsync(object? parametre)
    {
        if (_turler.Properties.Items.Count == 0)
            foreach (var (id, ad) in _durum.TurAdlari.OrderBy(t => t.Value))
                _turler.Properties.Items.Add(id, ad);

        if (parametre is string sorgu)
        {
            // Üst aramadan gelindi: önceki süzgeçler sonucu gizlemesin.
            SuzgecleriTemizle();
            _sorgu.Text = sorgu;
            _gecikme.Stop();
            await AraAsync(ekle: false);
        }
        else if (_izgara.Adet == 0)
        {
            await AraAsync(ekle: false);
        }
    }

    private MedyaTipi? SeciliTip => _tip.EditValue as MedyaTipi?;

    private IReadOnlyList<int> SeciliTurler =>
        _turler.Properties.Items.GetCheckedValues().OfType<int>().ToList();

    private int? SeciliYil => _yil.EditValue is null || _yil.EditValue is DBNull ? null : Convert.ToInt32(_yil.EditValue);

    private async Task AraAsync(bool ekle)
    {
        if (ekle && _ekleniyor) return;   // düğmeye art arda basılınca sayfa atlanmasın
        _ekleniyor = ekle;
        var no = ++_istekNo;
        var sayfa = ekle ? _sayfa + 1 : 1;
        var sorgu = _sorgu.Text.Trim();
        var tip = SeciliTip;
        var turler = SeciliTurler;
        var yil = SeciliYil;

        if (!ekle) Yukleniyor(true);
        try
        {
            IReadOnlyList<Yapim> sonuc;
            bool dahaFazla;
            string baslik;
            if (sorgu.Length > 0)
            {
                var ham = await _tmdb.AraAsync(sorgu, sayfa);
                dahaFazla = ham.Count >= 18;
                sonuc = ham.Where(y => (tip is null || y.Tip == tip)
                                       && (turler.Count == 0 || turler.All(t => y.TurIdleri.Contains(t)))
                                       && (yil is null || y.Tarih?.Year == yil)).ToList();
                baslik = $"“{sorgu}” için sonuçlar";
            }
            else if (tip is null && turler.Count == 0 && yil is null)
            {
                sonuc = await _tmdb.TrendlerAsync(null);
                dahaFazla = false;
                baslik = "Bu hafta trend olanlar";
            }
            else
            {
                var tipler = tip is { } t ? [t] : new[] { MedyaTipi.Film, MedyaTipi.Dizi };
                var parcalar = await Task.WhenAll(tipler.Select(t => _tmdb.KesfetAsync(t, turler, yil, sayfa)));
                sonuc = parcalar.SelectMany(p => p).OrderByDescending(y => y.Populerlik).ToList();
                dahaFazla = parcalar.Any(p => p.Count >= 20);
                baslik = "Filtreye uyan yapımlar";
            }

            if (no != _istekNo) return;   // daha yeni bir arama başladı
            _sayfa = sayfa;
            _izgara.Doldur(sonuc, ekle);
            _izgara.DahaFazlaVar = dahaFazla;
            _ozet.Text = baslik;
            if (_izgara.Adet == 0) _bos.Goster("Sonuç bulunamadı. Filtreleri gevşetmeyi dene.");
            else _bos.Gizle();
        }
        catch (PenroseException ex)
        {
            if (no != _istekNo) return;
            _bos.Goster(ex.Message, "Tekrar dene", () => _ = AraAsync(ekle: false));
        }
        finally
        {
            if (!ekle) Yukleniyor(false);
            if (no == _istekNo) _ekleniyor = false;
        }
    }
}
