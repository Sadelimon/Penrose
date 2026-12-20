namespace Penrose.WinForms.Sayfalar
{
    partial class KesfetSayfasi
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
            this._gecikme = new System.Windows.Forms.Timer(this.components);
            this._cubuk = new System.Windows.Forms.FlowLayoutPanel();
            this._sorgu = new DevExpress.XtraEditors.TextEdit();
            this._tip = new DevExpress.XtraEditors.RadioGroup();
            this._turler = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this._yil = new DevExpress.XtraEditors.SpinEdit();
            this._temizle = new DevExpress.XtraEditors.SimpleButton();
            this._ozet = new DevExpress.XtraEditors.LabelControl();
            this._bos = new Penrose.WinForms.Kontroller.BosDurum();
            this._izgara = new Penrose.WinForms.Kontroller.PosterIzgarasi();
            this._cubuk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._sorgu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._tip.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._turler.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._yil.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // _gecikme
            // 
            this._gecikme.Interval = 400;
            // 
            // _cubuk
            // 
            this._cubuk.BackColor = System.Drawing.Color.Transparent;
            this._cubuk.Controls.Add(this._sorgu);
            this._cubuk.Controls.Add(this._tip);
            this._cubuk.Controls.Add(this._turler);
            this._cubuk.Controls.Add(this._yil);
            this._cubuk.Controls.Add(this._temizle);
            this._cubuk.Dock = System.Windows.Forms.DockStyle.Top;
            this._cubuk.Location = new System.Drawing.Point(28, 18);
            this._cubuk.Size = new System.Drawing.Size(1104, 50);
            this._cubuk.WrapContents = false;
            this._cubuk.Name = "_cubuk";
            // 
            // _sorgu
            // 
            this._sorgu.Location = new System.Drawing.Point(0, 0);
            this._sorgu.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this._sorgu.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._sorgu.Properties.Appearance.Options.UseFont = true;
            this._sorgu.Properties.AutoHeight = false;
            this._sorgu.Properties.NullValuePrompt = "Başlık ara…";
            this._sorgu.Size = new System.Drawing.Size(300, 38);
            this._sorgu.Name = "_sorgu";
            this._sorgu.TabIndex = 0;
            // 
            // _tip
            // 
            this._tip.Location = new System.Drawing.Point(312, 0);
            this._tip.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this._tip.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._tip.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._tip.Properties.Appearance.Options.UseFont = true;
            this._tip.Properties.Columns = 3;
            this._tip.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "Hepsi"), new DevExpress.XtraEditors.Controls.RadioGroupItem(Penrose.Core.Models.MedyaTipi.Film, "Film"), new DevExpress.XtraEditors.Controls.RadioGroupItem(Penrose.Core.Models.MedyaTipi.Dizi, "Dizi") });
            this._tip.Size = new System.Drawing.Size(250, 38);
            this._tip.Name = "_tip";
            this._tip.TabIndex = 1;
            // 
            // _turler
            // 
            this._turler.Location = new System.Drawing.Point(574, 0);
            this._turler.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this._turler.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._turler.Properties.Appearance.Options.UseFont = true;
            this._turler.Properties.AutoHeight = false;
            this._turler.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this._turler.Properties.NullText = "Tüm türler";
            this._turler.Properties.NullValuePrompt = "Tüm türler";
            this._turler.Properties.SeparatorChar = ',';
            this._turler.Size = new System.Drawing.Size(230, 38);
            this._turler.Name = "_turler";
            this._turler.TabIndex = 2;
            // 
            // _yil
            // 
            this._yil.EditValue = null;
            this._yil.Location = new System.Drawing.Point(816, 0);
            this._yil.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this._yil.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._yil.Properties.Appearance.Options.UseFont = true;
            this._yil.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this._yil.Properties.AutoHeight = false;
            this._yil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this._yil.Properties.IsFloatValue = false;
            this._yil.Properties.MaxValue = new decimal(new int[] { 2100, 0, 0, 0 });
            this._yil.Properties.MinValue = new decimal(new int[] { 1900, 0, 0, 0 });
            this._yil.Properties.NullValuePrompt = "Yıl";
            this._yil.Size = new System.Drawing.Size(110, 38);
            this._yil.Name = "_yil";
            this._yil.TabIndex = 3;
            // 
            // _temizle
            // 
            this._temizle.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._temizle.Appearance.Options.UseFont = true;
            this._temizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this._temizle.Location = new System.Drawing.Point(938, 0);
            this._temizle.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this._temizle.Size = new System.Drawing.Size(90, 38);
            this._temizle.Text = "Temizle";
            this._temizle.Name = "_temizle";
            this._temizle.TabIndex = 4;
            // 
            // _ozet
            // 
            this._ozet.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this._ozet.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._ozet.Appearance.Options.UseFont = true;
            this._ozet.Appearance.Options.UseForeColor = true;
            this._ozet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this._ozet.Dock = System.Windows.Forms.DockStyle.Top;
            this._ozet.Location = new System.Drawing.Point(28, 68);
            this._ozet.Size = new System.Drawing.Size(1104, 40);
            this._ozet.Text = "Bu hafta trend olanlar";
            this._ozet.Name = "_ozet";
            // 
            // _bos
            // 
            this._bos.Dock = System.Windows.Forms.DockStyle.Top;
            this._bos.Location = new System.Drawing.Point(28, 108);
            this._bos.Size = new System.Drawing.Size(1104, 160);
            this._bos.Name = "_bos";
            // 
            // _izgara
            // 
            this._izgara.Dock = System.Windows.Forms.DockStyle.Fill;
            this._izgara.Location = new System.Drawing.Point(28, 268);
            this._izgara.Size = new System.Drawing.Size(1104, 536);
            this._izgara.Name = "_izgara";
            // 
            // KesfetSayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._izgara);
            this.Controls.Add(this._bos);
            this.Controls.Add(this._ozet);
            this.Controls.Add(this._cubuk);
            this.Name = "KesfetSayfasi";
            this._cubuk.ResumeLayout(false);
            this._cubuk.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._sorgu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._tip.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._turler.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._yil.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer _gecikme;
        private System.Windows.Forms.FlowLayoutPanel _cubuk;
        private DevExpress.XtraEditors.TextEdit _sorgu;
        private DevExpress.XtraEditors.RadioGroup _tip;
        private DevExpress.XtraEditors.CheckedComboBoxEdit _turler;
        private DevExpress.XtraEditors.SpinEdit _yil;
        private DevExpress.XtraEditors.SimpleButton _temizle;
        private DevExpress.XtraEditors.LabelControl _ozet;
        private Penrose.WinForms.Kontroller.BosDurum _bos;
        private Penrose.WinForms.Kontroller.PosterIzgarasi _izgara;
    }
}
