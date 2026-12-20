namespace Penrose.WinForms.Formlar
{
    partial class KayitForm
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
            this._baslik = new DevExpress.XtraEditors.LabelControl();
            this._altBaslik = new DevExpress.XtraEditors.LabelControl();
            this._ad = new DevExpress.XtraEditors.TextEdit();
            this._eposta = new DevExpress.XtraEditors.TextEdit();
            this._sifre = new DevExpress.XtraEditors.TextEdit();
            this._tekrar = new DevExpress.XtraEditors.TextEdit();
            this._kayit = new DevExpress.XtraEditors.SimpleButton();
            this._hata = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this._ad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._eposta.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._sifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._tekrar.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // _baslik
            // 
            this._baslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this._baslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._baslik.Appearance.Options.UseFont = true;
            this._baslik.Appearance.Options.UseForeColor = true;
            this._baslik.Location = new System.Drawing.Point(60, 40);
            this._baslik.Text = "Penrose'a katıl";
            this._baslik.Name = "_baslik";
            // 
            // _altBaslik
            // 
            this._altBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._altBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._altBaslik.Appearance.Options.UseFont = true;
            this._altBaslik.Appearance.Options.UseForeColor = true;
            this._altBaslik.Location = new System.Drawing.Point(60, 84);
            this._altBaslik.Text = "Listelerin her bilgisayarda seninle.";
            this._altBaslik.Name = "_altBaslik";
            // 
            // _ad
            // 
            this._ad.Location = new System.Drawing.Point(60, 134);
            this._ad.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._ad.Properties.Appearance.Options.UseFont = true;
            this._ad.Properties.AutoHeight = false;
            this._ad.Properties.NullValuePrompt = "Görünen ad";
            this._ad.Size = new System.Drawing.Size(380, 38);
            this._ad.Name = "_ad";
            this._ad.TabIndex = 0;
            // 
            // _eposta
            // 
            this._eposta.Location = new System.Drawing.Point(60, 186);
            this._eposta.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._eposta.Properties.Appearance.Options.UseFont = true;
            this._eposta.Properties.AutoHeight = false;
            this._eposta.Properties.NullValuePrompt = "E-posta";
            this._eposta.Size = new System.Drawing.Size(380, 38);
            this._eposta.Name = "_eposta";
            this._eposta.TabIndex = 1;
            // 
            // _sifre
            // 
            this._sifre.Location = new System.Drawing.Point(60, 238);
            this._sifre.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._sifre.Properties.Appearance.Options.UseFont = true;
            this._sifre.Properties.AutoHeight = false;
            this._sifre.Properties.NullValuePrompt = "Şifre (en az 6 karakter)";
            this._sifre.Properties.UseSystemPasswordChar = true;
            this._sifre.Size = new System.Drawing.Size(380, 38);
            this._sifre.Name = "_sifre";
            this._sifre.TabIndex = 2;
            // 
            // _tekrar
            // 
            this._tekrar.Location = new System.Drawing.Point(60, 290);
            this._tekrar.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._tekrar.Properties.Appearance.Options.UseFont = true;
            this._tekrar.Properties.AutoHeight = false;
            this._tekrar.Properties.NullValuePrompt = "Şifre tekrar";
            this._tekrar.Properties.UseSystemPasswordChar = true;
            this._tekrar.Size = new System.Drawing.Size(380, 38);
            this._tekrar.Name = "_tekrar";
            this._tekrar.TabIndex = 3;
            // 
            // _kayit
            // 
            this._kayit.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._kayit.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._kayit.Appearance.ForeColor = System.Drawing.Color.FromArgb(26, 18, 5);
            this._kayit.Appearance.Options.UseBackColor = true;
            this._kayit.Appearance.Options.UseFont = true;
            this._kayit.Appearance.Options.UseForeColor = true;
            this._kayit.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(240, 201, 120);
            this._kayit.AppearanceHovered.Options.UseBackColor = true;
            this._kayit.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(184, 138, 51);
            this._kayit.AppearancePressed.Options.UseBackColor = true;
            this._kayit.Cursor = System.Windows.Forms.Cursors.Hand;
            this._kayit.Location = new System.Drawing.Point(60, 350);
            this._kayit.Size = new System.Drawing.Size(380, 42);
            this._kayit.Text = "Hesap Oluştur";
            this._kayit.Name = "_kayit";
            this._kayit.TabIndex = 4;
            // 
            // _hata
            // 
            this._hata.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this._hata.Appearance.ForeColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._hata.Appearance.Options.UseFont = true;
            this._hata.Appearance.Options.UseForeColor = true;
            this._hata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this._hata.Location = new System.Drawing.Point(60, 406);
            this._hata.Size = new System.Drawing.Size(380, 0);
            this._hata.Name = "_hata";
            // 
            // KayitForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this.Appearance.Options.UseBackColor = true;
            this.Text = "Penrose — Kayıt Ol";
            this.ClientSize = new System.Drawing.Size(500, 560);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Controls.Add(this._baslik);
            this.Controls.Add(this._altBaslik);
            this.Controls.Add(this._ad);
            this.Controls.Add(this._eposta);
            this.Controls.Add(this._sifre);
            this.Controls.Add(this._tekrar);
            this.Controls.Add(this._kayit);
            this.Controls.Add(this._hata);
            this.Name = "KayitForm";
            ((System.ComponentModel.ISupportInitialize)(this._ad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._eposta.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._sifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._tekrar.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl _baslik;
        private DevExpress.XtraEditors.LabelControl _altBaslik;
        private DevExpress.XtraEditors.TextEdit _ad;
        private DevExpress.XtraEditors.TextEdit _eposta;
        private DevExpress.XtraEditors.TextEdit _sifre;
        private DevExpress.XtraEditors.TextEdit _tekrar;
        private DevExpress.XtraEditors.SimpleButton _kayit;
        private DevExpress.XtraEditors.LabelControl _hata;
    }
}
