namespace Penrose.WinForms.Formlar
{
    partial class AnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._uyari = new DevExpress.XtraBars.Alerter.AlertControl(this.components);
            this._kap = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this._cerceve = new DevExpress.XtraBars.Navigation.NavigationFrame();
            this._ust = new DevExpress.XtraEditors.PanelControl();
            this._geri = new DevExpress.XtraEditors.SimpleButton();
            this._baslik = new DevExpress.XtraEditors.LabelControl();
            this._arama = new DevExpress.XtraEditors.ButtonEdit();
            this._menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            this._ogeLogo = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeAnaSayfa = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeTakip = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeSeninIcin = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeKesfet = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeListeler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeTakvim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ogeProfil = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._ayrac = new DevExpress.XtraBars.Navigation.AccordionControlSeparator();
            this._ogeCikis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this._cubuk = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this._kap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._cerceve)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._ust)).BeginInit();
            this._ust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._arama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._menu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._cubuk)).BeginInit();
            this.SuspendLayout();
            // 
            // _uyari
            // 
            this._uyari.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._uyari.AppearanceCaption.Options.UseFont = true;
            this._uyari.AppearanceText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._uyari.AppearanceText.Options.UseFont = true;
            this._uyari.AutoFormDelay = 8000;
            this._uyari.FormMaxCount = 6;
            this._uyari.FormShowingEffect = DevExpress.XtraBars.Alerter.AlertFormShowingEffect.SlideHorizontal;
            // 
            // _kap
            // 
            this._kap.Controls.Add(this._cerceve);
            this._kap.Controls.Add(this._ust);
            this._kap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kap.Location = new System.Drawing.Point(240, 31);
            this._kap.Size = new System.Drawing.Size(1160, 849);
            this._kap.Name = "_kap";
            // 
            // _cerceve
            // 
            this._cerceve.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.False;
            this._cerceve.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cerceve.Location = new System.Drawing.Point(0, 64);
            this._cerceve.Size = new System.Drawing.Size(1160, 785);
            this._cerceve.Name = "_cerceve";
            // 
            // _ust
            // 
            this._ust.Appearance.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this._ust.Appearance.Options.UseBackColor = true;
            this._ust.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._ust.Controls.Add(this._geri);
            this._ust.Controls.Add(this._baslik);
            this._ust.Controls.Add(this._arama);
            this._ust.Dock = System.Windows.Forms.DockStyle.Top;
            this._ust.Location = new System.Drawing.Point(0, 0);
            this._ust.Size = new System.Drawing.Size(1160, 64);
            this._ust.Name = "_ust";
            // 
            // _geri
            // 
            this._geri.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Geri;
            this._geri.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this._geri.Location = new System.Drawing.Point(18, 14);
            this._geri.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this._geri.Size = new System.Drawing.Size(36, 36);
            this._geri.ToolTip = "Geri (Alt+←)";
            this._geri.Name = "_geri";
            this._geri.TabIndex = 0;
            // 
            // _baslik
            // 
            this._baslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this._baslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._baslik.Appearance.Options.UseFont = true;
            this._baslik.Appearance.Options.UseForeColor = true;
            this._baslik.Location = new System.Drawing.Point(64, 18);
            this._baslik.Text = "Ana Sayfa";
            this._baslik.Name = "_baslik";
            // 
            // _arama
            // 
            this._arama.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._arama.Location = new System.Drawing.Point(792, 13);
            this._arama.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._arama.Properties.Appearance.Options.UseFont = true;
            this._arama.Properties.AutoHeight = false;
            this._arama.Properties.NullValuePrompt = "Film ya da dizi ara…";
            this._arama.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Search) });
            this._arama.Size = new System.Drawing.Size(340, 38);
            this._arama.Name = "_arama";
            this._arama.TabIndex = 1;
            // 
            // _menu
            // 
            this._menu.Appearance.AccordionControl.BackColor = System.Drawing.Color.FromArgb(18, 53, 36);
            this._menu.Appearance.AccordionControl.Options.UseBackColor = true;
            this._menu.Appearance.Item.Hovered.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._menu.Appearance.Item.Hovered.Options.UseForeColor = true;
            this._menu.Appearance.Item.Normal.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._menu.Appearance.Item.Normal.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._menu.Appearance.Item.Normal.Options.UseFont = true;
            this._menu.Appearance.Item.Normal.Options.UseForeColor = true;
            this._menu.Appearance.Item.Pressed.ForeColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._menu.Appearance.Item.Pressed.Options.UseForeColor = true;
            this._menu.Dock = System.Windows.Forms.DockStyle.Left;
            this._menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { this._ogeLogo, this._ogeAnaSayfa, this._ogeTakip, this._ogeSeninIcin, this._ogeKesfet, this._ogeListeler, this._ogeTakvim, this._ogeProfil, this._ayrac, this._ogeCikis });
            this._menu.Location = new System.Drawing.Point(0, 31);
            this._menu.OptionsHamburgerMenu.DisplayMode = DevExpress.XtraBars.Navigation.AccordionControlDisplayMode.Inline;
            this._menu.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.True;
            this._menu.Size = new System.Drawing.Size(240, 849);
            this._menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            this._menu.Name = "_menu";
            // 
            // _ogeLogo
            // 
            this._ogeLogo.Height = 64;
            this._ogeLogo.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Logo;
            this._ogeLogo.ImageOptions.SvgImageSize = new System.Drawing.Size(30, 30);
            this._ogeLogo.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this._ogeLogo.Appearance.Normal.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._ogeLogo.Appearance.Normal.Options.UseFont = true;
            this._ogeLogo.Appearance.Normal.Options.UseForeColor = true;
            this._ogeLogo.Appearance.Hovered.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this._ogeLogo.Appearance.Hovered.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._ogeLogo.Appearance.Hovered.Options.UseFont = true;
            this._ogeLogo.Appearance.Hovered.Options.UseForeColor = true;
            this._ogeLogo.Appearance.Pressed.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this._ogeLogo.Appearance.Pressed.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._ogeLogo.Appearance.Pressed.Options.UseFont = true;
            this._ogeLogo.Appearance.Pressed.Options.UseForeColor = true;
            this._ogeLogo.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeLogo.Tag = "AnaSayfa";
            this._ogeLogo.Text = "Penrose";
            this._ogeLogo.Name = "_ogeLogo";
            // 
            // _ogeAnaSayfa
            // 
            this._ogeAnaSayfa.Height = 46;
            this._ogeAnaSayfa.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.AnaSayfa;
            this._ogeAnaSayfa.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeAnaSayfa.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeAnaSayfa.Tag = "AnaSayfa";
            this._ogeAnaSayfa.Text = "Ana Sayfa";
            this._ogeAnaSayfa.Name = "_ogeAnaSayfa";
            // 
            // _ogeTakip
            // 
            this._ogeTakip.Height = 46;
            this._ogeTakip.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Takip;
            this._ogeTakip.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeTakip.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeTakip.Tag = "Takip";
            this._ogeTakip.Text = "Takip Ettiklerim";
            this._ogeTakip.Name = "_ogeTakip";
            // 
            // _ogeSeninIcin
            // 
            this._ogeSeninIcin.Height = 46;
            this._ogeSeninIcin.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.SeninIcin;
            this._ogeSeninIcin.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeSeninIcin.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeSeninIcin.Tag = "SeninIcin";
            this._ogeSeninIcin.Text = "Senin İçin";
            this._ogeSeninIcin.Name = "_ogeSeninIcin";
            // 
            // _ogeKesfet
            // 
            this._ogeKesfet.Height = 46;
            this._ogeKesfet.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Kesfet;
            this._ogeKesfet.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeKesfet.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeKesfet.Tag = "Kesfet";
            this._ogeKesfet.Text = "Keşfet";
            this._ogeKesfet.Name = "_ogeKesfet";
            // 
            // _ogeListeler
            // 
            this._ogeListeler.Height = 46;
            this._ogeListeler.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Listeler;
            this._ogeListeler.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeListeler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeListeler.Tag = "Listeler";
            this._ogeListeler.Text = "Listelerim";
            this._ogeListeler.Name = "_ogeListeler";
            // 
            // _ogeTakvim
            // 
            this._ogeTakvim.Height = 46;
            this._ogeTakvim.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Takvim;
            this._ogeTakvim.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeTakvim.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeTakvim.Tag = "Takvim";
            this._ogeTakvim.Text = "Takvim";
            this._ogeTakvim.Name = "_ogeTakvim";
            // 
            // _ogeProfil
            // 
            this._ogeProfil.Height = 46;
            this._ogeProfil.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Profil;
            this._ogeProfil.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeProfil.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeProfil.Tag = "Profil";
            this._ogeProfil.Text = "Profil";
            this._ogeProfil.Name = "_ogeProfil";
            // 
            // _ayrac
            // 
            this._ayrac.Name = "_ayrac";
            // 
            // _ogeCikis
            // 
            this._ogeCikis.Height = 46;
            this._ogeCikis.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Cikis;
            this._ogeCikis.ImageOptions.SvgImageSize = new System.Drawing.Size(22, 22);
            this._ogeCikis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this._ogeCikis.Text = "Çıkış Yap";
            this._ogeCikis.Name = "_ogeCikis";
            // 
            // _cubuk
            // 
            this._cubuk.FluentDesignForm = this;
            this._cubuk.Location = new System.Drawing.Point(0, 0);
            this._cubuk.Size = new System.Drawing.Size(1400, 31);
            this._cubuk.TabStop = false;
            this._cubuk.Name = "_cubuk";
            // 
            // AnaForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Text = "Penrose";
            this.ClientSize = new System.Drawing.Size(1400, 880);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.ControlContainer = this._kap;
            this.NavigationControl = this._menu;
            this.FluentDesignFormControl = this._cubuk;
            this.Controls.Add(this._kap);
            this.Controls.Add(this._menu);
            this.Controls.Add(this._cubuk);
            this.Name = "AnaForm";
            this._kap.ResumeLayout(false);
            this._kap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._cerceve)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._ust)).EndInit();
            this._ust.ResumeLayout(false);
            this._ust.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._arama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._menu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._cubuk)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Alerter.AlertControl _uyari;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer _kap;
        private DevExpress.XtraBars.Navigation.NavigationFrame _cerceve;
        private DevExpress.XtraEditors.PanelControl _ust;
        private DevExpress.XtraEditors.SimpleButton _geri;
        private DevExpress.XtraEditors.LabelControl _baslik;
        private DevExpress.XtraEditors.ButtonEdit _arama;
        private DevExpress.XtraBars.Navigation.AccordionControl _menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeLogo;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeAnaSayfa;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeTakip;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeSeninIcin;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeKesfet;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeListeler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeTakvim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeProfil;
        private DevExpress.XtraBars.Navigation.AccordionControlSeparator _ayrac;
        private DevExpress.XtraBars.Navigation.AccordionControlElement _ogeCikis;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl _cubuk;
    }
}
