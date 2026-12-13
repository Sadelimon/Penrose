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
public sealed class TakvimSayfasi : SayfaTemeli
{
    private const int DiziEtiketi = 1, FilmEtiketi = 2;
    private readonly YeniBolumServisi _servis;
    private readonly UygulamaDurumu _durum;
    private readonly Navigasyon _nav;
    private readonly SchedulerControl _takvim = new() { Dock = DockStyle.Fill };
    private readonly SchedulerDataStorage _veri = new();
    private readonly LabelControl _bilgi;
    private readonly SimpleButton _ay = new() { Text = "Ay", Size = new Size(90, 34) };
    private readonly SimpleButton _ajanda = new() { Text = "Ajanda", Size = new Size(90, 34) };

    public TakvimSayfasi(YeniBolumServisi servis, UygulamaDurumu durum, Navigasyon nav)
    {
        _servis = servis; _durum = durum; _nav = nav;

        _takvim.DataStorage = _veri;
        _veri.Appointments.Labels.Clear();
        var dizi = _veri.Appointments.Labels.CreateNewLabel(DiziEtiketi, "Dizi bölümü");
        dizi.SetColor(PenroseTheme.Nane);
        var film = _veri.Appointments.Labels.CreateNewLabel(FilmEtiketi, "Vizyon");
        film.SetColor(PenroseTheme.Altin);
        _veri.Appointments.Labels.Add(dizi);
        _veri.Appointments.Labels.Add(film);

        _takvim.ActiveViewType = SchedulerViewType.Month;
        _takvim.MonthView.WeekCount = 5;
        _takvim.OptionsCustomization.AllowAppointmentCreate = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentDelete = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentDragBetweenResources = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentResize = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentCopy = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentEdit = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowInplaceEditor = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowDisplayAppointmentForm = AllowDisplayAppointmentForm.Never;
        _takvim.PopupMenuShowing += (_, e) => e.Menu.Items.Clear();
        _takvim.Start = DateTime.Today;
        _takvim.DoubleClick += (_, _) =>
        {
            if (_takvim.SelectedAppointments.FirstOrDefault()?.CustomFields["Yapim"] is Yapim y) _ = _nav.DetayaGitAsync(y);
        };
        _veri.Appointments.CustomFieldMappings.Add(new AppointmentCustomFieldMapping("Yapim", "Yapim"));

        _bilgi = PenroseTheme.Etiket("", PenroseTheme.Govde(10.5f), PenroseTheme.Ikincil);
        _bilgi.Location = new Point(2, 14);
        PenroseTheme.Dugme(_ay, birincil: true);
        PenroseTheme.Dugme(_ajanda, birincil: false);
        _ay.Click += (_, _) => GorunumSec(SchedulerViewType.Month);
        _ajanda.Click += (_, _) => GorunumSec(SchedulerViewType.Agenda);
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 52, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        ust.Controls.AddRange([_bilgi, _ay, _ajanda]);
        ust.Resize += (_, _) =>
        {
            _ajanda.Location = new Point(ust.Width - _ajanda.Width - 4, 6);
            _ay.Location = new Point(_ajanda.Left - _ay.Width - 8, 6);
        };
        Controls.Add(_takvim);
        Controls.Add(ust);
    }

    public override string Baslik => "Takvim";

    private void GorunumSec(SchedulerViewType tur)
    {
        _takvim.ActiveViewType = tur;
        PenroseTheme.Dugme(_ay, birincil: tur == SchedulerViewType.Month);
        PenroseTheme.Dugme(_ajanda, birincil: tur == SchedulerViewType.Agenda);
        if (tur != SchedulerViewType.Month) { _ay.Appearance.Options.UseBackColor = false; }
        if (tur != SchedulerViewType.Agenda) { _ajanda.Appearance.Options.UseBackColor = false; }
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
