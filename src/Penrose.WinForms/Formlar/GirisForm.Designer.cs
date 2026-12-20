namespace Penrose.WinForms.Formlar
{
    partial class GirisForm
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
            this._marka = new Penrose.WinForms.Formlar.MarkaPaneli();
            this._sag = new DevExpress.XtraEditors.PanelControl();
            this._baslik = new DevExpress.XtraEditors.LabelControl();
            this._altBaslik = new DevExpress.XtraEditors.LabelControl();
            this._eposta = new DevExpress.XtraEditors.TextEdit();
            this._sifre = new DevExpress.XtraEditors.TextEdit();
            this._hatirla = new DevExpress.XtraEditors.CheckEdit();
            this._giris = new DevExpress.XtraEditors.SimpleButton();
            this._hata = new DevExpress.XtraEditors.LabelControl();
            this._kayit = new DevExpress.XtraEditors.HyperlinkLabelControl();
            ((System.ComponentModel.ISupportInitialize)(this._sag)).BeginInit();
            this._sag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._eposta.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._sifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._hatirla.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // _marka
            // 
            this._marka.Dock = System.Windows.Forms.DockStyle.Left;
            this._marka.Location = new System.Drawing.Point(0, 0);
            this._marka.Size = new System.Drawing.Size(460, 600);
            this._marka.Name = "_marka";
            // 
            // _sag
            // 
            this._sag.Appearance.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this._sag.Appearance.Options.UseBackColor = true;
            this._sag.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._sag.Controls.Add(this._baslik);
            this._sag.Controls.Add(this._altBaslik);
            this._sag.Controls.Add(this._eposta);
            this._sag.Controls.Add(this._sifre);
            this._sag.Controls.Add(this._hatirla);
            this._sag.Controls.Add(this._giris);
            this._sag.Controls.Add(this._hata);
            this._sag.Controls.Add(this._kayit);
            this._sag.Dock = System.Windows.Forms.DockStyle.Fill;
            this._sag.Location = new System.Drawing.Point(460, 0);
            this._sag.Size = new System.Drawing.Size(500, 600);
            this._sag.Name = "_sag";
            // 
            // _baslik
            // 
            this._baslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this._baslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._baslik.Appearance.Options.UseFont = true;
            this._baslik.Appearance.Options.UseForeColor = true;
            this._baslik.Location = new System.Drawing.Point(60, 110);
            this._baslik.Text = "Tekrar hoş geldin";
            this._baslik.Name = "_baslik";
            // 
            // _altBaslik
            // 
            this._altBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._altBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._altBaslik.Appearance.Options.UseFont = true;
            this._altBaslik.Appearance.Options.UseForeColor = true;
            this._altBaslik.Location = new System.Drawing.Point(60, 154);
            this._altBaslik.Text = "Takip listen seni bekliyor.";
            this._altBaslik.Name = "_altBaslik";
            // 
            // _eposta
            // 
            this._eposta.Location = new System.Drawing.Point(60, 200);
            this._eposta.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._eposta.Properties.Appearance.Options.UseFont = true;
            this._eposta.Properties.AutoHeight = false;
            this._eposta.Properties.NullValuePrompt = "E-posta";
            this._eposta.Size = new System.Drawing.Size(380, 38);
            this._eposta.Name = "_eposta";
            this._eposta.TabIndex = 0;
            // 
            // _sifre
            // 
            this._sifre.Location = new System.Drawing.Point(60, 252);
            this._sifre.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._sifre.Properties.Appearance.Options.UseFont = true;
            this._sifre.Properties.AutoHeight = false;
            this._sifre.Properties.NullValuePrompt = "Şifre";
            this._sifre.Properties.UseSystemPasswordChar = true;
            this._sifre.Size = new System.Drawing.Size(380, 38);
            this._sifre.Name = "_sifre";
            this._sifre.TabIndex = 1;
            // 
            // _hatirla
            // 
            this._hatirla.EditValue = true;
            this._hatirla.Location = new System.Drawing.Point(60, 302);
            this._hatirla.Properties.Caption = "Beni hatırla";
            this._hatirla.Size = new System.Drawing.Size(200, 24);
            this._hatirla.Name = "_hatirla";
            this._hatirla.TabIndex = 2;
            // 
            // _giris
            // 
            this._giris.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._giris.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._giris.Appearance.ForeColor = System.Drawing.Color.FromArgb(26, 18, 5);
            this._giris.Appearance.Options.UseBackColor = true;
            this._giris.Appearance.Options.UseFont = true;
            this._giris.Appearance.Options.UseForeColor = true;
            this._giris.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(240, 201, 120);
            this._giris.AppearanceHovered.Options.UseBackColor = true;
            this._giris.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(184, 138, 51);
            this._giris.AppearancePressed.Options.UseBackColor = true;
            this._giris.Cursor = System.Windows.Forms.Cursors.Hand;
            this._giris.Location = new System.Drawing.Point(60, 342);
            this._giris.Size = new System.Drawing.Size(380, 42);
            this._giris.Text = "Giriş Yap";
            this._giris.Name = "_giris";
            this._giris.TabIndex = 3;
            // 
            // _hata
            // 
            this._hata.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this._hata.Appearance.ForeColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._hata.Appearance.Options.UseFont = true;
            this._hata.Appearance.Options.UseForeColor = true;
            this._hata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this._hata.Location = new System.Drawing.Point(60, 398);
            this._hata.Size = new System.Drawing.Size(380, 0);
            this._hata.Name = "_hata";
            // 
            // _kayit
            // 
            this._kayit.Cursor = System.Windows.Forms.Cursors.Hand;
            this._kayit.Location = new System.Drawing.Point(60, 448);
            this._kayit.Text = "Hesabın yok mu? <href>Kayıt ol</href>";
            this._kayit.Name = "_kayit";
            // 
            // GirisForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Text = "Penrose — Giriş";
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this._sag);
            this.Controls.Add(this._marka);
            this.Name = "GirisForm";
            ((System.ComponentModel.ISupportInitialize)(this._sag)).EndInit();
            this._sag.ResumeLayout(false);
            this._sag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._eposta.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._sifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._hatirla.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Penrose.WinForms.Formlar.MarkaPaneli _marka;
        private DevExpress.XtraEditors.PanelControl _sag;
        private DevExpress.XtraEditors.LabelControl _baslik;
        private DevExpress.XtraEditors.LabelControl _altBaslik;
        private DevExpress.XtraEditors.TextEdit _eposta;
        private DevExpress.XtraEditors.TextEdit _sifre;
        private DevExpress.XtraEditors.CheckEdit _hatirla;
        private DevExpress.XtraEditors.SimpleButton _giris;
        private DevExpress.XtraEditors.LabelControl _hata;
        private DevExpress.XtraEditors.HyperlinkLabelControl _kayit;
    }
}
