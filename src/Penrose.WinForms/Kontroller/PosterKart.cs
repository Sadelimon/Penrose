using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Poster + başlık + alt satır kartı. Görsel arka planda yüklenir, hover'da altın çerçeve.</summary>
public sealed class PosterKart : Control
{
    public const int Genislik = 160, PosterYukseklik = 240, Yukseklik = PosterYukseklik + 54;
    private readonly GorselYukleyici _gorseller;
    private Image? _poster;
    private bool _uzerinde;

    public Yapim Yapim { get; }
    public string? Rozet { get; set; }
    public string? Alt { get; set; }
    public event Action<Yapim>? Tiklandi;

    public PosterKart(Yapim yapim, ITmdbService tmdb, GorselYukleyici gorseller, string? rozet = null, string? alt = null)
    {
        Yapim = yapim;
        Rozet = rozet;
        Alt = alt ?? $"{yapim.Tip.Turkce()}{(yapim.Yil is { Length: > 0 } y ? " · " + y : "")}";
        _gorseller = gorseller;
        Size = new Size(Genislik, Yukseklik);
        Margin = new Padding(0, 0, 14, 10);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        _ = YukleAsync(tmdb.GorselUrl(yapim.PosterYolu, "w342"));
        _ipucu.SetToolTip(this, $"{yapim.Baslik}\n{Alt}");
    }

    private readonly ToolTip _ipucu = new();

    protected override void Dispose(bool disposing)
    {
        if (disposing) _ipucu.Dispose();
        base.Dispose(disposing);
    }

    private async Task YukleAsync(string? url)
    {
        _poster = await _gorseller.YukleAsync(url);
        if (!IsDisposed) Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e) { Tiklandi?.Invoke(Yapim); base.OnClick(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        var alan = new RectangleF(1, 1, Width - 2, PosterYukseklik - 2);
        using (var yol = Cizim.Yuvarlak(alan, 8))
        {
            g.SetClip(yol);
            if (_poster is not null)
            {
                Cizim.Kapla(g, _poster, alan);
            }
            else
            {
                using var b = new System.Drawing.Drawing2D.LinearGradientBrush(alan, PenroseTheme.Yuzey, PenroseTheme.Phthalo, 90f);
                g.FillRectangle(b, alan);
                using var f = PenroseTheme.Kalin(11f);
                using var m = new SolidBrush(PenroseTheme.Ikincil);
                g.DrawString(Yapim.Baslik, f, m, RectangleF.Inflate(alan, -12, -12),
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            }
            g.ResetClip();
            using var kalem = new Pen(_uzerinde ? PenroseTheme.Altin : Color.FromArgb(40, 255, 255, 255), _uzerinde ? 2.5f : 1f);
            g.DrawPath(kalem, yol);
        }

        if (Yapim.TmdbPuani > 0)
        {
            using var f = PenroseTheme.Kalin(8.5f);
            var metin = $"★ {Yapim.TmdbPuani:0.0}";
            var olcu = g.MeasureString(metin, f);
            var r = new RectangleF(8, PosterYukseklik - olcu.Height - 12, olcu.Width + 8, olcu.Height + 4);
            using var yol = Cizim.Yuvarlak(r, 4);
            using var b = new SolidBrush(Color.FromArgb(200, PenroseTheme.Zemin));
            g.FillPath(b, yol);
            using var y = new SolidBrush(PenroseTheme.Altin);
            g.DrawString(metin, f, y, r.X + 4, r.Y + 2);
        }

        if (!string.IsNullOrEmpty(Rozet))
        {
            using var f = PenroseTheme.Kalin(8f);
            var olcu = g.MeasureString(Rozet, f);
            var r = new RectangleF(Width - olcu.Width - 16, 8, olcu.Width + 8, olcu.Height + 2);
            using var yol = Cizim.Yuvarlak(r, 4);
            using var b = new SolidBrush(PenroseTheme.Altin);
            g.FillPath(b, yol);
            using var y = new SolidBrush(PenroseTheme.AltinKoyu);
            g.DrawString(Rozet, f, y, r.X + 4, r.Y + 1);
        }

        using var baslikF = PenroseTheme.Kalin(10f);
        using var altF = PenroseTheme.Govde(9f);
        using var metinB = new SolidBrush(PenroseTheme.Metin);
        using var altB = new SolidBrush(PenroseTheme.Ikincil);
        var tek = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        g.DrawString(Yapim.Baslik, baslikF, metinB, new RectangleF(2, PosterYukseklik + 6, Width - 4, 20), tek);
        g.DrawString(Alt, altF, altB, new RectangleF(2, PosterYukseklik + 27, Width - 4, 18), tek);
    }
}
