namespace Penrose.WinForms.Formlar
{
    partial class AcilisEkrani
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
            this._logo = new DevExpress.XtraEditors.LabelControl();
            this._ad = new DevExpress.XtraEditors.LabelControl();
            this._durum = new DevExpress.XtraEditors.LabelControl();
            this._cizgi = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this._cizgi)).BeginInit();
            this.SuspendLayout();
            // 
            // _logo
            // 
            this._logo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._logo.ImageOptions.Alignment = System.Drawing.ContentAlignment.MiddleCenter;
            this._logo.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Logo;
            this._logo.ImageOptions.SvgImageSize = new System.Drawing.Size(96, 96);
            this._logo.Location = new System.Drawing.Point(40, 70);
            this._logo.Size = new System.Drawing.Size(96, 96);
            this._logo.Name = "_logo";
            // 
            // _ad
            // 
            this._ad.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 30F, System.Drawing.FontStyle.Bold);
            this._ad.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._ad.Appearance.Options.UseFont = true;
            this._ad.Appearance.Options.UseForeColor = true;
            this._ad.Location = new System.Drawing.Point(154, 78);
            this._ad.Text = "Penrose";
            this._ad.Name = "_ad";
            // 
            // _durum
            // 
            this._durum.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._durum.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._durum.Appearance.Options.UseFont = true;
            this._durum.Appearance.Options.UseForeColor = true;
            this._durum.Location = new System.Drawing.Point(158, 134);
            this._durum.Text = "Yükleniyor…";
            this._durum.Name = "_durum";
            // 
            // _cizgi
            // 
            this._cizgi.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._cizgi.Appearance.Options.UseBackColor = true;
            this._cizgi.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._cizgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._cizgi.Location = new System.Drawing.Point(0, 256);
            this._cizgi.Size = new System.Drawing.Size(440, 4);
            this._cizgi.Name = "_cizgi";
            // 
            // AcilisEkrani
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(440, 260);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Controls.Add(this._logo);
            this.Controls.Add(this._ad);
            this.Controls.Add(this._durum);
            this.Controls.Add(this._cizgi);
            this.Name = "AcilisEkrani";
            ((System.ComponentModel.ISupportInitialize)(this._cizgi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl _logo;
        private DevExpress.XtraEditors.LabelControl _ad;
        private DevExpress.XtraEditors.LabelControl _durum;
        private DevExpress.XtraEditors.PanelControl _cizgi;
    }
}
