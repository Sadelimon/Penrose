using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using Microsoft.Extensions.DependencyInjection;
using Penrose.Core.Models;
using Penrose.Core.Servisler;

namespace Penrose.WinForms.Altyapi;

/// <summary>Her sayfa bir XtraUserControl; parametreyle yüklenir.</summary>
public interface ISayfa
{
    string Baslik { get; }
    Task YukleAsync(object? parametre);
}

public static class SayfaAdlari
{
    public const string AnaSayfa = "AnaSayfa", Takip = "Takip", SeninIcin = "SeninIcin", Kesfet = "Kesfet",
        Listeler = "Listeler", Takvim = "Takvim", Profil = "Profil", Detay = "Detay";
}

/// <summary>NavigationFrame üzerinde sayfa geçişi ve geri geçmişi.</summary>
public sealed class Navigasyon(IServiceProvider servisler)
{
    private readonly Dictionary<string, Type> _turler = [];
    private readonly Dictionary<string, NavigationPage> _sayfalar = [];
    private readonly Stack<(string Ad, object? Parametre)> _gecmis = new();
    private (string Ad, object? Parametre)? _simdiki;
    private NavigationFrame? _cerceve;

    public event Action<string, string>? SayfaDegisti;   // (ad, başlık)

    public bool GeriGidebilir => _gecmis.Count > 0;

    public void Baglan(NavigationFrame cerceve) => _cerceve = cerceve;

    public void Kaydet<T>(string ad) where T : XtraUserControl, ISayfa => _turler[ad] = typeof(T);

    public Task DetayaGitAsync(Yapim y) => GitAsync(SayfaAdlari.Detay, y);

    public Task GitAsync(string ad, object? parametre = null) => GitAsync(ad, parametre, gecmiseEkle: true);

    public async Task GeriAsync()
    {
        if (_gecmis.Count == 0) return;
        var (ad, p) = _gecmis.Pop();
        await GitAsync(ad, p, gecmiseEkle: false);
    }

    private async Task GitAsync(string ad, object? parametre, bool gecmiseEkle)
    {
        if (_cerceve is null) return;
        if (gecmiseEkle && _simdiki is { } s && !(s.Ad == ad && Equals(s.Parametre, parametre))) _gecmis.Push(s);
        _simdiki = (ad, parametre);

        if (!_sayfalar.TryGetValue(ad, out var sayfa))
        {
            var kontrol = (XtraUserControl)ActivatorUtilities.CreateInstance(servisler, _turler[ad]);
            kontrol.Dock = DockStyle.Fill;
            sayfa = new NavigationPage { Caption = ad };
            sayfa.Controls.Add(kontrol);
            _sayfalar[ad] = sayfa;
            _cerceve.Pages.Add(sayfa);
        }

        _cerceve.SelectedPage = sayfa;
        var isayfa = (ISayfa)sayfa.Controls[0];
        SayfaDegisti?.Invoke(ad, isayfa.Baslik);
        try
        {
            await isayfa.YukleAsync(parametre);
            if (_simdiki?.Ad == ad) SayfaDegisti?.Invoke(ad, isayfa.Baslik);   // başlık yüklemeden sonra netleşebilir
        }
        catch (PenroseException ex)
        {
            XtraMessageBox.Show(sayfa.FindForm(), ex.Message, "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
