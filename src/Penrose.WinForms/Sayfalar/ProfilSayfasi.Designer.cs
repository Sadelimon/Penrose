namespace Penrose.WinForms.Sayfalar
{
    partial class ProfilSayfasi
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
            this._kart = new Penrose.WinForms.Kontroller.KullaniciKarti();
            this._kutular = new System.Windows.Forms.TableLayoutPanel();
            this._sure = new Penrose.WinForms.Kontroller.IstatistikKutusu();
            this._bolum = new Penrose.WinForms.Kontroller.IstatistikKutusu();
            this._film = new Penrose.WinForms.Kontroller.IstatistikKutusu();
            this._puan = new Penrose.WinForms.Kontroller.IstatistikKutusu();
            this._grafikler = new System.Windows.Forms.TableLayoutPanel();
            this._turGrafigi = new DevExpress.XtraCharts.ChartControl();
            this._ayGrafigi = new DevExpress.XtraCharts.ChartControl();
            this._kutular.SuspendLayout();
            this._grafikler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._turGrafigi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._ayGrafigi)).BeginInit();
            this.SuspendLayout();
            // 
            // _kart
            // 
            this._kart.Dock = System.Windows.Forms.DockStyle.Top;
            this._kart.Location = new System.Drawing.Point(28, 18);
            this._kart.Size = new System.Drawing.Size(1104, 120);
            this._kart.Name = "_kart";
            // 
            // _kutular
            // 
            this._kutular.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this._kutular.ColumnCount = 4;
            this._kutular.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kutular.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kutular.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kutular.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kutular.Controls.Add(this._sure, 0, 0);
            this._kutular.Controls.Add(this._bolum, 1, 0);
            this._kutular.Controls.Add(this._film, 2, 0);
            this._kutular.Controls.Add(this._puan, 3, 0);
            this._kutular.Dock = System.Windows.Forms.DockStyle.Top;
            this._kutular.Location = new System.Drawing.Point(28, 138);
            this._kutular.RowCount = 1;
            this._kutular.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kutular.Size = new System.Drawing.Size(1104, 120);
            this._kutular.Name = "_kutular";
            // 
            // _sure
            // 
            this._sure.Dock = System.Windows.Forms.DockStyle.Fill;
            this._sure.Etiket = "Toplam izleme süresi";
            this._sure.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._sure.Size = new System.Drawing.Size(262, 120);
            this._sure.Name = "_sure";
            // 
            // _bolum
            // 
            this._bolum.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bolum.Etiket = "İzlenen bölüm";
            this._bolum.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._bolum.Size = new System.Drawing.Size(262, 120);
            this._bolum.Name = "_bolum";
            // 
            // _film
            // 
            this._film.Dock = System.Windows.Forms.DockStyle.Fill;
            this._film.Etiket = "İzlenen film";
            this._film.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._film.Size = new System.Drawing.Size(262, 120);
            this._film.Name = "_film";
            // 
            // _puan
            // 
            this._puan.Dock = System.Windows.Forms.DockStyle.Fill;
            this._puan.Etiket = "Ortalama puanın";
            this._puan.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._puan.Size = new System.Drawing.Size(262, 120);
            this._puan.Name = "_puan";
            // 
            // _grafikler
            // 
            this._grafikler.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this._grafikler.ColumnCount = 2;
            this._grafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this._grafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this._grafikler.Controls.Add(this._turGrafigi, 0, 0);
            this._grafikler.Controls.Add(this._ayGrafigi, 1, 0);
            this._grafikler.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grafikler.Location = new System.Drawing.Point(28, 258);
            this._grafikler.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this._grafikler.RowCount = 1;
            this._grafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._grafikler.Size = new System.Drawing.Size(1104, 546);
            this._grafikler.Name = "_grafikler";
            // 
            // _turGrafigi
            // 
            this._turGrafigi.BackColor = System.Drawing.Color.FromArgb(15, 36, 26);
            this._turGrafigi.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this._turGrafigi.Dock = System.Windows.Forms.DockStyle.Fill;
            this._turGrafigi.EmptyChartText.Text = "Henüz veri yok";
            this._turGrafigi.EmptyChartText.TextColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._turGrafigi.Legend.BackColor = System.Drawing.Color.Transparent;
            this._turGrafigi.Legend.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this._turGrafigi.Legend.TextColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._turGrafigi.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this._turGrafigi.Size = new System.Drawing.Size(449, 528);
            this._turGrafigi.Name = "_turGrafigi";
            // 
            // _ayGrafigi
            // 
            this._ayGrafigi.BackColor = System.Drawing.Color.FromArgb(15, 36, 26);
            this._ayGrafigi.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this._ayGrafigi.Dock = System.Windows.Forms.DockStyle.Fill;
            this._ayGrafigi.EmptyChartText.Text = "Henüz veri yok";
            this._ayGrafigi.EmptyChartText.TextColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._ayGrafigi.Legend.BackColor = System.Drawing.Color.Transparent;
            this._ayGrafigi.Legend.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this._ayGrafigi.Legend.TextColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._ayGrafigi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this._ayGrafigi.Size = new System.Drawing.Size(641, 528);
            this._ayGrafigi.Name = "_ayGrafigi";
            // 
            // ProfilSayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._grafikler);
            this.Controls.Add(this._kutular);
            this.Controls.Add(this._kart);
            this.Name = "ProfilSayfasi";
            this._kutular.ResumeLayout(false);
            this._kutular.PerformLayout();
            this._grafikler.ResumeLayout(false);
            this._grafikler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._turGrafigi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._ayGrafigi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Penrose.WinForms.Kontroller.KullaniciKarti _kart;
        private System.Windows.Forms.TableLayoutPanel _kutular;
        private Penrose.WinForms.Kontroller.IstatistikKutusu _sure;
        private Penrose.WinForms.Kontroller.IstatistikKutusu _bolum;
        private Penrose.WinForms.Kontroller.IstatistikKutusu _film;
        private Penrose.WinForms.Kontroller.IstatistikKutusu _puan;
        private System.Windows.Forms.TableLayoutPanel _grafikler;
        private DevExpress.XtraCharts.ChartControl _turGrafigi;
        private DevExpress.XtraCharts.ChartControl _ayGrafigi;
    }
}
