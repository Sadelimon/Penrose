using DevExpress.XtraBars;
using Penrose.Core.Models;
using Penrose.Core.Takip;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>
/// Dizinin tüm bölümlerini sezon sezon kareler halinde çizer. Tık: seç; sağ tık: işaretleme menüsü.
/// Yüksekliği genişliğe göre kendini ayarlar (uzun sezonlar satır kaydırır).
/// </summary>
public sealed class BolumIzgarasi : Control
{
    private const int Kare = 22, Aralik = 5, Kose = 4, EtiketGenislik = 40, SatirArasi = 10;
    private static readonly System.Globalization.CultureInfo Tr = new("tr-TR");

    private readonly List<(RectangleF Alan, Bolum Bolum)> _kutular = [];
    private readonly List<(PointF Konum, string Metin)> _etiketler = [];
    private readonly ToolTip _ipucu = new() { InitialDelay = 250, ReshowDelay = 100 };
    private readonly BarManager _barlar;
    private readonly PopupMenu _menu;
    private readonly BarButtonItem _izledim, _izlemedim, _burayaKadar, _sezonuBitir;

    private IReadOnlyList<Sezon> _sezonlar = [];
    private IReadOnlySet<BolumAnahtari> _izlenenler = new HashSet<BolumAnahtari>();
    private DateOnly _bugun;
    private BolumAnahtari? _siradaki;
    private Bolum? _uzerinde;
    private Bolum? _menuBolumu;

    public Bolum? Secili { get; private set; }

    public event Action<Bolum>? BolumSecildi;

    /// <summary>(bölümler, izlendi) — çağıran kaydeder ve <see cref="Doldur"/> ile yeniler.</summary>
    public event Func<IReadOnlyList<BolumAnahtari>, bool, Task>? IsaretlemeIstendi;

    /// <summary>İzleme konumu bu bölüme getirilsin (öncesi izlendi, sonrası izlenmedi).</summary>
    public event Action<Bolum>? BurayaKadarIstendi;

    public BolumIzgarasi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = PenroseTheme.Zemin;

