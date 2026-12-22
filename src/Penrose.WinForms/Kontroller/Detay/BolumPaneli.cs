using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller.Detay;

/// <summary>Seçili bölümün görseli, bilgileri ve işaretleme düğmeleri.</summary>
public sealed class BolumPaneli : Control
{
    public const int Genislik = 330;
    private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
    private ITmdbService _tmdb = null!;
    private GorselYukleyici _gorseller = null!;
    private readonly SimpleButton _izle = new() { Size = new Size(146, 36) };
    private readonly SimpleButton _burayaKadar = new() { Text = "Buraya kadar", Size = new Size(146, 36) };
    private Bolum? _bolum;
    private bool _izlendi;
    private Image? _gorsel;

    /// <summary>(bölüm, izlendi mi yapılsın)</summary>
    public event Action<Bolum, bool>? IzleTiklandi;
    public event Action<Bolum>? BurayaKadarTiklandi;

    /// <summary>Servisleri bağlar. Yapıcı parametresizdir; tasarımcı kontrolü böyle oluşturabilir.</summary>
    public void Bagla(ITmdbService tmdb, GorselYukleyici gorseller)
    {
        _tmdb = tmdb;
        _gorseller = gorseller;
    }

    public BolumPaneli()
    {
        Width = Genislik;
        Height = 420;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        PenroseTheme.Dugme(_izle, birincil: true);
        PenroseTheme.Dugme(_burayaKadar, birincil: false);
        _izle.Click += (_, _) => { if (_bolum is { } b) IzleTiklandi?.Invoke(b, !_izlendi); };
        _burayaKadar.Click += (_, _) => { if (_bolum is { } b) BurayaKadarTiklandi?.Invoke(b); };
        Controls.Add(_izle);
        Controls.Add(_burayaKadar);
        Goster(null, false, false);
    }

    public void Goster(Bolum? bolum, bool izlendi, bool yayinda)
    {
        // Görsel yolu da karşılaştırılır: iki farklı dizinin S1B1 bölümü aynı anahtara sahiptir.
        var degisti = !AyniGorsel(bolum, _bolum);
        _bolum = bolum;
        _izlendi = izlendi;
        _izle.Text = izlendi ? "İzlenmedi yap" : "✓ İzledim";
        _izle.Visible = _burayaKadar.Visible = bolum is not null;
        _izle.Enabled = _burayaKadar.Enabled = yayinda;
        if (degisti) { _gorsel = null; if (bolum is not null) _ = YukleAsync(bolum); }
        Invalidate();
    }

    private static bool AyniGorsel(Bolum? a, Bolum? b) => a?.Anahtar == b?.Anahtar && a?.GorselYolu == b?.GorselYolu;

    private async Task YukleAsync(Bolum b)
    {
        var r = await _gorseller.YukleAsync(_tmdb.GorselUrl(b.GorselYolu, "w300"));
        if (AyniGorsel(_bolum, b) && !IsDisposed) { _gorsel = r; Invalidate(); }
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        _izle.Location = new Point(14, Height - 50);
        _burayaKadar.Location = new Point(_izle.Right + 10, Height - 50);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        if (Cizim.TasarimYazisi(this, g)) return;
        g.Clear(PenroseTheme.Zemin);
        using var yol = Cizim.Yuvarlak(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 12);
        using (var b = new SolidBrush(PenroseTheme.Zemin2)) g.FillPath(b, yol);
        using (var k = new Pen(PenroseTheme.Cizgi)) g.DrawPath(k, yol);

        using var metin = new SolidBrush(PenroseTheme.Metin);
        using var ikincil = new SolidBrush(PenroseTheme.Ikincil);
        if (_bolum is not { } bol)
        {
            using var f = PenroseTheme.Govde(10f);
            g.DrawString("Ayrıntı için bir bölüm seç.\nSağ tık: işaretleme seçenekleri.", f, ikincil,
                new RectangleF(20, 20, Width - 40, Height - 40), new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            return;
        }

        var gorsel = new RectangleF(14, 14, Width - 28, (Width - 28) * 9f / 16f);
        using (var gp = Cizim.Yuvarlak(gorsel, 8))
        {
            g.SetClip(gp);
            if (_gorsel is not null) Cizim.Kapla(g, _gorsel, gorsel);
            else using (var b = new SolidBrush(PenroseTheme.Yuzey)) g.FillRectangle(b, gorsel);
            g.ResetClip();
        }
        if (_izlendi)
        {
            var r = new RectangleF(gorsel.Right - 78, gorsel.Y + 8, 70, 20);
            using var rp = Cizim.Yuvarlak(r, 4);
            using var b = new SolidBrush(PenroseTheme.Nane);
            g.FillPath(b, rp);
            using var f = PenroseTheme.Kalin(8f);
            using var k = new SolidBrush(PenroseTheme.Zemin);
            g.DrawString("İZLENDİ", f, k, r, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        }

        var y = gorsel.Bottom + 12;
        using var kodF = PenroseTheme.Kalin(9f);
        using var adF = PenroseTheme.Kalin(12f);
        using var bilgiF = PenroseTheme.Govde(9.5f);
        using var ozetF = PenroseTheme.Govde(9.5f);
        using var altin = new SolidBrush(PenroseTheme.Altin);
        g.DrawString(bol.Kod, kodF, altin, 14, y);
        g.DrawString(bol.Ad, adF, metin, new RectangleF(14, y + 18, Width - 28, 24),
            new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap });
        var bilgi = string.Join("  ·  ", new[]
        {
            bol.YayinTarihi?.ToString("d MMMM yyyy", Tr) ?? "Tarih belli değil",
            bol.SureDakika is { } dk ? $"{dk} dk" : null,
            bol.TmdbPuani > 0 ? $"★ {bol.TmdbPuani:0.0}" : null,
        }.Where(s => s is not null));
        g.DrawString(bilgi, bilgiF, ikincil, 14, y + 44);
        var ozetAlan = new RectangleF(14, y + 68, Width - 28, Height - (y + 68) - 60);
        if (ozetAlan.Height > 10)
            g.DrawString(string.IsNullOrWhiteSpace(bol.Ozet) ? "Özet yok." : bol.Ozet, ozetF, metin, ozetAlan,
                new StringFormat { Trimming = StringTrimming.EllipsisWord });
    }
}
