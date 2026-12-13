using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>"İzlemeye devam et" kartı: küçük görsel, sıradaki bölüm, ilerleme çubuğu ve ✓ İzledim.</summary>
public sealed class DevamKarti : Control
{
    public const int Genislik = 380, Yukseklik = 128;
    private readonly ITmdbService _tmdb;
    private readonly GorselYukleyici _gorseller;
    private readonly SimpleButton _izledim = new() { Text = "✓ İzledim", Size = new Size(104, 30) };
    private Image? _gorsel;
    private bool _uzerinde;

    public Dizi Dizi { get; }
    public DiziIlerlemesi Ilerleme { get; private set; }
    public bool YeniVar { get; set; }

    /// <summary>Sıradaki bölümü işaretler; tamamlanınca kart <see cref="Guncelle"/> ile yenilenir.</summary>
    public event Func<Task>? Izledim;
    public event Action<Dizi>? Tiklandi;

    public DevamKarti(Dizi dizi, DiziIlerlemesi ilerleme, ITmdbService tmdb, GorselYukleyici gorseller)
    {
        Dizi = dizi;
        Ilerleme = ilerleme;
        _tmdb = tmdb;
        _gorseller = gorseller;
        Size = new Size(Genislik, Yukseklik);
        Margin = new Padding(0, 0, 14, 14);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        PenroseTheme.Dugme(_izledim, birincil: true);
        _izledim.Font = PenroseTheme.Kalin(9f);
        _izledim.Location = new Point(Genislik - _izledim.Width - 12, Yukseklik - _izledim.Height - 12);
        _izledim.Click += async (_, _) =>
        {
            if (Izledim is null) return;
            _izledim.Enabled = false;
            try { await Izledim(); }
            finally { if (!IsDisposed) _izledim.Enabled = Ilerleme.Siradaki is not null; }
        };
        Controls.Add(_izledim);
        _izledim.Visible = ilerleme.Siradaki is not null;
        _ = YukleAsync();
    }

    private async Task YukleAsync()
    {
        var yol = Ilerleme.Siradaki?.GorselYolu ?? Dizi.ArkaPlanYolu ?? Dizi.PosterYolu;
        _gorsel = await _gorseller.YukleAsync(_tmdb.GorselUrl(yol, "w300"));
        if (!IsDisposed) Invalidate();
    }

    public void Guncelle(DiziIlerlemesi ilerleme)
    {
        Ilerleme = ilerleme;
        _izledim.Visible = ilerleme.Siradaki is not null;
        _ = YukleAsync();
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e) { Tiklandi?.Invoke(Dizi); base.OnClick(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        using (var z = new SolidBrush(PenroseTheme.Zemin)) g.FillRectangle(z, ClientRectangle);
        var kart = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
        using var yol = Cizim.Yuvarlak(kart, 10);
        using (var b = new SolidBrush(PenroseTheme.Zemin2)) g.FillPath(b, yol);
        using (var k = new Pen(_uzerinde ? PenroseTheme.Altin : PenroseTheme.Cizgi, _uzerinde ? 1.6f : 1f)) g.DrawPath(k, yol);

        var resimAlan = new RectangleF(12, 12, 150, Height - 24);
        using (var rp = Cizim.Yuvarlak(resimAlan, 7))
        {
            g.SetClip(rp);
            if (_gorsel is not null) Cizim.Kapla(g, _gorsel, resimAlan);
            else using (var b = new SolidBrush(PenroseTheme.Yuzey)) g.FillRectangle(b, resimAlan);
            g.ResetClip();
        }

        var x = resimAlan.Right + 14;
        var w = Width - x - 12;
        var tamW = w;
        using var baslikF = PenroseTheme.Kalin(11f);
        using var altF = PenroseTheme.Govde(9.5f);
        using var kucukF = PenroseTheme.Kalin(8f);
        using var metin = new SolidBrush(PenroseTheme.Metin);
        using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
        var tek = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

        var baslikW = tamW - (YeniVar ? 48 : 0);
        g.DrawString(Dizi.Baslik, baslikF, metin, new RectangleF(x, 12, baslikW, 22), tek);
        if (YeniVar)
        {
            var r = new RectangleF(Width - 56, 14, 44, 18);
            using var rp = Cizim.Yuvarlak(r, 4);
            using var b = new SolidBrush(PenroseTheme.Altin);
            g.FillPath(b, rp);
            using var y = new SolidBrush(PenroseTheme.AltinKoyu);
            g.DrawString("YENİ", kucukF, y, r, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        }

        var siradaki = Ilerleme.Siradaki is { } s ? $"Sıradaki: {s.Kod} · {s.Ad}" : "Tüm yayınlanan bölümler izlendi";
        g.DrawString(siradaki, altF, ikincil, new RectangleF(x, 36, w, 20), tek);

        var yuzde = $"%{Math.Floor(Ilerleme.Yuzde):0}";
        using (var yf = PenroseTheme.Kalin(9f))
        {
            var yw = g.MeasureString(yuzde, yf).Width;
            g.DrawString(yuzde, yf, metin, x + w - yw + 2, 60);
            w -= (int)yw + 8;
        }
        var cubuk = new RectangleF(x, 66, w, 6);
        using (var cp = Cizim.Yuvarlak(cubuk, 3))
        using (var b = new SolidBrush(PenroseTheme.Yuzey)) g.FillPath(b, cp);
        if (Ilerleme.Yuzde > 0)
        {
            var dolu = new RectangleF(x, 66, Math.Max(6, w * (float)Ilerleme.Yuzde / 100f), 6);
            using var dp = Cizim.Yuvarlak(dolu, 3);
            using var b = new SolidBrush(PenroseTheme.Nane);
            g.FillPath(b, dp);
        }
        g.DrawString($"{Ilerleme.Izlenen}/{Ilerleme.Yayinlanan}", altF, ikincil, x, 84);
    }
}
