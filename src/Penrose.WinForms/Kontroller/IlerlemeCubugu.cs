using System.ComponentModel;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>İnce, yuvarlak köşeli ilerleme çubuğu.</summary>
public sealed class IlerlemeCubugu : Control
{
    private double _oran;

    public IlerlemeCubugu() =>
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

    [Category("Penrose"), DefaultValue(0d), Description("Doluluk (0-1).")]
    public double Oran { get => _oran; set { _oran = Math.Clamp(value, 0, 1); Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Cizim.Kaliteli(g);
        g.Clear(PenroseTheme.Zemin);
        using var arka = Cizim.Yuvarlak(new RectangleF(0, 0, Width - 1, Height - 1), (Height - 1) / 2f);
        using (var b = new SolidBrush(PenroseTheme.Yuzey)) g.FillPath(b, arka);
        if (_oran <= 0) return;
        using var dolu = Cizim.Yuvarlak(new RectangleF(0, 0, Math.Max(Height, (float)(_oran * (Width - 1))), Height - 1), (Height - 1) / 2f);
        using var n = new SolidBrush(PenroseTheme.Nane);
        g.FillPath(n, dolu);
    }
}
