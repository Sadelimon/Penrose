using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Ana sayfanın üstündeki döner vitrin: geniş arka plan, sol degrade, başlık/özet ve iki düğme.</summary>
public sealed class VitrinKontrolu : Control
{
    private const int GecisMs = 7000;
    private ITmdbService _tmdb = null!;
    private GorselYukleyici _gorseller = null!;
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = GecisMs };
    private readonly SimpleButton _detay = new() { Text = "Detaya git", Size = new Size(130, 38) };
    private readonly SimpleButton _takip = new() { Text = "+ Takibe al", Size = new Size(130, 38) };
    private readonly Dictionary<int, Image?> _resimler = [];
    private IReadOnlyList<Yapim> _ogeler = [];
    private int _sira;

    public event Action<Yapim>? Detay;
    public event Action<Yapim>? TakibeAl;

    /// <summary>Takibe al düğmesinin metnini belirlemek için (kütüphanede mi?).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Yapim, bool>? ListedeMi { get; set; }

    /// <summary>Servisleri bağlar. Yapıcı parametresizdir; tasarımcı kontrolü böyle oluşturabilir.</summary>
    public void Bagla(ITmdbService tmdb, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _gorseller = gorseller;
    }

    public VitrinKontrolu()
    {
        Height = 300;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        PenroseTheme.Dugme(_detay, birincil: true);
        PenroseTheme.Dugme(_takip, birincil: false);
        _detay.Click += (_, _) => { if (Simdiki is { } y) Detay?.Invoke(y); };
        _takip.Click += (_, _) => { if (Simdiki is { } y) TakibeAl?.Invoke(y); };
        Controls.Add(_detay);
        Controls.Add(_takip);
        _zamanlayici.Tick += (_, _) => Goster(_sira + 1);
        Cursor = Cursors.Default;
    }

    private Yapim? Simdiki => _ogeler.Count > 0 ? _ogeler[_sira] : null;

    public void Doldur(IReadOnlyList<Yapim> ogeler)
    {
        _ogeler = ogeler;
        _resimler.Clear();
        _zamanlayici.Stop();
        Goster(0);
        if (_ogeler.Count > 1) _zamanlayici.Start();
    }

    /// <summary>Takip düğmesini güncel kütüphane durumuna göre yeniler.</summary>
    public void DurumuYenile()
    {
        var listede = Simdiki is { } y && ListedeMi?.Invoke(y) == true;
        _takip.Text = listede ? "✓ Listede" : "+ Takibe al";
        _takip.Enabled = !listede;
    }

    private void Goster(int sira)
    {
        if (_ogeler.Count == 0) { Invalidate(); return; }
        _sira = ((sira % _ogeler.Count) + _ogeler.Count) % _ogeler.Count;
        DurumuYenile();
        _ = ResimYukleAsync(_sira);
        _ = ResimYukleAsync((_sira + 1) % _ogeler.Count);   // bir sonrakini önceden yükle
        Invalidate();
    }

    private async Task ResimYukleAsync(int sira)
    {
        if (_resimler.ContainsKey(sira)) return;
        _resimler[sira] = null;
        var y = _ogeler[sira];
        var r = await _gorseller.YukleAsync(_tmdb.GorselUrl(y.ArkaPlanYolu ?? y.PosterYolu, "w1280"));
        _resimler[sira] = r;
        if (sira == _sira && !IsDisposed) Invalidate();
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        _detay.Location = new Point(36, Height - 70);
        _takip.Location = new Point(_detay.Right + 12, Height - 70);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        for (var i = 0; i < _ogeler.Count; i++)
            if (NoktaAlani(i).Contains(e.Location))
            {
                Goster(i);
                _zamanlayici.Stop();
                _zamanlayici.Start();
                return;
            }
    }

    private Rectangle NoktaAlani(int i)
    {
        var x = Width - 28 - (_ogeler.Count - i) * 20;
        return new Rectangle(x, Height - 30, 16, 16);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        var alan = new RectangleF(0, 0, Width, Height);
        using var yol = Cizim.Yuvarlak(new RectangleF(0, 0, Width - 1, Height - 1), 14);
        using (var zemin = new SolidBrush(PenroseTheme.Zemin)) g.FillRectangle(zemin, alan);
        g.SetClip(yol);
        using (var b = new LinearGradientBrush(alan, PenroseTheme.Phthalo, PenroseTheme.Zemin2, 0f)) g.FillRectangle(b, alan);

        if (Simdiki is not { } y) { g.ResetClip(); Cizim.TasarimYazisi(this, g); return; }
        if (_resimler.GetValueOrDefault(_sira) is { } resim)
        {
            var sag = new RectangleF(Width * 0.3f, 0, Width * 0.7f, Height);
            Cizim.Kapla(g, resim, sag);
        }

        // Sol degrade: metnin okunması için zemin renginden saydama.
        var degradeAlan = new RectangleF(Width * 0.3f - 1, 0, Width * 0.45f, Height);
        using (var d = new LinearGradientBrush(degradeAlan, PenroseTheme.Zemin2, Color.FromArgb(0, PenroseTheme.Zemin2), 0f))
            g.FillRectangle(d, degradeAlan);
        using (var sol = new SolidBrush(PenroseTheme.Zemin2)) g.FillRectangle(sol, 0, 0, Width * 0.3f, Height);
        var alt = new RectangleF(0, Height * 0.55f, Width, Height * 0.45f + 1);
        using (var d = new LinearGradientBrush(alt, Color.FromArgb(0, PenroseTheme.Zemin), Color.FromArgb(150, PenroseTheme.Zemin), 90f))
            g.FillRectangle(d, alt);

        using var etiketF = PenroseTheme.Kalin(9f);
        using var baslikF = PenroseTheme.Baslik(26f);
        using var bilgiF = PenroseTheme.Govde(10f);
        using var ozetF = PenroseTheme.Govde(10.5f);
        using var altin = new SolidBrush(PenroseTheme.Altin);
        using var metin = new SolidBrush(PenroseTheme.Metin);
        using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
        var genislik = Math.Min(560, Width * 0.5f);

        g.DrawString($"TREND · {y.Tip.Turkce().ToUpper(new System.Globalization.CultureInfo("tr-TR"))}", etiketF, altin, 36, 30);
        var baslikAlan = new RectangleF(34, 50, genislik, 50);
        g.DrawString(y.Baslik, baslikF, metin, baslikAlan, new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap });
        var bilgi = string.Join("  ·  ", new[] { y.TmdbPuani > 0 ? $"★ {y.TmdbPuani:0.0}" : null, y.Yil, string.Join(", ", y.Turler.Take(3).Select(t => t.Ad)) }
            .Where(s => !string.IsNullOrEmpty(s)));
        g.DrawString(bilgi, bilgiF, ikincil, 36, 104);
        if (!string.IsNullOrWhiteSpace(y.Ozet))
            g.DrawString(y.Ozet, ozetF, metin, new RectangleF(36, 132, genislik, Height - 132 - 84),
                new StringFormat { Trimming = StringTrimming.EllipsisWord });

        for (var i = 0; i < _ogeler.Count; i++)
        {
            var r = NoktaAlani(i);
            var nokta = i == _sira ? new RectangleF(r.X, r.Y + 5, 16, 6) : new RectangleF(r.X + 5, r.Y + 5, 6, 6);
            using var np = Cizim.Yuvarlak(nokta, 3);
            using var nb = new SolidBrush(i == _sira ? PenroseTheme.Altin : Color.FromArgb(140, PenroseTheme.Metin));
            g.FillPath(nb, np);
        }
        g.ResetClip();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _zamanlayici.Dispose();
        base.Dispose(disposing);
    }
}
