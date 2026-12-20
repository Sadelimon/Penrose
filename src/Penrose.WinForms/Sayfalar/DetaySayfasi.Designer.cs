namespace Penrose.WinForms.Sayfalar
{
    partial class DetaySayfasi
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
            this._baslik = new Penrose.WinForms.Kontroller.Detay.DetayBasligi();
            this._durumKutusu = new DevExpress.XtraEditors.ComboBoxEdit();
            this._favori = new DevExpress.XtraEditors.CheckButton();
            this._puanEtiket = new DevExpress.XtraEditors.LabelControl();
            this._puan = new DevExpress.XtraEditors.RatingControl();
            this._ozet = new DevExpress.XtraEditors.LabelControl();
            this._bolumlerBaslik = new DevExpress.XtraEditors.LabelControl();
            this._ilerlemeEtiket = new DevExpress.XtraEditors.LabelControl();
            this._ilerlemeCubugu = new Penrose.WinForms.Kontroller.IlerlemeCubugu();
            this._bolumAlani = new System.Windows.Forms.Panel();
            this._izgara = new Penrose.WinForms.Kontroller.BolumIzgarasi();
            this._bolumPaneli = new Penrose.WinForms.Kontroller.Detay.BolumPaneli();
            this._oyuncuBaslik = new DevExpress.XtraEditors.LabelControl();
            this._oyuncular = new Penrose.WinForms.Kontroller.Detay.OyuncuSirasi();
            this._benzerler = new Penrose.WinForms.Kontroller.PosterSirasi();
            this._kaydirma.SuspendLayout();
            this._yigin.SuspendLayout();
            this._baslik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._durumKutusu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._puan.Properties)).BeginInit();
            this._bolumAlani.SuspendLayout();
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
            this._yigin.Controls.Add(this._baslik, 0, 0);
            this._yigin.Controls.Add(this._ozet, 0, 1);
            this._yigin.Controls.Add(this._bolumlerBaslik, 0, 2);
            this._yigin.Controls.Add(this._ilerlemeEtiket, 0, 3);
            this._yigin.Controls.Add(this._ilerlemeCubugu, 0, 4);
            this._yigin.Controls.Add(this._bolumAlani, 0, 5);
            this._yigin.Controls.Add(this._oyuncuBaslik, 0, 6);
            this._yigin.Controls.Add(this._oyuncular, 0, 7);
            this._yigin.Controls.Add(this._benzerler, 0, 8);
            this._yigin.Location = new System.Drawing.Point(0, 0);
            this._yigin.RowCount = 9;
            this._yigin.RowStyles.Add(new System.Windows.Forms.RowStyle());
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
            // _baslik
            // 
            this._baslik.Controls.Add(this._durumKutusu);
            this._baslik.Controls.Add(this._favori);
            this._baslik.Controls.Add(this._puanEtiket);
            this._baslik.Controls.Add(this._puan);
            this._baslik.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this._baslik.Size = new System.Drawing.Size(1100, 340);
            this._baslik.Name = "_baslik";
            // 
            // _durumKutusu
            // 
            this._durumKutusu.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._durumKutusu.Location = new System.Drawing.Point(770, 198);
            this._durumKutusu.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._durumKutusu.Properties.Appearance.Options.UseFont = true;
            this._durumKutusu.Properties.AutoHeight = false;
            this._durumKutusu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this._durumKutusu.Properties.NullText = "+ Listeye ekle";
            this._durumKutusu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this._durumKutusu.Size = new System.Drawing.Size(210, 36);
            this._durumKutusu.Name = "_durumKutusu";
            this._durumKutusu.TabIndex = 0;
            // 
            // _favori
            // 
            this._favori.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._favori.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this._favori.Appearance.Options.UseFont = true;
            this._favori.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(26, 70, 50);
            this._favori.AppearancePressed.ForeColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._favori.AppearancePressed.Options.UseBackColor = true;
            this._favori.AppearancePressed.Options.UseForeColor = true;
            this._favori.ImageOptions.SvgImage = Penrose.WinForms.Tema.Ikonlar.Kalp;
            this._favori.ImageOptions.SvgImageSize = new System.Drawing.Size(18, 18);
            this._favori.Location = new System.Drawing.Point(990, 198);
            this._favori.Size = new System.Drawing.Size(110, 36);
            this._favori.Text = "Favori";
            this._favori.Name = "_favori";
            this._favori.TabIndex = 1;
            // 
            // _puanEtiket
            // 
            this._puanEtiket.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._puanEtiket.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._puanEtiket.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._puanEtiket.Appearance.Options.UseFont = true;
            this._puanEtiket.Appearance.Options.UseForeColor = true;
            this._puanEtiket.Location = new System.Drawing.Point(772, 248);
            this._puanEtiket.Text = "Puanın";
            this._puanEtiket.Name = "_puanEtiket";
            // 
            // _puan
            // 
            this._puan.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._puan.Location = new System.Drawing.Point(766, 268);
            this._puan.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this._puan.Properties.Appearance.Options.UseBackColor = true;
            this._puan.Properties.AllowHtmlDraw = DevExpress.Utils.DefaultBoolean.False;
            this._puan.Properties.FillPrecision = DevExpress.XtraEditors.RatingItemFillPrecision.Full;
            this._puan.Properties.ItemCount = 10;
            this._puan.Size = new System.Drawing.Size(230, 30);
            this._puan.Name = "_puan";
            this._puan.TabIndex = 2;
            // 
            // _ozet
            // 
            this._ozet.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this._ozet.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._ozet.Appearance.Options.UseFont = true;
            this._ozet.Appearance.Options.UseForeColor = true;
            this._ozet.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this._ozet.Appearance.Options.UseTextOptions = true;
            this._ozet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this._ozet.Margin = new System.Windows.Forms.Padding(2, 0, 0, 22);
            this._ozet.Size = new System.Drawing.Size(980, 20);
            this._ozet.Text = "Yapımın özeti burada görünür.";
            this._ozet.Name = "_ozet";
            // 
            // _bolumlerBaslik
            // 
            this._bolumlerBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this._bolumlerBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._bolumlerBaslik.Appearance.Options.UseFont = true;
            this._bolumlerBaslik.Appearance.Options.UseForeColor = true;
            this._bolumlerBaslik.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this._bolumlerBaslik.Text = "Bölümler";
            this._bolumlerBaslik.Name = "_bolumlerBaslik";
            // 
            // _ilerlemeEtiket
            // 
            this._ilerlemeEtiket.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._ilerlemeEtiket.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._ilerlemeEtiket.Appearance.Options.UseFont = true;
            this._ilerlemeEtiket.Appearance.Options.UseForeColor = true;
            this._ilerlemeEtiket.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this._ilerlemeEtiket.Text = "0 / 0 bölüm";
            this._ilerlemeEtiket.Name = "_ilerlemeEtiket";
            // 
            // _ilerlemeCubugu
            // 
            this._ilerlemeCubugu.Margin = new System.Windows.Forms.Padding(2, 0, 0, 16);
            this._ilerlemeCubugu.Size = new System.Drawing.Size(600, 8);
            this._ilerlemeCubugu.Name = "_ilerlemeCubugu";
            // 
            // _bolumAlani
            // 
            this._bolumAlani.BackColor = System.Drawing.Color.FromArgb(10, 23, 17);
            this._bolumAlani.Controls.Add(this._izgara);
            this._bolumAlani.Controls.Add(this._bolumPaneli);
            this._bolumAlani.Margin = new System.Windows.Forms.Padding(0, 0, 0, 24);
            this._bolumAlani.Size = new System.Drawing.Size(1100, 420);
            this._bolumAlani.Name = "_bolumAlani";
            // 
            // _izgara
            // 
            this._izgara.Location = new System.Drawing.Point(0, 0);
            this._izgara.Size = new System.Drawing.Size(746, 160);
            this._izgara.Name = "_izgara";
            // 
            // _bolumPaneli
            // 
            this._bolumPaneli.Location = new System.Drawing.Point(770, 0);
            this._bolumPaneli.Size = new System.Drawing.Size(330, 420);
            this._bolumPaneli.Name = "_bolumPaneli";
            // 
            // _oyuncuBaslik
            // 
            this._oyuncuBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this._oyuncuBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(232, 241, 235);
            this._oyuncuBaslik.Appearance.Options.UseFont = true;
            this._oyuncuBaslik.Appearance.Options.UseForeColor = true;
            this._oyuncuBaslik.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this._oyuncuBaslik.Text = "Oyuncular";
            this._oyuncuBaslik.Name = "_oyuncuBaslik";
            // 
            // _oyuncular
            // 
            this._oyuncular.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._oyuncular.Size = new System.Drawing.Size(1100, 196);
            this._oyuncular.Name = "_oyuncular";
            // 
            // _benzerler
            // 
            this._benzerler.BaslikMetni = "Benzer Yapımlar";
            this._benzerler.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._benzerler.Size = new System.Drawing.Size(1100, 364);
            this._benzerler.Name = "_benzerler";
            // 
            // DetaySayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Padding = new System.Windows.Forms.Padding(28, 4, 12, 12);
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._kaydirma);
            this.Name = "DetaySayfasi";
            this._kaydirma.ResumeLayout(false);
            this._kaydirma.PerformLayout();
            this._yigin.ResumeLayout(false);
            this._yigin.PerformLayout();
            this._baslik.ResumeLayout(false);
            this._baslik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._durumKutusu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._puan.Properties)).EndInit();
            this._bolumAlani.ResumeLayout(false);
            this._bolumAlani.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.XtraScrollableControl _kaydirma;
        private System.Windows.Forms.TableLayoutPanel _yigin;
        private Penrose.WinForms.Kontroller.Detay.DetayBasligi _baslik;
        private DevExpress.XtraEditors.ComboBoxEdit _durumKutusu;
        private DevExpress.XtraEditors.CheckButton _favori;
        private DevExpress.XtraEditors.LabelControl _puanEtiket;
        private DevExpress.XtraEditors.RatingControl _puan;
        private DevExpress.XtraEditors.LabelControl _ozet;
        private DevExpress.XtraEditors.LabelControl _bolumlerBaslik;
        private DevExpress.XtraEditors.LabelControl _ilerlemeEtiket;
        private Penrose.WinForms.Kontroller.IlerlemeCubugu _ilerlemeCubugu;
        private System.Windows.Forms.Panel _bolumAlani;
        private Penrose.WinForms.Kontroller.BolumIzgarasi _izgara;
        private Penrose.WinForms.Kontroller.Detay.BolumPaneli _bolumPaneli;
        private DevExpress.XtraEditors.LabelControl _oyuncuBaslik;
        private Penrose.WinForms.Kontroller.Detay.OyuncuSirasi _oyuncular;
        private Penrose.WinForms.Kontroller.PosterSirasi _benzerler;
    }
}
