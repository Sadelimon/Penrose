using DevExpress.XtraEditors;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Sayfaların ortak tabanı: koyu zemin, iç boşluk ve yükleniyor göstergesi.</summary>
public abstract class SayfaTemeli : XtraUserControl, ISayfa
{
    private IDisposable? _yukleniyor;

    protected SayfaTemeli()
    {
        Appearance.BackColor = PenroseTheme.Zemin;
        Appearance.Options.UseBackColor = true;
        Padding = new Padding(28, 18, 28, 12);
    }

    public abstract string Baslik { get; }
    public abstract Task YukleAsync(object? parametre);

    /// <summary>Sayfanın üstünde DevExpress overlay "yükleniyor" göstergesi.</summary>
    protected void Yukleniyor(bool acik)
    {
        if (acik && _yukleniyor is null && IsHandleCreated && Visible)
            _yukleniyor = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(this, new DevExpress.XtraSplashScreen.OverlayWindowOptions(
                backColor: PenroseTheme.Zemin, opacity: 0.6, fadeIn: false, fadeOut: false));
        else if (!acik && _yukleniyor is not null)
        {
            _yukleniyor.Dispose();
            _yukleniyor = null;
        }
    }

    protected static LabelControl SayfaBasligi(string metin, string? alt = null)
    {
        var l = PenroseTheme.Etiket(metin, PenroseTheme.Baslik(22f), PenroseTheme.Metin);
        l.Dock = DockStyle.Top;
        l.AutoSizeMode = LabelAutoSizeMode.None;
        l.Height = 46;
        return l;
    }
}

/// <summary>Henüz doldurulmamış sayfalar için geçici sayfa.</summary>
public abstract class YerTutucuSayfa : SayfaTemeli
{
    protected YerTutucuSayfa() => Controls.Add(SayfaBasligi(GetType().Name));
    public override Task YukleAsync(object? parametre) => Task.CompletedTask;
}

public sealed class AnaSayfa : YerTutucuSayfa { public override string Baslik => "Ana Sayfa"; }
public sealed class TakipSayfasi : YerTutucuSayfa { public override string Baslik => "Takip Ettiklerim"; }
public sealed class SeninIcinSayfasi : YerTutucuSayfa { public override string Baslik => "Senin İçin"; }
public sealed class KesfetSayfasi : YerTutucuSayfa { public override string Baslik => "Keşfet"; }
public sealed class ListelerSayfasi : YerTutucuSayfa { public override string Baslik => "Listelerim"; }
public sealed class TakvimSayfasi : YerTutucuSayfa { public override string Baslik => "Takvim"; }
public sealed class ProfilSayfasi : YerTutucuSayfa { public override string Baslik => "Profil"; }
public sealed class DetaySayfasi : YerTutucuSayfa { public override string Baslik => "Detay"; }
