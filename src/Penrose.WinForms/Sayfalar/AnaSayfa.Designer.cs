namespace Penrose.WinForms.Sayfalar
{
    partial class AnaSayfa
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
            this._kaydirma = new DevExpress.XtraEditors.XtraScrollableControl();
            this._yigin = new System.Windows.Forms.TableLayoutPanel();
            this._vitrin = new Penrose.WinForms.Kontroller.VitrinKontrolu();
            this._devamBaslik = new DevExpress.XtraEditors.LabelControl();
            this._devamAkis = new System.Windows.Forms.FlowLayoutPanel();
            this._devamBos = new Penrose.WinForms.Kontroller.BosDurum();
            this._seninIcin = new Penrose.WinForms.Kontroller.PosterSirasi();
            this._haftaBaslik = new DevExpress.XtraEditors.LabelControl();
            this._haftaAkis = new System.Windows.Forms.FlowLayoutPanel();
            this._haftaBos = new DevExpress.XtraEditors.LabelControl();
            this._kaydirma.SuspendLayout();
            this._yigin.SuspendLayout();
            this.SuspendLayout();
            // 
            // _kaydirma
            // 
            this._kaydirma.Controls.Add(this._yigin);
            this._kaydirma.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kaydirma.Location = new System.Drawing.Point(28, 4);
            this._kaydirma.Size = new System.Drawing.Size(1120, 800);
            this._kaydirma.Name = "_kaydirma";
            // 
            // _yigin
            // 
            this._yigin.AutoSize = true;
            this._yigin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._yigin.BackColor = System.Drawing.Color.Transparent;
            this._yigin.ColumnCount = 1;
            this._yigin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this._yigin.Controls.Add(this._vitrin, 0, 0);
            this._yigin.Controls.Add(this._devamBaslik, 0, 1);
            this._yigin.Controls.Add(this._devamAkis, 0, 2);
            this._yigin.Controls.Add(this._devamBos, 0, 3);
            this._yigin.Controls.Add(this._seninIcin, 0, 4);
            this._yigin.Controls.Add(this._haftaBaslik, 0, 5);
            this._yigin.Controls.Add(this._haftaAkis, 0, 6);
            this._yigin.Controls.Add(this._haftaBos, 0, 7);
            this._yigin.Location = new System.Drawing.Point(0, 0);
            this._yigin.RowCount = 8;
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._yigin.Size = new System.Drawing.Size(1100, 900);
            this._yigin.Name = "_yigin";
            // 
            // _vitrin
            // 
            this._vitrin.Margin = new System.Windows.Forms.Padding(0, 0, 0, 26);
            this._vitrin.Size = new System.Drawing.Size(1100, 300);
            this._vitrin.Name = "_vitrin";
            // 
            // _devamBaslik
            // 
            this._devamBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this._devamBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._devamBaslik.Appearance.Options.UseFont = true;
            this._devamBaslik.Appearance.Options.UseForeColor = true;
            this._devamBaslik.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this._devamBaslik.Text = "İzlemeye Devam Et";
            this._devamBaslik.Name = "_devamBaslik";
            // 
            // _devamAkis
            // 
            this._devamAkis.AutoSize = true;
            this._devamAkis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._devamAkis.BackColor = System.Drawing.Color.Transparent;
            this._devamAkis.Name = "_devamAkis";
            // 
            // _devamBos
            // 
            this._devamBos.Size = new System.Drawing.Size(1100, 130);
            this._devamBos.Name = "_devamBos";
            // 
            // _seninIcin
            // 
            this._seninIcin.AltBaslik = "Puanların ve izlediklerine göre";
            this._seninIcin.BaslikMetni = "Senin İçin";
            this._seninIcin.Margin = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this._seninIcin.Size = new System.Drawing.Size(1100, 364);
            this._seninIcin.Name = "_seninIcin";
            // 
            // _haftaBaslik
            // 
            this._haftaBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this._haftaBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._haftaBaslik.Appearance.Options.UseFont = true;
            this._haftaBaslik.Appearance.Options.UseForeColor = true;
            this._haftaBaslik.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this._haftaBaslik.Text = "Bu Hafta";
            this._haftaBaslik.Name = "_haftaBaslik";
            // 
            // _haftaAkis
            // 
            this._haftaAkis.AutoSize = true;
            this._haftaAkis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._haftaAkis.BackColor = System.Drawing.Color.Transparent;
            this._haftaAkis.Name = "_haftaAkis";
            // 
            // _haftaBos
            // 
            this._haftaBos.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._haftaBos.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._haftaBos.Appearance.Options.UseFont = true;
            this._haftaBos.Appearance.Options.UseForeColor = true;
            this._haftaBos.Margin = new System.Windows.Forms.Padding(2, 0, 0, 20);
            this._haftaBos.Text = "Takip ettiğin dizilerde bu hafta yeni bölüm yok.";
            this._haftaBos.Name = "_haftaBos";
            // 
            // AnaSayfa
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Padding = new System.Windows.Forms.Padding(28, 4, 12, 12);
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._kaydirma);
            this.Name = "AnaSayfa";
            this._kaydirma.ResumeLayout(false);
            this._kaydirma.PerformLayout();
            this._yigin.ResumeLayout(false);
            this._yigin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.XtraScrollableControl _kaydirma;
        private System.Windows.Forms.TableLayoutPanel _yigin;
        private Penrose.WinForms.Kontroller.VitrinKontrolu _vitrin;
        private DevExpress.XtraEditors.LabelControl _devamBaslik;
        private System.Windows.Forms.FlowLayoutPanel _devamAkis;
        private Penrose.WinForms.Kontroller.BosDurum _devamBos;
        private Penrose.WinForms.Kontroller.PosterSirasi _seninIcin;
        private DevExpress.XtraEditors.LabelControl _haftaBaslik;
        private System.Windows.Forms.FlowLayoutPanel _haftaAkis;
        private DevExpress.XtraEditors.LabelControl _haftaBos;
    }
}
