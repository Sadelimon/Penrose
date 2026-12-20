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
        HataYakalayicilariniKur();
        PenroseTheme.Uygula();
        TurkceMetinler.Uygula();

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
            .AddScoped<UygulamaDurumu>()   // oturum başına: çıkış yapınca sayfalar ve durum sıfırlanır
            .AddScoped<Navigasyon>()
            .AddScoped<TakipIslemleri>()
            .AddSingleton(sp => new GorselYukleyici(sp.GetRequiredKeyedService<HttpClient>("tmdb")))
            .BuildServiceProvider();
        var auth = servisler.GetRequiredService<IAuthService>();

        SplashScreenManager.ShowForm(typeof(AcilisEkrani));
        var oturumAcik = Task.Run(() => auth.KayitliOturumuAcAsync()).GetAwaiter().GetResult();
        if (servisler.GetRequiredService<IUserDataService>() is Penrose.Data.Demo.BellekUserDataService demoVeri)
        {
            var tmdb = servisler.GetRequiredService<ITmdbService>();
            Task.Run(() => Task.WhenAll(
                Penrose.Data.Demo.BellekUserDataService.DemoBolumleriniTamamlaAsync(demoVeri, tmdb,
                    Penrose.Data.Demo.BellekUserDataService.DemoBurayaKadar, DateOnly.FromDateTime(DateTime.Now)),
                Penrose.Data.Demo.BellekUserDataService.DemoAfisleriniTamamlaAsync(demoVeri, tmdb))).GetAwaiter().GetResult();
        }
        SplashScreenManager.CloseForm(false);

        while (true)
        {
            if (!oturumAcik)
            {
                using var giris = new GirisForm(auth);
                if (giris.ShowDialog() != DialogResult.OK) return;
            }

            using var oturum = servisler.CreateScope();
            using var ana = ActivatorUtilities.CreateInstance<AnaForm>(oturum.ServiceProvider);
            Application.Run(ana);
            if (!ana.CikisYapildi) return;

            auth.CikisYap();
            oturumAcik = false;
        }
    }

    /// <summary>Beklenmeyen hatalar uygulamayı yığın izli pencereyle düşürmesin: Türkçe mesaj göster, günlüğe yaz.</summary>
    private static void HataYakalayicilariniKur()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => HatayiGoster(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => { if (e.ExceptionObject is Exception ex) Gunluk(ex); };
        TaskScheduler.UnobservedTaskException += (_, e) => { Gunluk(e.Exception); e.SetObserved(); };
    }

    private static void HatayiGoster(Exception ex)
    {
        Gunluk(ex);
        var mesaj = ex is PenroseException p ? p.KullaniciMesaji
            : "Beklenmeyen bir hata oluştu. İşlem tamamlanamadı; uygulamayı kullanmaya devam edebilirsiniz.";
        try { XtraMessageBox.Show(mesaj, "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception) { /* mesaj kutusu bile açılamıyorsa yalnız günlük */ }
    }

    private static void Gunluk(Exception ex)
    {
        try
        {
            var klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Penrose");
            Directory.CreateDirectory(klasor);
            File.AppendAllText(Path.Combine(klasor, "hata.log"), $"[{DateTime.Now:O}] {ex}\n\n");
        }
        catch (Exception) { /* günlük yazılamazsa sessizce geç */ }
    }
}
