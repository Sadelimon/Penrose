// Penrose kurulum sihirbazı. Windows'ta hazır bulunan .NET Framework 4 ile çalışır; ek program gerekmez.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Penrose Kurulum")]
[assembly: AssemblyProduct("Penrose")]
[assembly: AssemblyVersion("1.0.0.0")]

internal sealed class KurulumFormu : Form
{
    private static readonly Color Zemin = Color.FromArgb(10, 23, 17), Phthalo = Color.FromArgb(18, 53, 36),
        Altin = Color.FromArgb(216, 169, 76), Metin = Color.FromArgb(232, 241, 235), Soluk = Color.FromArgb(150, 175, 160);

    private readonly Label _baslik = new Label(), _aciklama = new Label(), _durum = new Label();
    private readonly TextBox _klasor = new TextBox();
    private readonly Button _gozat = new Button(), _geri = new Button(), _ileri = new Button(), _iptal = new Button();
    private readonly CheckBox _masaustu = new CheckBox(), _baslat = new CheckBox(), _calistir = new CheckBox();
    private readonly ProgressBar _ilerleme = new ProgressBar();
    private int _adim;

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new KurulumFormu());
    }

    private KurulumFormu()
    {
        Text = "Penrose Kurulumu";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(620, 400);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Zemin;
        ForeColor = Metin;
        Font = new Font("Segoe UI", 10f);

        var sol = new Panel { Dock = DockStyle.Left, Width = 170, BackColor = Phthalo };
        using (var buyuk = new Icon(Icon, 256, 256))
            sol.Controls.Add(new PictureBox { Image = LogoOku() ?? buyuk.ToBitmap(), SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(35, 60, 100, 100) });
        sol.Controls.Add(new Label { Text = "Penrose", Font = new Font("Segoe UI Semibold", 16f), Bounds = new Rectangle(0, 170, 170, 36), TextAlign = ContentAlignment.MiddleCenter });

        _baslik.SetBounds(200, 30, 400, 36);
        _baslik.Font = new Font("Segoe UI Semibold", 16f);
        _aciklama.SetBounds(202, 76, 395, 110);
        _aciklama.ForeColor = Soluk;
        _klasor.SetBounds(204, 190, 300, 26);
        _klasor.BackColor = Phthalo;
        _klasor.ForeColor = Metin;
        _klasor.BorderStyle = BorderStyle.FixedSingle;
        _klasor.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Penrose");
        Dugme(_gozat, "Gözat…", 512, 188, 84, false);
        Kutu(_masaustu, "Masaüstüne kısayol oluştur", 230);
        Kutu(_baslat, "Başlat menüsüne ekle", 258);
        Kutu(_calistir, "Penrose'u şimdi çalıştır", 190);
        _ilerleme.SetBounds(204, 190, 392, 18);
        _durum.SetBounds(202, 216, 395, 44);
        _durum.ForeColor = Soluk;
        Dugme(_geri, "< Geri", 296, 350, 94, false);
        Dugme(_ileri, "İleri >", 398, 350, 94, true);
        Dugme(_iptal, "İptal", 500, 350, 94, false);

        Controls.AddRange(new Control[] { sol, _baslik, _aciklama, _klasor, _gozat, _masaustu, _baslat, _calistir, _ilerleme, _durum, _geri, _ileri, _iptal });
        AcceptButton = _ileri;
        _gozat.Click += delegate { KlasorSec(); };
        _geri.Click += delegate { AdimGoster(0); };
        _iptal.Click += delegate { Close(); };
        _ileri.Click += delegate { Ilerle(); };
        FormClosing += delegate(object s, FormClosingEventArgs e) { if (_adim == 2) e.Cancel = true; };
        AdimGoster(0);
    }

    private static Image LogoOku()
    {
        var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
        return s == null ? null : Image.FromStream(s);
    }

    private void Dugme(Button d, string metin, int x, int y, int en, bool birincil)
    {
        d.Text = metin;
        d.SetBounds(x, y, en, 32);
        d.FlatStyle = FlatStyle.Flat;
        d.FlatAppearance.BorderColor = birincil ? Altin : Color.FromArgb(46, 90, 66);
        d.BackColor = birincil ? Altin : Phthalo;
        d.ForeColor = birincil ? Color.Black : Metin;
    }

    private static void Kutu(CheckBox k, string metin, int y)
    {
        k.Text = metin;
        k.Checked = true;
        k.SetBounds(204, y, 390, 26);
    }

    private void AdimGoster(int adim)
    {
        _adim = adim;
        _klasor.Visible = _gozat.Visible = _masaustu.Visible = _baslat.Visible = _geri.Visible = adim == 1;
        _ilerleme.Visible = _durum.Visible = adim == 2;
        _calistir.Visible = adim == 3;
        _ileri.Enabled = _iptal.Enabled = adim != 2;
        _iptal.Visible = adim != 3;
        switch (adim)
        {
            case 0:
                _baslik.Text = "Penrose'a hoş geldin";
                _aciklama.Text = "Bu sihirbaz, film ve dizi takip uygulaması Penrose'u bilgisayarına kurar.\n\nYönetici izni ya da ek bir program gerekmez. Başlamak için İleri'ye bas.";
                _ileri.Text = "İleri >";
                break;
            case 1:
                _baslik.Text = "Kurulum seçenekleri";
                _aciklama.Text = "Programın kurulacağı klasörü ve oluşturulacak kısayolları seç.";
                _ileri.Text = "Kur";
                break;
            case 2:
                _baslik.Text = "Kuruluyor";
                _aciklama.Text = "Dosyalar kopyalanıyor, lütfen bekle.";
                break;
            default:
                _baslik.Text = "Kurulum tamamlandı";
                _aciklama.Text = "Penrose kullanıma hazır.\n\nKaldırmak için Windows Ayarlar > Uygulamalar bölümünü kullanabilirsin.";
                _ileri.Text = "Bitir";
                break;
        }
    }

    private void KlasorSec()
    {
        using (var d = new FolderBrowserDialog { Description = "Penrose'un kurulacağı klasör" })
            if (d.ShowDialog(this) == DialogResult.OK) _klasor.Text = Path.Combine(d.SelectedPath, "Penrose");
    }

    private void Ilerle()
    {
        if (_adim == 0) { AdimGoster(1); return; }
        if (_adim == 3)
        {
            if (_calistir.Checked)
                Process.Start(new ProcessStartInfo(Path.Combine(_klasor.Text, "Penrose.exe")) { WorkingDirectory = _klasor.Text });
            Close();
            return;
        }

        string hedef;
        try { hedef = Path.GetFullPath(_klasor.Text.Trim()); }
        catch (Exception) { MessageBox.Show(this, "Geçerli bir klasör seç.", Text); return; }
        _klasor.Text = hedef;
        AdimGoster(2);
        bool masaustu = _masaustu.Checked, baslat = _baslat.Checked;
        var is_ = new Thread(delegate()
        {
            string hata = null;
            try { Kur(hedef, masaustu, baslat); }
            catch (Exception ex) { hata = ex.Message; }
            BeginInvoke((Action)delegate
            {
                if (hata == null) { AdimGoster(3); return; }
                AdimGoster(1);
                MessageBox.Show(this, "Kurulum tamamlanamadı. Penrose açıksa kapatıp yeniden dene.\n\n" + hata, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
        });
        is_.SetApartmentState(ApartmentState.STA);   // kısayol oluşturan COM nesnesi için
        is_.IsBackground = true;
        is_.Start();
    }

    private void Kur(string hedef, bool masaustu, bool baslat)
    {
        Directory.CreateDirectory(hedef);
        var kurulanlar = new List<string>();
        long toplam = 0;
        using (var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream("penrose.zip"))
        using (var zip = new ZipArchive(akis, ZipArchiveMode.Read))
        {
            for (var i = 0; i < zip.Entries.Count; i++)
            {
                var g = zip.Entries[i];
                var ad = g.FullName.Replace('/', '\\');
                if (ad.EndsWith("\\")) continue;
                var yol = Path.Combine(hedef, ad);
                Directory.CreateDirectory(Path.GetDirectoryName(yol));
                g.ExtractToFile(yol, true);
                kurulanlar.Add(ad);
                toplam += g.Length;
                var yuzde = (i + 1) * 100 / zip.Entries.Count;
                BeginInvoke((Action)delegate { _ilerleme.Value = yuzde; _durum.Text = ad; });
            }
        }

        // Kaldırıcı yalnızca bu listedeki dosyaları ve kısayolları siler.
        var exe = Path.Combine(hedef, "Penrose.exe");
        var kisayollar = new List<string>();
        if (masaustu) kisayollar.Add(Kisayol(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), exe));
        if (baslat) kisayollar.Add(Kisayol(Environment.GetFolderPath(Environment.SpecialFolder.Programs), exe));
        File.WriteAllLines(Path.Combine(hedef, "kurulum.lst"), kurulanlar.ToArray());
        File.WriteAllLines(Path.Combine(hedef, "kisayol.lst"), kisayollar.ToArray());

        using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Penrose"))
        {
            k.SetValue("DisplayName", "Penrose");
            k.SetValue("DisplayVersion", "1.0.0");
            k.SetValue("Publisher", "Salih Dursun");
            k.SetValue("DisplayIcon", exe);
            k.SetValue("InstallLocation", hedef);
            k.SetValue("UninstallString", "\"" + Path.Combine(hedef, "Kaldir.exe") + "\"");
            k.SetValue("EstimatedSize", (int)(toplam / 1024), RegistryValueKind.DWord);
            k.SetValue("NoModify", 1, RegistryValueKind.DWord);
            k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
        }
    }

    private static string Kisayol(string klasor, string exe)
    {
        var yol = Path.Combine(klasor, "Penrose.lnk");
        dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic k = kabuk.CreateShortcut(yol);
        k.TargetPath = exe;
        k.WorkingDirectory = Path.GetDirectoryName(exe);
        k.Description = "Penrose: film ve dizi takibi";
        k.Save();
        return yol;
    }
}
