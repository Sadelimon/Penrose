using System.ComponentModel;
using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Başlıklı, yatay kaydırılan poster sırası.</summary>
public sealed class PosterSirasi : XtraUserControl
{
    private ITmdbService _tmdb = null!;
    private GorselYukleyici _gorseller = null!;
    private readonly LabelControl _baslik, _alt;
    private readonly XtraScrollableControl _kaydirma = new() { Dock = DockStyle.Fill };
    private readonly FlowLayoutPanel _akis = new() { WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.Transparent };

    public event Action<Yapim>? Secildi;

    /// <summary>Servisleri bağlar. Yapıcı parametresizdir; tasarımcı kontrolü böyle oluşturabilir.</summary>
    public void Bagla(ITmdbService tmdb, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _gorseller = gorseller;
    }

    public PosterSirasi()
    {
        Height = PosterKart.Yukseklik + 70;
        _baslik = PenroseTheme.Etiket("", PenroseTheme.Kalin(14f), PenroseTheme.Metin);
        _alt = PenroseTheme.Etiket("", PenroseTheme.Govde(10f), PenroseTheme.Ikincil);
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 40, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        _baslik.Location = new Point(0, 6);
        ust.Controls.Add(_baslik);
        ust.Controls.Add(_alt);
        ust.Resize += (_, _) => _alt.Location = new Point(_baslik.Right + 12, 12);
        _baslik.SizeChanged += (_, _) => _alt.Location = new Point(_baslik.Right + 12, 12);
        _kaydirma.Controls.Add(_akis);
        _kaydirma.AlwaysScrollActiveControlIntoView = false;
        Controls.Add(_kaydirma);
        Controls.Add(ust);
    }

    [Category("Penrose"), DefaultValue(""), Description("Sıranın başlığı.")]
    public string BaslikMetni { get => _baslik.Text; set => _baslik.Text = value; }

    [Category("Penrose"), DefaultValue(""), Description("Başlığın yanındaki açıklama.")]
    public string AltBaslik { get => _alt.Text; set => _alt.Text = value; }

    public void Doldur(IEnumerable<(Yapim Yapim, string? Rozet, string? Alt)> ogeler)
    {
        _akis.SuspendLayout();
        _akis.Controls.TemizleVeAt();
        foreach (var (y, rozet, alt) in ogeler)
        {
            var kart = new PosterKart(y, _tmdb, _gorseller, rozet, alt);
            kart.Tiklandi += s => Secildi?.Invoke(s);
            _akis.Controls.Add(kart);
        }
        _akis.ResumeLayout();
        Visible = _akis.Controls.Count > 0;
    }

    public void Doldur(IEnumerable<Yapim> ogeler) => Doldur(ogeler.Select(y => (y, (string?)null, (string?)null)));
}
