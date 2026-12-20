namespace Penrose.WinForms.Sayfalar
{
    partial class TakipSayfasi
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
            this._sekmeler = new DevExpress.XtraBars.Navigation.TabPane();
            this._izleniyorSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._izleniyorKaydirma = new DevExpress.XtraEditors.XtraScrollableControl();
            this._izleniyorAkis = new System.Windows.Forms.FlowLayoutPanel();
            this._izleniyorBos = new Penrose.WinForms.Kontroller.BosDurum();
            this._izlenecekSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._izlenecekKaydirma = new DevExpress.XtraEditors.XtraScrollableControl();
            this._izlenecekAkis = new System.Windows.Forms.FlowLayoutPanel();
            this._izlenecekBos = new Penrose.WinForms.Kontroller.BosDurum();
            this._bittiSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._bittiKaydirma = new DevExpress.XtraEditors.XtraScrollableControl();
            this._bittiAkis = new System.Windows.Forms.FlowLayoutPanel();
            this._bittiBos = new Penrose.WinForms.Kontroller.BosDurum();
            this._birakildiSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._birakildiKaydirma = new DevExpress.XtraEditors.XtraScrollableControl();
            this._birakildiAkis = new System.Windows.Forms.FlowLayoutPanel();
            this._birakildiBos = new Penrose.WinForms.Kontroller.BosDurum();
            ((System.ComponentModel.ISupportInitialize)(this._sekmeler)).BeginInit();
            this._sekmeler.SuspendLayout();
            this._izleniyorSayfa.SuspendLayout();
            this._izleniyorKaydirma.SuspendLayout();
            this._izlenecekSayfa.SuspendLayout();
            this._izlenecekKaydirma.SuspendLayout();
            this._bittiSayfa.SuspendLayout();
            this._bittiKaydirma.SuspendLayout();
            this._birakildiSayfa.SuspendLayout();
            this._birakildiKaydirma.SuspendLayout();
            this.SuspendLayout();
            // 
            // _sekmeler
            // 
            this._sekmeler.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.False;
            this._sekmeler.AppearanceButton.Normal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this._sekmeler.AppearanceButton.Normal.Options.UseFont = true;
            this._sekmeler.AppearanceButton.Pressed.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this._sekmeler.AppearanceButton.Pressed.ForeColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._sekmeler.AppearanceButton.Pressed.Options.UseFont = true;
            this._sekmeler.AppearanceButton.Pressed.Options.UseForeColor = true;
            this._sekmeler.Controls.Add(this._izleniyorSayfa);
            this._sekmeler.Controls.Add(this._izlenecekSayfa);
            this._sekmeler.Controls.Add(this._bittiSayfa);
            this._sekmeler.Controls.Add(this._birakildiSayfa);
            this._sekmeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this._sekmeler.Location = new System.Drawing.Point(28, 18);
            this._sekmeler.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] { this._izleniyorSayfa, this._izlenecekSayfa, this._bittiSayfa, this._birakildiSayfa });
            this._sekmeler.RegularSize = new System.Drawing.Size(1104, 786);
            this._sekmeler.SelectedPage = this._izleniyorSayfa;
            this._sekmeler.Size = new System.Drawing.Size(1104, 786);
            this._sekmeler.Name = "_sekmeler";
            // 
            // _izleniyorSayfa
            // 
            this._izleniyorSayfa.Caption = "İzleniyor";
            this._izleniyorSayfa.Controls.Add(this._izleniyorKaydirma);
            this._izleniyorSayfa.Size = new System.Drawing.Size(1104, 740);
            this._izleniyorSayfa.Name = "_izleniyorSayfa";
            // 
            // _izleniyorKaydirma
            // 
            this._izleniyorKaydirma.Controls.Add(this._izleniyorAkis);
            this._izleniyorKaydirma.Controls.Add(this._izleniyorBos);
            this._izleniyorKaydirma.Dock = System.Windows.Forms.DockStyle.Fill;
            this._izleniyorKaydirma.Location = new System.Drawing.Point(0, 0);
            this._izleniyorKaydirma.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._izleniyorKaydirma.Size = new System.Drawing.Size(1104, 740);
            this._izleniyorKaydirma.Name = "_izleniyorKaydirma";
            // 
            // _izleniyorAkis
            // 
            this._izleniyorAkis.AutoSize = true;
            this._izleniyorAkis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._izleniyorAkis.BackColor = System.Drawing.Color.Transparent;
            this._izleniyorAkis.Dock = System.Windows.Forms.DockStyle.Top;
            this._izleniyorAkis.Location = new System.Drawing.Point(0, 176);
            this._izleniyorAkis.Size = new System.Drawing.Size(1104, 0);
            this._izleniyorAkis.Name = "_izleniyorAkis";
            // 
            // _izleniyorBos
            // 
            this._izleniyorBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._izleniyorBos.Location = new System.Drawing.Point(0, 16);
            this._izleniyorBos.Size = new System.Drawing.Size(1104, 160);
            this._izleniyorBos.Name = "_izleniyorBos";
            // 
            // _izlenecekSayfa
            // 
            this._izlenecekSayfa.Caption = "İzlenecek";
            this._izlenecekSayfa.Controls.Add(this._izlenecekKaydirma);
            this._izlenecekSayfa.Size = new System.Drawing.Size(1104, 740);
            this._izlenecekSayfa.Name = "_izlenecekSayfa";
            // 
            // _izlenecekKaydirma
            // 
            this._izlenecekKaydirma.Controls.Add(this._izlenecekAkis);
            this._izlenecekKaydirma.Controls.Add(this._izlenecekBos);
            this._izlenecekKaydirma.Dock = System.Windows.Forms.DockStyle.Fill;
            this._izlenecekKaydirma.Location = new System.Drawing.Point(0, 0);
            this._izlenecekKaydirma.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._izlenecekKaydirma.Size = new System.Drawing.Size(1104, 740);
            this._izlenecekKaydirma.Name = "_izlenecekKaydirma";
            // 
            // _izlenecekAkis
            // 
            this._izlenecekAkis.AutoSize = true;
            this._izlenecekAkis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._izlenecekAkis.BackColor = System.Drawing.Color.Transparent;
            this._izlenecekAkis.Dock = System.Windows.Forms.DockStyle.Top;
            this._izlenecekAkis.Location = new System.Drawing.Point(0, 176);
            this._izlenecekAkis.Size = new System.Drawing.Size(1104, 0);
            this._izlenecekAkis.Name = "_izlenecekAkis";
            // 
            // _izlenecekBos
            // 
            this._izlenecekBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._izlenecekBos.Location = new System.Drawing.Point(0, 16);
            this._izlenecekBos.Size = new System.Drawing.Size(1104, 160);
            this._izlenecekBos.Name = "_izlenecekBos";
            // 
            // _bittiSayfa
            // 
            this._bittiSayfa.Caption = "Bitti";
            this._bittiSayfa.Controls.Add(this._bittiKaydirma);
            this._bittiSayfa.Size = new System.Drawing.Size(1104, 740);
            this._bittiSayfa.Name = "_bittiSayfa";
            // 
            // _bittiKaydirma
            // 
            this._bittiKaydirma.Controls.Add(this._bittiAkis);
            this._bittiKaydirma.Controls.Add(this._bittiBos);
            this._bittiKaydirma.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bittiKaydirma.Location = new System.Drawing.Point(0, 0);
            this._bittiKaydirma.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._bittiKaydirma.Size = new System.Drawing.Size(1104, 740);
            this._bittiKaydirma.Name = "_bittiKaydirma";
            // 
            // _bittiAkis
            // 
            this._bittiAkis.AutoSize = true;
            this._bittiAkis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._bittiAkis.BackColor = System.Drawing.Color.Transparent;
            this._bittiAkis.Dock = System.Windows.Forms.DockStyle.Top;
            this._bittiAkis.Location = new System.Drawing.Point(0, 176);
            this._bittiAkis.Size = new System.Drawing.Size(1104, 0);
            this._bittiAkis.Name = "_bittiAkis";
            // 
            // _bittiBos
            // 
            this._bittiBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._bittiBos.Location = new System.Drawing.Point(0, 16);
            this._bittiBos.Size = new System.Drawing.Size(1104, 160);
            this._bittiBos.Name = "_bittiBos";
            // 
            // _birakildiSayfa
            // 
            this._birakildiSayfa.Caption = "Bırakıldı";
            this._birakildiSayfa.Controls.Add(this._birakildiKaydirma);
            this._birakildiSayfa.Size = new System.Drawing.Size(1104, 740);
            this._birakildiSayfa.Name = "_birakildiSayfa";
            // 
            // _birakildiKaydirma
            // 
            this._birakildiKaydirma.Controls.Add(this._birakildiAkis);
            this._birakildiKaydirma.Controls.Add(this._birakildiBos);
            this._birakildiKaydirma.Dock = System.Windows.Forms.DockStyle.Fill;
            this._birakildiKaydirma.Location = new System.Drawing.Point(0, 0);
            this._birakildiKaydirma.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._birakildiKaydirma.Size = new System.Drawing.Size(1104, 740);
            this._birakildiKaydirma.Name = "_birakildiKaydirma";
            // 
            // _birakildiAkis
            // 
            this._birakildiAkis.AutoSize = true;
            this._birakildiAkis.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._birakildiAkis.BackColor = System.Drawing.Color.Transparent;
            this._birakildiAkis.Dock = System.Windows.Forms.DockStyle.Top;
            this._birakildiAkis.Location = new System.Drawing.Point(0, 176);
            this._birakildiAkis.Size = new System.Drawing.Size(1104, 0);
            this._birakildiAkis.Name = "_birakildiAkis";
            // 
            // _birakildiBos
            // 
            this._birakildiBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._birakildiBos.Location = new System.Drawing.Point(0, 16);
            this._birakildiBos.Size = new System.Drawing.Size(1104, 160);
            this._birakildiBos.Name = "_birakildiBos";
            // 
            // TakipSayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._sekmeler);
            this.Name = "TakipSayfasi";
            ((System.ComponentModel.ISupportInitialize)(this._sekmeler)).EndInit();
            this._sekmeler.ResumeLayout(false);
            this._sekmeler.PerformLayout();
            this._izleniyorSayfa.ResumeLayout(false);
            this._izleniyorSayfa.PerformLayout();
            this._izleniyorKaydirma.ResumeLayout(false);
            this._izleniyorKaydirma.PerformLayout();
            this._izlenecekSayfa.ResumeLayout(false);
            this._izlenecekSayfa.PerformLayout();
            this._izlenecekKaydirma.ResumeLayout(false);
            this._izlenecekKaydirma.PerformLayout();
            this._bittiSayfa.ResumeLayout(false);
            this._bittiSayfa.PerformLayout();
            this._bittiKaydirma.ResumeLayout(false);
            this._bittiKaydirma.PerformLayout();
            this._birakildiSayfa.ResumeLayout(false);
            this._birakildiSayfa.PerformLayout();
            this._birakildiKaydirma.ResumeLayout(false);
            this._birakildiKaydirma.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Navigation.TabPane _sekmeler;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _izleniyorSayfa;
        private DevExpress.XtraEditors.XtraScrollableControl _izleniyorKaydirma;
        private System.Windows.Forms.FlowLayoutPanel _izleniyorAkis;
        private Penrose.WinForms.Kontroller.BosDurum _izleniyorBos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _izlenecekSayfa;
        private DevExpress.XtraEditors.XtraScrollableControl _izlenecekKaydirma;
        private System.Windows.Forms.FlowLayoutPanel _izlenecekAkis;
        private Penrose.WinForms.Kontroller.BosDurum _izlenecekBos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _bittiSayfa;
        private DevExpress.XtraEditors.XtraScrollableControl _bittiKaydirma;
        private System.Windows.Forms.FlowLayoutPanel _bittiAkis;
        private Penrose.WinForms.Kontroller.BosDurum _bittiBos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _birakildiSayfa;
        private DevExpress.XtraEditors.XtraScrollableControl _birakildiKaydirma;
        private System.Windows.Forms.FlowLayoutPanel _birakildiAkis;
        private Penrose.WinForms.Kontroller.BosDurum _birakildiBos;
    }
}
