using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using Microsoft.Extensions.DependencyInjection;
using Penrose.Core.Servisler;
using Penrose.Data;
using Penrose.Data.Ayarlar;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Formlar;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        PenroseTheme.Uygula();

        PenroseAyarlari ayar;
        try
        {
            ayar = PenroseAyarlari.Yukle(AppContext.BaseDirectory);
        }
        catch (PenroseException ex)
        {
            XtraMessageBox.Show(ex.Message, "Penrose — Ayar hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var servisler = new ServiceCollection()
            .AddPenroseData(ayar, demo: args.Contains("--demo"))
            .AddSingleton<UygulamaDurumu>()
            .AddSingleton<Navigasyon>()
            .AddSingleton<TakipIslemleri>()
            .AddSingleton(sp => new GorselYukleyici(sp.GetRequiredKeyedService<HttpClient>("tmdb")))
            .BuildServiceProvider();
        var auth = servisler.GetRequiredService<IAuthService>();

        SplashScreenManager.ShowForm(typeof(AcilisEkrani));
        var oturumAcik = Task.Run(() => auth.KayitliOturumuAcAsync()).GetAwaiter().GetResult();
        if (servisler.GetRequiredService<IUserDataService>() is Penrose.Data.Demo.BellekUserDataService demoVeri)
            Task.Run(() => Penrose.Data.Demo.BellekUserDataService.DemoBolumleriniTamamlaAsync(demoVeri,
                servisler.GetRequiredService<ITmdbService>(), Penrose.Data.Demo.BellekUserDataService.DemoBurayaKadar,
                DateOnly.FromDateTime(DateTime.Now))).GetAwaiter().GetResult();
        SplashScreenManager.CloseForm(false);

        while (true)
        {
            if (!oturumAcik)
            {
                using var giris = new GirisForm(auth);
                if (giris.ShowDialog() != DialogResult.OK) return;
            }

            using var ana = ActivatorUtilities.CreateInstance<AnaForm>(servisler);
            Application.Run(ana);
            if (!ana.CikisYapildi) return;

            auth.CikisYap();
            servisler.GetRequiredService<UygulamaDurumu>().Temizle();
            oturumAcik = false;
        }
    }
}
