using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Kontroller;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Arama ve filtreli keşif: metin, tip, tür, yıl; 400 ms gecikmeli arama, sayfalama.</summary>
public sealed class KesfetSayfasi : SayfaTemeli
{
    private readonly ITmdbService _tmdb;
    private readonly UygulamaDurumu _durum;
    private readonly TextEdit _sorgu = new() { Width = 300 };
    private readonly RadioGroup _tip = new() { Width = 250, Height = 38 };
    private readonly CheckedComboBoxEdit _turler = new() { Width = 230 };
    private readonly SpinEdit _yil = new() { Width = 110 };
    private readonly SimpleButton _temizle = new() { Text = "Temizle", Width = 90, Height = 38 };
    private readonly LabelControl _ozet;
    private readonly PosterIzgarasi _izgara;
    private readonly BosDurum _bos = new() { Dock = DockStyle.Top };
    private readonly System.Windows.Forms.Timer _gecikme = new() { Interval = 400 };
    private int _sayfa = 1;
    private int _istekNo;

    public KesfetSayfasi(ITmdbService tmdb, UygulamaDurumu durum, Navigasyon nav, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _durum = durum;

        PenroseTheme.Kutu(_sorgu, "Başlık ara…");
        _tip.Properties.Items.AddRange([new RadioGroupItem(null, "Hepsi"), new RadioGroupItem(MedyaTipi.Film, "Film"), new RadioGroupItem(MedyaTipi.Dizi, "Dizi")]);
        _tip.Properties.Columns = 3;
        _tip.Properties.Appearance.Font = PenroseTheme.Govde(10.5f);
        _tip.Properties.Appearance.Options.UseFont = true;
        _tip.SelectedIndex = 0;
        _tip.BorderStyle = BorderStyles.NoBorder;
        _turler.Properties.NullText = "Tüm türler";
        _turler.Properties.NullValuePrompt = "Tüm türler";
        _turler.Properties.NullValuePromptShowForEmptyValue = true;
        _turler.Properties.SeparatorChar = ',';
        _turler.Properties.AutoHeight = false;
        _turler.Height = 38;
        _turler.Properties.Appearance.Font = PenroseTheme.Govde(10.5f);
        _turler.Properties.Appearance.Options.UseFont = true;
        _yil.Properties.IsFloatValue = false;
        _yil.Properties.MinValue = 1900;
        _yil.Properties.MaxValue = DateTime.Now.Year + 2;
        _yil.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        _yil.Properties.NullValuePrompt = "Yıl";
        _yil.Properties.AutoHeight = false;
        _yil.Height = 38;
        _yil.EditValue = null;
        _yil.Properties.Appearance.Font = PenroseTheme.Govde(10.5f);
        _yil.Properties.Appearance.Options.UseFont = true;
        PenroseTheme.Dugme(_temizle, birincil: false);

        var cubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, WrapContents = false, BackColor = Color.Transparent };
        foreach (Control c in new Control[] { _sorgu, _tip, _turler, _yil, _temizle }) c.Margin = new Padding(0, 0, 12, 0);
        cubuk.Controls.AddRange([_sorgu, _tip, _turler, _yil, _temizle]);

        _ozet = PenroseTheme.Etiket("", PenroseTheme.Kalin(13f), PenroseTheme.Metin);
        _ozet.AutoSizeMode = LabelAutoSizeMode.None;
        _ozet.Dock = DockStyle.Top;
        _ozet.Height = 40;

        _izgara = new PosterIzgarasi(tmdb, gorseller) { Dock = DockStyle.Fill };
        _izgara.Secildi += y => _ = nav.DetayaGitAsync(y);
        _izgara.DahaFazla += () => _ = AraAsync(ekle: true);

        Controls.Add(_izgara);
        Controls.Add(_bos);
        Controls.Add(_ozet);
        Controls.Add(cubuk);

        _gecikme.Tick += (_, _) => { _gecikme.Stop(); _ = AraAsync(ekle: false); };
        void Degisti(object? s, EventArgs e) { _gecikme.Stop(); _gecikme.Start(); }
        _sorgu.EditValueChanged += Degisti;
        _tip.SelectedIndexChanged += Degisti;
        _turler.EditValueChanged += Degisti;
        _yil.EditValueChanged += Degisti;
        _temizle.Click += (_, _) =>
        {
            _sorgu.Text = "";
            _tip.SelectedIndex = 0;
            _turler.SetEditValue(null);
            _yil.EditValue = null;
        };
    }

    public override string Baslik => "Keşfet";

    public override async Task YukleAsync(object? parametre)
    {
        if (_turler.Properties.Items.Count == 0)
            foreach (var (id, ad) in _durum.TurAdlari.OrderBy(t => t.Value))
                _turler.Properties.Items.Add(id, ad);

        if (parametre is string sorgu)
        {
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
        var no = ++_istekNo;
        _sayfa = ekle ? _sayfa + 1 : 1;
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
                var ham = await _tmdb.AraAsync(sorgu, _sayfa);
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
                var parcalar = await Task.WhenAll(tipler.Select(t => _tmdb.KesfetAsync(t, turler, yil, _sayfa)));
                sonuc = parcalar.SelectMany(p => p).OrderByDescending(y => y.Populerlik).ToList();
                dahaFazla = parcalar.Any(p => p.Count >= 20);
                baslik = "Filtreye uyan yapımlar";
            }

            if (no != _istekNo) return;   // daha yeni bir arama başladı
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
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _gecikme.Dispose();
        base.Dispose(disposing);
    }
}
