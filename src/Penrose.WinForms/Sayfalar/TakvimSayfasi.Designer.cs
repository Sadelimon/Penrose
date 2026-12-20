namespace Penrose.WinForms.Sayfalar
{
    partial class TakvimSayfasi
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
            this._veri = new DevExpress.XtraScheduler.SchedulerDataStorage(this.components);
            this._ust = new DevExpress.XtraEditors.PanelControl();
            this._bilgi = new DevExpress.XtraEditors.LabelControl();
            this._ay = new DevExpress.XtraEditors.SimpleButton();
            this._ajanda = new DevExpress.XtraEditors.SimpleButton();
            this._takvim = new DevExpress.XtraScheduler.SchedulerControl();
            ((System.ComponentModel.ISupportInitialize)(this._veri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._ust)).BeginInit();
            this._ust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._takvim)).BeginInit();
            this.SuspendLayout();
            // 
            // _veri
            // 
            // 
            // _ust
            // 
            this._ust.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this._ust.Controls.Add(this._bilgi);
            this._ust.Controls.Add(this._ay);
            this._ust.Controls.Add(this._ajanda);
            this._ust.Dock = System.Windows.Forms.DockStyle.Top;
            this._ust.Location = new System.Drawing.Point(28, 18);
            this._ust.Size = new System.Drawing.Size(1104, 52);
            this._ust.Name = "_ust";
            // 
            // _bilgi
            // 
            this._bilgi.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._bilgi.Appearance.ForeColor = System.Drawing.Color.FromArgb(143, 170, 155);
            this._bilgi.Appearance.Options.UseFont = true;
            this._bilgi.Appearance.Options.UseForeColor = true;
            this._bilgi.Location = new System.Drawing.Point(2, 14);
            this._bilgi.Text = "Önümüzdeki 60 gün";
            this._bilgi.Name = "_bilgi";
            // 
            // _ay
            // 
            this._ay.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 169, 78);
            this._ay.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._ay.Appearance.ForeColor = System.Drawing.Color.FromArgb(26, 18, 5);
            this._ay.Appearance.Options.UseBackColor = true;
            this._ay.Appearance.Options.UseFont = true;
            this._ay.Appearance.Options.UseForeColor = true;
            this._ay.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(240, 201, 120);
            this._ay.AppearanceHovered.Options.UseBackColor = true;
            this._ay.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(184, 138, 51);
            this._ay.AppearancePressed.Options.UseBackColor = true;
            this._ay.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ay.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._ay.Location = new System.Drawing.Point(912, 6);
            this._ay.Size = new System.Drawing.Size(90, 34);
            this._ay.Text = "Ay";
            this._ay.Name = "_ay";
            this._ay.TabIndex = 0;
            // 
            // _ajanda
            // 
            this._ajanda.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this._ajanda.Appearance.Options.UseFont = true;
            this._ajanda.Cursor = System.Windows.Forms.Cursors.Hand;
            this._ajanda.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this._ajanda.Location = new System.Drawing.Point(1010, 6);
            this._ajanda.Size = new System.Drawing.Size(90, 34);
            this._ajanda.Text = "Ajanda";
            this._ajanda.Name = "_ajanda";
            this._ajanda.TabIndex = 1;
            // 
            // _takvim
            // 
            this._takvim.ActiveViewType = DevExpress.XtraScheduler.SchedulerViewType.Month;
            this._takvim.DataStorage = this._veri;
            this._takvim.Dock = System.Windows.Forms.DockStyle.Fill;
            this._takvim.Location = new System.Drawing.Point(28, 70);
            this._takvim.OptionsCustomization.AllowAppointmentCopy = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowAppointmentCreate = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowAppointmentDelete = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowAppointmentDrag = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowAppointmentDragBetweenResources = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowAppointmentEdit = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowAppointmentResize = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.OptionsCustomization.AllowDisplayAppointmentForm = DevExpress.XtraScheduler.AllowDisplayAppointmentForm.Never;
            this._takvim.OptionsCustomization.AllowInplaceEditor = DevExpress.XtraScheduler.UsedAppointmentType.None;
            this._takvim.Size = new System.Drawing.Size(1104, 734);
            this._takvim.Views.MonthView.WeekCount = 5;
            this._takvim.Name = "_takvim";
            // 
            // TakvimSayfasi
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Size = new System.Drawing.Size(1160, 816);
            this.Controls.Add(this._takvim);
            this.Controls.Add(this._ust);
            this.Name = "TakvimSayfasi";
            ((System.ComponentModel.ISupportInitialize)(this._veri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._ust)).EndInit();
            this._ust.ResumeLayout(false);
            this._ust.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._takvim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraScheduler.SchedulerDataStorage _veri;
        private DevExpress.XtraEditors.PanelControl _ust;
        private DevExpress.XtraEditors.LabelControl _bilgi;
        private DevExpress.XtraEditors.SimpleButton _ay;
        private DevExpress.XtraEditors.SimpleButton _ajanda;
        private DevExpress.XtraScheduler.SchedulerControl _takvim;
    }
}
