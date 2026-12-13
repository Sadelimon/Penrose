using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Satır kaydırmalı poster ızgarası; isteğe bağlı "Daha fazla" düğmesi.</summary>
public sealed class PosterIzgarasi : XtraScrollableControl
{
    private readonly ITmdbService _tmdb;
    private readonly GorselYukleyici _gorseller;
    private readonly FlowLayoutPanel _akis = new() { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 0) };
    private readonly SimpleButton _dahaFazla = new() { Text = "Daha fazla göster", Width = 220, Height = 38, Visible = false };
    private readonly PanelControl _alt = new() { Dock = DockStyle.Top, Height = 60, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

    public event Action<Yapim>? Secildi;
    public event Action? DahaFazla;

    public bool DahaFazlaVar { set => _dahaFazla.Visible = value; }
    public int Adet => _akis.Controls.Count;

    public PosterIzgarasi(ITmdbService tmdb, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _gorseller = gorseller;
        PenroseTheme.Dugme(_dahaFazla, birincil: false);
        _dahaFazla.Click += (_, _) => DahaFazla?.Invoke();
        _alt.Controls.Add(_dahaFazla);
        _alt.Resize += (_, _) => _dahaFazla.Location = new Point((_alt.Width - _dahaFazla.Width) / 2, 10);
        Controls.Add(_alt);
        Controls.Add(_akis);
        Resize += (_, _) => _akis.MaximumSize = new Size(ClientSize.Width - 4, 0);
    }

    public void Doldur(IEnumerable<(Yapim Yapim, string? Rozet, string? Alt)> ogeler, bool ekle = false)
    {
        _akis.SuspendLayout();
        if (!ekle)
        {
            foreach (Control c in _akis.Controls) c.Dispose();
            _akis.Controls.Clear();
            VerticalScroll.Value = 0;
        }
        var mevcut = _akis.Controls.OfType<PosterKart>().Select(k => k.Yapim.Anahtar).ToHashSet();
        foreach (var (y, rozet, alt) in ogeler)
        {
            if (!mevcut.Add(y.Anahtar)) continue;
            var kart = new PosterKart(y, _tmdb, _gorseller, rozet, alt);
            kart.Tiklandi += s => Secildi?.Invoke(s);
            _akis.Controls.Add(kart);
        }
        _akis.MaximumSize = new Size(ClientSize.Width - 4, 0);
        _akis.ResumeLayout();
    }

    public void Doldur(IEnumerable<Yapim> ogeler, bool ekle = false) =>
        Doldur(ogeler.Select(y => (y, (string?)null, (string?)null)), ekle);
}
