using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller.Detay;

/// <summary>Yuvarlak profil fotoğraflı, yatay kayan oyuncu sırası.</summary>
public sealed class OyuncuSirasi : XtraScrollableControl
{
    private ITmdbService _tmdb = null!;
    private GorselYukleyici _gorseller = null!;
    private readonly FlowLayoutPanel _akis = new() { WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Color.Transparent };

    /// <summary>Servisleri bağlar. Yapıcı parametresizdir; tasarımcı kontrolü böyle oluşturabilir.</summary>
    public void Bagla(ITmdbService tmdb, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _gorseller = gorseller;
    }

    public OyuncuSirasi()
    {
        Height = 196;
        Controls.Add(_akis);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Cizim.TasarimYazisi(this, e.Graphics);
    }

    public void Doldur(IEnumerable<Oyuncu> oyuncular)
    {
        _akis.SuspendLayout();
        _akis.Controls.TemizleVeAt();
        foreach (var o in oyuncular.Take(15)) _akis.Controls.Add(new Kart(o, _tmdb, _gorseller));
        _akis.ResumeLayout();
    }

    private sealed class Kart : Control
    {
        private readonly Oyuncu _o;
        private Image? _foto;

        public Kart(Oyuncu o, ITmdbService tmdb, GorselYukleyici gorseller)
        {
            _o = o;
            Size = new Size(116, 176);
            Margin = new Padding(0, 0, 10, 0);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            _ = YukleAsync(tmdb.GorselUrl(o.ProfilYolu, "w185"), gorseller);
        }

        private async Task YukleAsync(string? url, GorselYukleyici g)
        {
            _foto = await g.YukleAsync(url);
            if (!IsDisposed) Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Cizim.Kaliteli(g);
            g.Clear(PenroseTheme.Zemin);
            var daire = new RectangleF(10, 4, 96, 96);
            using var yol = new System.Drawing.Drawing2D.GraphicsPath();
            yol.AddEllipse(daire);
            if (_foto is not null) { g.SetClip(yol); Cizim.Kapla(g, _foto, daire); g.ResetClip(); }
            else
            {
                using var b = new SolidBrush(PenroseTheme.Yuzey);
                g.FillPath(b, yol);
                using var f = PenroseTheme.Kalin(20f);
                using var m = new SolidBrush(PenroseTheme.Ikincil);
                g.DrawString(_o.Ad[..1], f, m, daire, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            }
            using var k = new Pen(PenroseTheme.Cizgi, 1.5f);
            g.DrawPath(k, yol);
            var orta = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            using var adF = PenroseTheme.Kalin(9.5f);
            using var rolF = PenroseTheme.Govde(8.5f);
            using var metin = new SolidBrush(PenroseTheme.Metin);
            using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
            g.DrawString(_o.Ad, adF, metin, new RectangleF(0, 108, Width, 34), orta);
            g.DrawString(_o.Karakter ?? "", rolF, ikincil, new RectangleF(0, 146, Width, 30), orta);
        }
    }
}
