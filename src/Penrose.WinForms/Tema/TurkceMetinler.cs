using DevExpress.XtraEditors.Controls;
using DevExpress.XtraScheduler.Localization;

namespace Penrose.WinForms.Tema;

/// <summary>DevExpress'in ileti kutusu ve takvimdeki İngilizce metinlerini Türkçeye çevirir.</summary>
internal static class TurkceMetinler
{
    public static void Uygula()
    {
        Localizer.Active = new DuzenleyiciMetinleri();
        SchedulerLocalizer.Active = new TakvimMetinleri();
    }

    private sealed class DuzenleyiciMetinleri : Localizer
    {
        public override string Language => "Türkçe";

        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxYesButtonText => "&Evet",
            StringId.XtraMessageBoxNoButtonText => "&Hayır",
            StringId.XtraMessageBoxOkButtonText => "&Tamam",
            StringId.XtraMessageBoxCancelButtonText => "&İptal",
            _ => base.GetLocalizedString(id),
        };
    }

    private sealed class TakvimMetinleri : SchedulerLocalizer
    {
        public override string Language => "Türkçe";

        public override string GetLocalizedString(SchedulerStringId id) =>
            id == SchedulerStringId.Caption_AllDay ? "Tüm gün" : base.GetLocalizedString(id);
    }
}
