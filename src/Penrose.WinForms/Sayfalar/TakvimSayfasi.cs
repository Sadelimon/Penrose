using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Core.Takip;
using Penrose.Data.Takip;
using Penrose.WinForms.Altyapi;
using Penrose.WinForms.Tema;

namespace Penrose.WinForms.Sayfalar;

/// <summary>Önümüzdeki 60 günün bölüm ve vizyon takvimi (salt okunur SchedulerControl; Ay ve Ajanda görünümü).</summary>
public sealed partial class TakvimSayfasi : SayfaTemeli
{
    private const int DiziEtiketi = 1, FilmEtiketi = 2, GunSayisi = 60;
    private readonly YeniBolumServisi _servis;
    private readonly UygulamaDurumu _durum;
    private readonly Navigasyon _nav;

    public TakvimSayfasi(YeniBolumServisi servis, UygulamaDurumu durum, Navigasyon nav)
    {
        _servis = servis; _durum = durum; _nav = nav;

        InitializeComponent();
        _veri.Appointments.Labels.Clear();
        var dizi = _veri.Appointments.Labels.CreateNewLabel(DiziEtiketi, "Dizi bölümü");
        dizi.SetColor(PenroseTheme.Nane);
        var film = _veri.Appointments.Labels.CreateNewLabel(FilmEtiketi, "Vizyon");
        film.SetColor(PenroseTheme.Altin);
        _veri.Appointments.Labels.Add(dizi);
        _veri.Appointments.Labels.Add(film);

        _takvim.PopupMenuShowing += (_, e) => e.Menu.Items.Clear();
        _takvim.Start = DateTime.Today;
        _takvim.AgendaView.DayCount = GunSayisi;
        _takvim.AgendaView.NavigationButtonVisibility = NavigationButtonVisibility.Never;
        _takvim.DoubleClick += (_, _) =>
        {
            if (_takvim.SelectedAppointments.FirstOrDefault()?.CustomFields["Yapim"] is Yapim y) _ = _nav.DetayaGitAsync(y);
        };
        _veri.Appointments.CustomFieldMappings.Add(new AppointmentCustomFieldMapping("Yapim", "Yapim"));

        _bilgi.Text = "";
        _ay.Click += (_, _) => GorunumSec(SchedulerViewType.Month);
        _ajanda.Click += (_, _) => GorunumSec(SchedulerViewType.Agenda);
    }

    public override string Baslik => "Takvim";

    private void GorunumSec(SchedulerViewType tur)
    {
        _takvim.ActiveViewType = tur;
        _takvim.Start = DateTime.Today;
        foreach (var (dugme, secili) in new[] { (_ay, tur == SchedulerViewType.Month), (_ajanda, tur == SchedulerViewType.Agenda) })
        {
            PenroseTheme.Dugme(dugme, birincil: secili);
            if (secili) continue;
            dugme.Appearance.Options.UseBackColor = dugme.Appearance.Options.UseForeColor = false;
            dugme.AppearanceHovered.Options.UseBackColor = dugme.AppearancePressed.Options.UseBackColor = false;
        }
    }

    public override async Task YukleAsync(object? parametre)
    {
        Yukleniyor(true);
        try
        {
            var liste = await _servis.YaklasanlarAsync(_durum.Kutuphane);
            Doldur(liste);
        }
        catch (PenroseException ex)
        {
            _bilgi.Text = ex.Message;
        }
        finally { Yukleniyor(false); }
    }

    private void Doldur(IReadOnlyList<YaklasanEtkinlik> liste)
    {
        _veri.Appointments.Items.BeginUpdate();
        try
        {
            _veri.Appointments.Clear();
            foreach (var e in liste)
            {
                var a = _veri.CreateAppointment(AppointmentType.Normal);
                a.AllDay = true;
                a.Start = e.Tarih.ToDateTime(TimeOnly.MinValue);
                a.End = a.Start.AddDays(1);
                a.Subject = e.Yapim is Film ? $"🎬 {e.Baslik}" : $"{e.Baslik} · {e.Altyazi.Split(" · ")[0]}";
                a.Description = e.Altyazi;
                a.LabelKey = e.Yapim is Film ? FilmEtiketi : DiziEtiketi;
                a.CustomFields["Yapim"] = e.Yapim;
                _veri.Appointments.Add(a);
            }
        }
        finally { _veri.Appointments.Items.EndUpdate(); }

        var bolum = liste.Count(e => e.Yapim is Dizi);
        var film = liste.Count - bolum;
        _bilgi.Text = liste.Count == 0
            ? "Önümüzdeki 60 günde takip ettiğin dizilerde yeni bölüm ya da izleme listende vizyon yok."
            : $"Önümüzdeki 60 gün: {bolum} bölüm, {film} vizyon. Ayrıntı için çift tıkla.";
    }
}
