namespace Penrose.WinForms.Sayfalar
{
    partial class ListelerSayfasi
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
            this._izleneceklerSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._izleneceklerIzgara = new Penrose.WinForms.Kontroller.PosterIzgarasi();
            this._izleneceklerBos = new Penrose.WinForms.Kontroller.BosDurum();
            this._favorilerSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._favorilerIzgara = new Penrose.WinForms.Kontroller.PosterIzgarasi();
            this._favorilerBos = new Penrose.WinForms.Kontroller.BosDurum();
            this._izlenenlerSayfa = new DevExpress.XtraBars.Navigation.TabNavigationPage();
            this._izlenenlerIzgara = new Penrose.WinForms.Kontroller.PosterIzgarasi();
            this._izlenenlerBos = new Penrose.WinForms.Kontroller.BosDurum();
            ((System.ComponentModel.ISupportInitialize)(this._sekmeler)).BeginInit();
            this._sekmeler.SuspendLayout();
            this._izleneceklerSayfa.SuspendLayout();
            this._favorilerSayfa.SuspendLayout();
            this._izlenenlerSayfa.SuspendLayout();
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
            this._sekmeler.Controls.Add(this._izleneceklerSayfa);
            this._sekmeler.Controls.Add(this._favorilerSayfa);
            this._sekmeler.Controls.Add(this._izlenenlerSayfa);
            this._sekmeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this._sekmeler.Location = new System.Drawing.Point(28, 18);
            this._sekmeler.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] { this._izleneceklerSayfa, this._favorilerSayfa, this._izlenenlerSayfa });
            this._sekmeler.RegularSize = new System.Drawing.Size(1104, 786);
            this._sekmeler.SelectedPage = this._izleneceklerSayfa;
            this._sekmeler.Size = new System.Drawing.Size(1104, 786);
            this._sekmeler.Name = "_sekmeler";
            // 
            // _izleneceklerSayfa
            // 
            this._izleneceklerSayfa.Caption = "İzlenecekler";
            this._izleneceklerSayfa.Controls.Add(this._izleneceklerIzgara);
            this._izleneceklerSayfa.Controls.Add(this._izleneceklerBos);
            this._izleneceklerSayfa.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._izleneceklerSayfa.Size = new System.Drawing.Size(1104, 740);
            this._izleneceklerSayfa.Name = "_izleneceklerSayfa";
            // 
            // _izleneceklerIzgara
            // 
            this._izleneceklerIzgara.Dock = System.Windows.Forms.DockStyle.Fill;
            this._izleneceklerIzgara.Location = new System.Drawing.Point(0, 176);
            this._izleneceklerIzgara.Size = new System.Drawing.Size(1104, 564);
            this._izleneceklerIzgara.Name = "_izleneceklerIzgara";
            // 
            // _izleneceklerBos
            // 
            this._izleneceklerBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._izleneceklerBos.Location = new System.Drawing.Point(0, 16);
            this._izleneceklerBos.Size = new System.Drawing.Size(1104, 160);
            this._izleneceklerBos.Name = "_izleneceklerBos";
            // 
            // _favorilerSayfa
            // 
            this._favorilerSayfa.Caption = "Favoriler";
            this._favorilerSayfa.Controls.Add(this._favorilerIzgara);
            this._favorilerSayfa.Controls.Add(this._favorilerBos);
            this._favorilerSayfa.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._favorilerSayfa.Size = new System.Drawing.Size(1104, 740);
            this._favorilerSayfa.Name = "_favorilerSayfa";
            // 
            // _favorilerIzgara
            // 
            this._favorilerIzgara.Dock = System.Windows.Forms.DockStyle.Fill;
            this._favorilerIzgara.Location = new System.Drawing.Point(0, 176);
            this._favorilerIzgara.Size = new System.Drawing.Size(1104, 564);
            this._favorilerIzgara.Name = "_favorilerIzgara";
            // 
            // _favorilerBos
            // 
            this._favorilerBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._favorilerBos.Location = new System.Drawing.Point(0, 16);
            this._favorilerBos.Size = new System.Drawing.Size(1104, 160);
            this._favorilerBos.Name = "_favorilerBos";
            // 
            // _izlenenlerSayfa
            // 
            this._izlenenlerSayfa.Caption = "İzlenenler";
            this._izlenenlerSayfa.Controls.Add(this._izlenenlerIzgara);
            this._izlenenlerSayfa.Controls.Add(this._izlenenlerBos);
            this._izlenenlerSayfa.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._izlenenlerSayfa.Size = new System.Drawing.Size(1104, 740);
            this._izlenenlerSayfa.Name = "_izlenenlerSayfa";
            // 
            // _izlenenlerIzgara
            // 
            this._izlenenlerIzgara.Dock = System.Windows.Forms.DockStyle.Fill;
            this._izlenenlerIzgara.Location = new System.Drawing.Point(0, 176);
            this._izlenenlerIzgara.Size = new System.Drawing.Size(1104, 564);
            this._izlenenlerIzgara.Name = "_izlenenlerIzgara";
            // 
            // _izlenenlerBos
            // 
            this._izlenenlerBos.Dock = System.Windows.Forms.DockStyle.Top;
            this._izlenenlerBos.Location = new System.Drawing.Point(0, 16);
            this._izlenenlerBos.Size = new System.Drawing.Size(1104, 160);
            this._izlenenlerBos.Name = "_izlenenlerBos";
            // 
            // ListelerSayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._sekmeler);
            this.Name = "ListelerSayfasi";
            ((System.ComponentModel.ISupportInitialize)(this._sekmeler)).EndInit();
            this._sekmeler.ResumeLayout(false);
            this._sekmeler.PerformLayout();
            this._izleneceklerSayfa.ResumeLayout(false);
            this._izleneceklerSayfa.PerformLayout();
            this._favorilerSayfa.ResumeLayout(false);
            this._favorilerSayfa.PerformLayout();
            this._izlenenlerSayfa.ResumeLayout(false);
            this._izlenenlerSayfa.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Navigation.TabPane _sekmeler;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _izleneceklerSayfa;
        private Penrose.WinForms.Kontroller.PosterIzgarasi _izleneceklerIzgara;
        private Penrose.WinForms.Kontroller.BosDurum _izleneceklerBos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _favorilerSayfa;
        private Penrose.WinForms.Kontroller.PosterIzgarasi _favorilerIzgara;
        private Penrose.WinForms.Kontroller.BosDurum _favorilerBos;
        private DevExpress.XtraBars.Navigation.TabNavigationPage _izlenenlerSayfa;
        private Penrose.WinForms.Kontroller.PosterIzgarasi _izlenenlerIzgara;
        private Penrose.WinForms.Kontroller.BosDurum _izlenenlerBos;
    }
}
