using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace Penrose.WinForms.Tema;

/// <summary>Penrose renk paleti, yazı tipleri ve DevExpress skin özelleştirmesi.</summary>
public static class PenroseTheme
{
    public static readonly Color Zemin = ColorTranslator.FromHtml("#0A1711");
    public static readonly Color Zemin2 = ColorTranslator.FromHtml("#0F241A");
    public static readonly Color Phthalo = ColorTranslator.FromHtml("#123524");
    public static readonly Color Yuzey = ColorTranslator.FromHtml("#1A4632");
    public static readonly Color Cizgi = ColorTranslator.FromHtml("#22573E");
    public static readonly Color Metin = ColorTranslator.FromHtml("#E8F1EB");
    public static readonly Color Ikincil = ColorTranslator.FromHtml("#8FAA9B");
    public static readonly Color Soluk = ColorTranslator.FromHtml("#5E7A6B");
    public static readonly Color Altin = ColorTranslator.FromHtml("#D9A94E");
    public static readonly Color AltinKoyu = ColorTranslator.FromHtml("#1A1205");
    public static readonly Color Nane = ColorTranslator.FromHtml("#4CC38A");
    public static readonly Color Kirmizi = ColorTranslator.FromHtml("#E5735F");

    private const string Aile = "Segoe UI";
    private const string AileKalin = "Segoe UI Semibold";

    public static Font Govde(float boyut = 10f) => new(Aile, boyut);
    public static Font Kalin(float boyut = 10f) => new(AileKalin, boyut);
    public static Font Baslik(float boyut = 20f) => new(AileKalin, boyut, FontStyle.Bold);

    private static bool _uygulandi;

    /// <summary>
    /// WXI "Darkness" paletini Penrose yeşili ve altın vurguya çevirir. Herhangi bir form açılmadan çağrılmalı.
    /// Taban form ve sayfalar da çağırır; böylece Visual Studio tasarımcısı aynı renklerle açılır.
    /// </summary>
    public static void Uygula()
    {
        if (_uygulandi) return;
        _uygulandi = true;
        WindowsFormsSettings.DefaultFont = Govde(10f);
        WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
        UserLookAndFeel.Default.SetSkinStyle("WXI", "Darkness");

        var palet = (SvgPalette)CommonSkins.GetSkin(UserLookAndFeel.Default).SvgPalettes[Skin.DefaultSkinPaletteName];
        void R(string ad, string renk) { if (palet[ad] is { } c) c.Value = ColorTranslator.FromHtml(renk); }

        R("Background 200", "#123524"); R("Background 100", "#0F241A"); R("Background 0", "#0A1711");
        R("Background -100", "#1A4632"); R("Background -200", "#22573E");
        R("Foreground 100", "#E8F1EB"); R("Foreground 50", "#8FAA9B"); R("Foreground 25", "#5E7A6B");
        R("Edit Background 0", "#123524"); R("Edit Background -50", "#0F2C1F"); R("Edit Background -100", "#1A4632");
        R("Edit Background -200", "#22573E"); R("Edit Background -300", "#1E4E37");
        R("Edit Foreground 100", "#E8F1EB"); R("Edit Foreground 50", "#8FAA9B"); R("Edit Foreground 25", "#5E7A6B");
        R("Line 100", "#3A7A5A"); R("Line 50", "#22573E"); R("Line 25", "#1A4632");
        R("Primary Background 100", "#F0C978"); R("Primary Background 0", "#D9A94E");
        R("Primary Background -100", "#C99A40"); R("Primary Background -200", "#B88A33");
        R("Primary Foreground 100", "#1A1205"); R("Primary Foreground 25", "#8A6A2A");
        R("Secondary Background 0", "#0A1711"); R("Secondary Background -100", "#1A4632"); R("Secondary Background -200", "#22573E");
        R("Secondary Foreground 100", "#E8F1EB"); R("Secondary Foreground 25", "#5E7A6B");
        R("Green", "#4CC38A"); R("Yellow", "#D9A94E"); R("Red", "#E5735F");
        R("White", "#123524"); R("Black", "#E8F1EB"); R("Gray", "#5E7A6B");
    }

    /// <summary>Altın birincil düğme ya da çerçeveli ikincil düğme.</summary>
    public static void Dugme(SimpleButton b, bool birincil)
    {
        b.Font = Kalin(10.5f);
        b.Cursor = Cursors.Hand;
        b.Appearance.Options.UseFont = true;
        if (birincil)
        {
            b.Appearance.BackColor = Altin;
            b.Appearance.ForeColor = AltinKoyu;
            b.AppearanceHovered.BackColor = ColorTranslator.FromHtml("#F0C978");
            b.AppearancePressed.BackColor = ColorTranslator.FromHtml("#B88A33");
            b.Appearance.Options.UseBackColor = b.Appearance.Options.UseForeColor = true;
            b.AppearanceHovered.Options.UseBackColor = b.AppearancePressed.Options.UseBackColor = true;
        }
    }

    public static void Kutu(TextEdit t, string ipucu)
    {
        t.Properties.NullValuePrompt = ipucu;
        t.Font = Govde(11f);
        t.Properties.Appearance.Font = Govde(11f);
        t.Properties.Appearance.Options.UseFont = true;
        t.Properties.AutoHeight = false;
        t.Height = 38;
    }

    public static LabelControl Etiket(string metin, Font font, Color renk) => new()
    {
        Text = metin,
        Font = font,
        ForeColor = renk,
        Appearance = { Font = font, ForeColor = renk, Options = { UseFont = true, UseForeColor = true } },
        AutoSizeMode = LabelAutoSizeMode.Horizontal,
        BackColor = Color.Transparent,
    };
}