        _barlar = new BarManager { Form = this };
        _menu = new PopupMenu(_barlar);
        _izledim = new BarButtonItem(_barlar, "İzledim");
        _izlemedim = new BarButtonItem(_barlar, "İzlemedim");
        _burayaKadar = new BarButtonItem(_barlar, "Buraya kadar izledim");
        _sezonuBitir = new BarButtonItem(_barlar, "Sezonu bitir");
        _menu.AddItems([_izledim, _izlemedim]);
        _menu.AddItem(_burayaKadar).BeginGroup = true;
        _menu.AddItem(_sezonuBitir);
        _izledim.ItemClick += (_, _) => Iste(b => [b.Anahtar], true);
        _izlemedim.ItemClick += (_, _) => Iste(b => [b.Anahtar], false);
        _burayaKadar.ItemClick += (_, _) => { if (_menuBolumu is { } b) BurayaKadarIstendi?.Invoke(b); };
        _sezonuBitir.ItemClick += (_, _) => Iste(b => IlerlemeHesaplayici.SezonunTumu(_sezonlar.First(s => s.No == b.SezonNo), _bugun), true);
    }

    public void Doldur(IReadOnlyList<Sezon> sezonlar, IReadOnlySet<BolumAnahtari> izlenenler, DateOnly bugun)
    {
        _sezonlar = sezonlar.Where(s => s.No >= 1 && s.Bolumler.Count > 0).OrderBy(s => s.No).ToList();
        _izlenenler = izlenenler;
        _bugun = bugun;
        _siradaki = IlerlemeHesaplayici.Hesapla(_sezonlar, izlenenler, bugun).Siradaki?.Anahtar;
        if (Secili is { } s)
            Secili = _sezonlar.SelectMany(x => x.Bolumler).FirstOrDefault(b => b.Anahtar == s.Anahtar);
        Yerlestir();
    }

    /// <summary>Bir bölümü seçili yapar (örn. sıradaki bölüm ilk açılışta).</summary>
    public void Sec(Bolum? bolum)
    {
        Secili = bolum;
        Invalidate();
        if (bolum is not null) BolumSecildi?.Invoke(bolum);
    }

    private void Iste(Func<Bolum, IReadOnlyList<BolumAnahtari>> secim, bool izlendi)
    {
        if (_menuBolumu is not { } b || IsaretlemeIstendi is null) return;
        var liste = secim(b);
        if (liste.Count > 0) _ = IsaretlemeIstendi(liste, izlendi);
    }

    private void Yerlestir()
    {
        _kutular.Clear();
        _etiketler.Clear();
        var genislik = Math.Max(EtiketGenislik + Kare, Width);
        var sigan = Math.Max(1, (genislik - EtiketGenislik + Aralik) / (Kare + Aralik));
        float y = 0;
        foreach (var s in _sezonlar)
        {
            _etiketler.Add((new PointF(0, y + 3), $"S{s.No}"));
            var bolumler = s.Bolumler.OrderBy(b => b.No).ToList();
            for (var i = 0; i < bolumler.Count; i++)
            {
                var satir = i / sigan;
                var sutun = i % sigan;
                _kutular.Add((new RectangleF(EtiketGenislik + sutun * (Kare + Aralik), y + satir * (Kare + Aralik), Kare, Kare), bolumler[i]));
            }
            var satirSayisi = (bolumler.Count + sigan - 1) / sigan;
            y += satirSayisi * (Kare + Aralik) - Aralik + SatirArasi;
        }
        var yukseklik = (int)Math.Ceiling(Math.Max(Kare, y));
        if (Height != yukseklik) Height = yukseklik;
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (_sezonlar.Count > 0) Yerlestir();
    }

    private Bolum? Bul(Point p) => _kutular.FirstOrDefault(k => RectangleF.Inflate(k.Alan, 2, 2).Contains(p)).Bolum;

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var b = Bul(e.Location);
        if (b == _uzerinde) return;
        _uzerinde = b;
        Cursor = b is null ? Cursors.Default : Cursors.Hand;
        _ipucu.SetToolTip(this, b is null ? null :
            $"{b.Kod} · {b.Ad}" + (b.YayinTarihi is { } t ? $" · {t.ToString("d MMM yyyy", Tr)}" : " · Tarih yok"));
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _uzerinde = null;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (Bul(e.Location) is not { } b) return;
        if (e.Button == MouseButtons.Left) Sec(b);
        else if (e.Button == MouseButtons.Right)
        {
            _menuBolumu = b;
            var yayinda = b.YayinlandiMi(_bugun);
            var izlendi = _izlenenler.Contains(b.Anahtar);
            _izledim.Enabled = yayinda && !izlendi;
            _izlemedim.Enabled = izlendi;
            _burayaKadar.Enabled = yayinda;
            _sezonuBitir.Enabled = _sezonlar.First(s => s.No == b.SezonNo).Bolumler.Any(x => x.YayinlandiMi(_bugun));
            _menu.ShowPopup(PointToScreen(e.Location));
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        if (Cizim.TasarimYazisi(this, g)) return;
        g.Clear(PenroseTheme.Zemin);
        using var etiketF = PenroseTheme.Kalin(9.5f);
        using var etiketB = new SolidBrush(PenroseTheme.Ikincil);
        foreach (var (konum, metin) in _etiketler) g.DrawString(metin, etiketF, etiketB, konum);

        using var nane = new SolidBrush(PenroseTheme.Nane);
        using var yayinda = new SolidBrush(Color.FromArgb(0x1A, 255, 255, 255));
        using var gelecek = new SolidBrush(Color.FromArgb(0x0D, 255, 255, 255));
        using var gelecekCizgi = new Pen(Color.FromArgb(40, 255, 255, 255)) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
        using var altin = new Pen(PenroseTheme.Altin, 2f);
        using var beyaz = new Pen(Color.White, 2f);
        using var uzerinde = new Pen(Color.FromArgb(160, PenroseTheme.Metin), 1f);
        using var sayiF = PenroseTheme.Govde(7f);
        using var sayiB = new SolidBrush(Color.FromArgb(150, PenroseTheme.Metin));
        using var sayiKoyu = new SolidBrush(Color.FromArgb(170, PenroseTheme.Zemin));
        var orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        foreach (var (alan, b) in _kutular)
        {
            using var yol = Cizim.Yuvarlak(alan, Kose);
            var izlendi = _izlenenler.Contains(b.Anahtar);
            var cikti = b.YayinlandiMi(_bugun);
            if (izlendi) g.FillPath(nane, yol);
            else if (cikti) g.FillPath(yayinda, yol);
            else { g.FillPath(gelecek, yol); g.DrawPath(gelecekCizgi, yol); }

            g.DrawString(b.No.ToString(), sayiF, izlendi ? sayiKoyu : sayiB, alan, orta);

            if (Secili?.Anahtar == b.Anahtar) g.DrawPath(beyaz, yol);
            else if (_siradaki == b.Anahtar) g.DrawPath(altin, yol);
            else if (_uzerinde == b) g.DrawPath(uzerinde, yol);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _ipucu.Dispose(); _barlar.Dispose(); }
        base.Dispose(disposing);
    }
}
