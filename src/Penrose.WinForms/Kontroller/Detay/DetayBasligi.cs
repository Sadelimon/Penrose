using System.Drawing.Drawing2D;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller.Detay;

/// <summary>Detay sayfasının üst bölümü: arka plan, poster, başlık, bilgi satırı ve platform logoları.</summary>
public sealed class DetayBasligi : Panel
{
    public const int Yukseklik = 340, PosterX = 0, PosterGenislik = 190;
    private ITmdbService _tmdb = null!;
    private GorselYukleyici _gorseller = null!;
    private YapimDetay? _detay;
    private Image? _arkaPlan, _poster;
    private readonly List<(Platform Platform, Image? Logo)> _platformlar = [];
    private int _surum;

    /// <summary>Servisleri bağlar. Yapıcı parametresizdir; tasarımcı kontrolü böyle oluşturabilir.</summary>
    public void Bagla(ITmdbService tmdb, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _gorseller = gorseller;
    }

    public DetayBasligi()
    {
        Height = Yukseklik;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
    }

    public async Task DoldurAsync(YapimDetay detay)
    {
        var surum = ++_surum;
        _detay = detay;
        _arkaPlan = _poster = null;
        _platformlar.Clear();
        _platformlar.AddRange(detay.Platformlar.Take(6).Select(p => (p, (Image?)null)));
        Invalidate();

        var y = detay.Yapim;
        var arka = _gorseller.YukleAsync(_tmdb.GorselUrl(y.ArkaPlanYolu, "w1280"));
        var poster = _gorseller.YukleAsync(_tmdb.GorselUrl(y.PosterYolu, "w342"));
        var logolar = detay.Platformlar.Take(6).Select(p => _gorseller.YukleAsync(_tmdb.GorselUrl(p.LogoYolu, "w92"))).ToList();
        await Task.WhenAll([arka, poster, .. logolar]);
        if (surum != _surum || IsDisposed) return;
        _arkaPlan = arka.Result;
        _poster = poster.Result;
        for (var i = 0; i < logolar.Count; i++) _platformlar[i] = (_platformlar[i].Platform, logolar[i].Result);
        Invalidate();
    }

    private static string BilgiSatiri(Yapim y, int turSayisi) => string.Join(turSayisi > 1 ? "   ·   " : " · ", new[]
    {
        y.Yil, string.Join(", ", y.Turler.Take(turSayisi).Select(t => t.Ad)), y.SureMetni,
        y.TmdbPuani > 0 ? $"★ {y.TmdbPuani:0.0}" : null, y is Dizi d && d.BittiMi ? "Tamamlandı" : null,
    }.Where(s => !string.IsNullOrEmpty(s)));

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        if (Cizim.TasarimYazisi(this, g)) return;
        g.Clear(PenroseTheme.Zemin);
        if (_detay is null) return;
        var y = _detay.Yapim;

        var ust = new RectangleF(0, 0, Width, Yukseklik - 40);
        using (var yol = Cizim.Yuvarlak(ust, 14))
        {
            g.SetClip(yol);
            using (var b = new LinearGradientBrush(ust, PenroseTheme.Phthalo, PenroseTheme.Zemin2, 30f)) g.FillRectangle(b, ust);
            if (_arkaPlan is not null)
            {
                Cizim.Kapla(g, _arkaPlan, ust);
                using var karart = new SolidBrush(Color.FromArgb(110, PenroseTheme.Zemin));
                g.FillRectangle(karart, ust);
            }
            using (var sol = new LinearGradientBrush(ust, Color.FromArgb(235, PenroseTheme.Zemin2), Color.FromArgb(40, PenroseTheme.Zemin2), 0f))
                g.FillRectangle(sol, ust);
            g.ResetClip();
        }
        var alt = new RectangleF(0, Yukseklik - 140, Width, 141);
        using (var b = new LinearGradientBrush(alt, Color.FromArgb(0, PenroseTheme.Zemin), PenroseTheme.Zemin, 90f)) g.FillRectangle(b, alt);

        var posterAlan = new RectangleF(32, 36, PosterGenislik, PosterGenislik * 1.5f);
        using (var pp = Cizim.Yuvarlak(posterAlan, 10))
        {
            using (var golge = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            using (var gp = Cizim.Yuvarlak(RectangleF.Inflate(posterAlan, 3, 3), 12)) g.FillPath(golge, gp);
            g.SetClip(pp);
            if (_poster is not null) Cizim.Kapla(g, _poster, posterAlan);
            else using (var b = new SolidBrush(PenroseTheme.Yuzey)) g.FillRectangle(b, posterAlan);
            g.ResetClip();
            using var k = new Pen(Color.FromArgb(50, 255, 255, 255));
            g.DrawPath(k, pp);
        }

        var x = posterAlan.Right + 28;
        var w = Math.Max(200, Width - x - 20);   // başlık ve bilgi satırı eylem düğmelerinin üstünde kalır
        using var etiketF = PenroseTheme.Kalin(9f);
        using var baslikF = Cizim.Sigdir(g, y.Baslik, PenroseTheme.Baslik, 28f, 16f, w);
        using var orjF = PenroseTheme.Govde(10f);
        using var bilgiF = PenroseTheme.Govde(10.5f);
        using var altin = new SolidBrush(PenroseTheme.Altin);
        using var metin = new SolidBrush(PenroseTheme.Metin);
        using var ikincil = new SolidBrush(PenroseTheme.Ikincil);

        g.DrawString(y.Tip == MedyaTipi.Dizi ? "DİZİ" : "FİLM", etiketF, altin, x + 2, 60);
        using var tek = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        var baslikY = baslikF.GetHeight(g) + 6;
        g.DrawString(y.Baslik, baslikF, metin, new RectangleF(x, 78, w, baslikY), tek);
        var yy = 78 + baslikY;
        if (!string.IsNullOrEmpty(y.OrijinalBaslik) && y.OrijinalBaslik != y.Baslik)
        {
            g.DrawString(y.OrijinalBaslik, orjF, ikincil, new RectangleF(x + 2, yy, w, 22), tek);
            yy += 22;
        }
        // Dar pencerede satır sığmıyorsa tür sayısı azaltılır.
        var turSayisi = 3;
        while (turSayisi > 1 && g.MeasureString(BilgiSatiri(y, turSayisi), bilgiF).Width > w) turSayisi--;
        g.DrawString(BilgiSatiri(y, turSayisi), bilgiF, metin, new RectangleF(x + 2, yy + 6, w, 24), tek);

        if (_platformlar.Count > 0)
        {
            var py = yy + 44;
            g.DrawString("İzle:", orjF, ikincil, x + 2, py + 9);
            var px = x + 44;
            foreach (var (platform, logo) in _platformlar)
            {
                if (px + 34 > Width - 340) break;   // sağdaki düğmelerin altına girmesin
                var r = new RectangleF(px, py, 34, 34);
                using var lp = Cizim.Yuvarlak(r, 8);
                if (logo is not null) { g.SetClip(lp); g.DrawImage(logo, r); g.ResetClip(); }
                else
                {
                    using var b = new SolidBrush(PenroseTheme.Yuzey);
                    g.FillPath(b, lp);
                    using var f = PenroseTheme.Kalin(7f);
                    g.DrawString(platform.Ad[..Math.Min(3, platform.Ad.Length)], f, metin, r,
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                }
                px += 42;
            }
        }
    }
}
