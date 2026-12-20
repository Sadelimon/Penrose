namespace Penrose.WinForms.Sayfalar
{
    partial class SeninIcinSayfasi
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
            this._ust = new DevExpress.XtraEditors.PanelControl();
            this._aciklama = new DevExpress.XtraEditors.LabelControl();
            this._tip = new DevExpress.XtraEditors.RadioGroup();
            this._yenile = new DevExpress.XtraEditors.SimpleButton();
            this._bos = new Penrose.WinForms.Kontroller.BosDurum();
            this._izgara = new Penrose.WinForms.Kontroller.PosterIzgarasi();
            ((System.ComponentModel.ISupportInitialize)(this._ust)).BeginInit();
            this._ust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._tip.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // _ust
            // 
            this._ust.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._ust.Controls.Add(this._aciklama);
            this._ust.Controls.Add(this._tip);
            this._ust.Controls.Add(this._yenile);
            this._ust.Dock = System.Windows.Forms.DockStyle.Top;
            this._ust.Location = new System.Drawing.Point(28, 18);
            this._ust.Size = new System.Drawing.Size(1104, 58);
            this._ust.Name = "_ust";
            // 
            // _aciklama
            // 
            this._aciklama.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._aciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._aciklama.Appearance.Options.UseFont = true;
            this._aciklama.Appearance.Options.UseForeColor = true;
            this._aciklama.Location = new System.Drawing.Point(2, 12);
            this._aciklama.Text = "Puanların, favorilerin ve izlediklerine göre seçildi.";
            this._aciklama.Name = "_aciklama";
            // 
            // _tip
            // 
            this._tip.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._tip.Location = new System.Drawing.Point(724, 6);
            this._tip.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._tip.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._tip.Properties.Appearance.Options.UseFont = true;
            this._tip.Properties.Columns = 3;
            this._tip.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Hepsi"), new DevExpress.XtraEditors.Controls.RadioGroupItem(Penrose.Core.Models.MedyaTipi.Film, "Film"), new DevExpress.XtraEditors.Controls.RadioGroupItem(Penrose.Core.Models.MedyaTipi.Dizi, "Dizi") });
            this._tip.Size = new System.Drawing.Size(250, 36);
            this._tip.Name = "_tip";
            this._tip.TabIndex = 0;
            // 
            // _yenile
            // 
            this._yenile.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._yenile.Appearance.Options.UseFont = true;
            this._yenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this._yenile.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._yenile.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Yenile;
            this._yenile.ImageOptions.SvgImageSize = new System.Drawing.Size(16, 16);
            this._yenile.Location = new System.Drawing.Point(990, 6);
            this._yenile.Size = new System.Drawing.Size(110, 36);
            this._yenile.Text = "Yenile";
            this._yenile.Name = "_yenile";
            this._yenile.TabIndex = 1;
            // 
            // _bos
            // 
            this._bos.Dock = System.Windows.Forms.DockStyle.Top;
            this._bos.Location = new System.Drawing.Point(28, 76);
            this._bos.Size = new System.Drawing.Size(1104, 160);
            this._bos.Name = "_bos";
            // 
            // _izgara
            // 
            this._izgara.Dock = System.Windows.Forms.DockStyle.Fill;
            this._izgara.Location = new System.Drawing.Point(28, 236);
            this._izgara.Size = new System.Drawing.Size(1104, 568);
            this._izgara.Name = "_izgara";
            // 
            // SeninIcinSayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._izgara);
            this.Controls.Add(this._bos);
            this.Controls.Add(this._ust);
            this.Name = "SeninIcinSayfasi";
            ((System.ComponentModel.ISupportInitialize)(this._ust)).EndInit();
            this._ust.ResumeLayout(false);
            this._ust.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._tip.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl _ust;
        private DevExpress.XtraEditors.LabelControl _aciklama;
        private DevExpress.XtraEditors.RadioGroup _tip;
        private DevExpress.XtraEditors.SimpleButton _yenile;
        private Penrose.WinForms.Kontroller.BosDurum _bos;
        private Penrose.WinForms.Kontroller.PosterIzgarasi _izgara;
    }
}
