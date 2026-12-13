using DevExpress.XtraEditors;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Kontroller;

/// <summary>Boş liste / hata durumunda ortalanmış mesaj ve isteğe bağlı düğme.</summary>
public sealed class BosDurum : PanelControl
{
    private readonly LabelControl _mesaj;
    private readonly SimpleButton _dugme = new() { Width = 220, Height = 38, Visible = false };
    private Action? _eylem;

    public BosDurum()
    {
        BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        Height = 160;
        _mesaj = PenroseTheme.Etiket("", PenroseTheme.Govde(12f), PenroseTheme.Ikincil);
        _mesaj.AutoSizeMode = LabelAutoSizeMode.None;
        _mesaj.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        _mesaj.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        PenroseTheme.Dugme(_dugme, birincil: true);
        _dugme.Click += (_, _) => _eylem?.Invoke();
        Controls.Add(_mesaj);
        Controls.Add(_dugme);
        Resize += (_, _) => Yerlestir();
        Visible = false;
    }

    public void Goster(string mesaj, string? dugmeMetni = null, Action? eylem = null)
    {
        _mesaj.Text = mesaj;
        _dugme.Text = dugmeMetni ?? "";
        _dugme.Visible = dugmeMetni is not null;
        _eylem = eylem;
        Visible = true;
        Yerlestir();
    }

    public void Gizle() => Visible = false;

    private void Yerlestir()
    {
        _mesaj.SetBounds(20, 30, Math.Max(100, Width - 40), 50);
        _dugme.Location = new Point((Width - _dugme.Width) / 2, 90);
    }
}
