//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.MinApp
{
	partial class MainForm
	{
		private MindFusion.Scheduling.WinForms.Calendar _calendar;
		private System.Windows.Forms.ToolStrip toolBar;
		private System.Windows.Forms.ToolStripButton btnMonthly;
		private System.Windows.Forms.ToolStripButton btnYearly;
		private System.Windows.Forms.ToolStripButton btnWeekly;
		private System.Windows.Forms.ToolStripButton btnCalendar;
		private System.Windows.Forms.ToolStripButton btnSchedule;
		private System.Windows.Forms.ToolStripSeparator separator;
		private System.Windows.Forms.ToolStripButton btnExit;

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this._calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this.toolBar = new System.Windows.Forms.ToolStrip();
			this.btnMonthly = new System.Windows.Forms.ToolStripButton();
			this.btnYearly = new System.Windows.Forms.ToolStripButton();
			this.btnWeekly = new System.Windows.Forms.ToolStripButton();
			this.btnCalendar = new System.Windows.Forms.ToolStripButton();
			this.btnSchedule = new System.Windows.Forms.ToolStripButton();
			this.separator = new System.Windows.Forms.ToolStripSeparator();
			this.btnExit = new System.Windows.Forms.ToolStripButton();
			((System.ComponentModel.ISupportInitialize)(this._calendar)).BeginInit();
			this.toolBar.SuspendLayout();
			this.SuspendLayout();
			// 
			// _calendar
			// 
			this._calendar.CurrentTime = new System.DateTime(2008, 3, 6, 14, 59, 48, 413);
			this._calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.WeekRange;
			this._calendar.Date = new System.DateTime(2005, 8, 17, 0, 0, 0, 0);
			this._calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this._calendar.EndDate = new System.DateTime(2005, 9, 16, 0, 0, 0, 0);
			this._calendar.Location = new System.Drawing.Point(0, 25);
			this._calendar.Name = "_calendar";
			this._calendar.Size = new System.Drawing.Size(352, 299);
			this._calendar.TabIndex = 2;
			this._calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Silver;
			// 
			// toolBar
			// 
			this.toolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnMonthly,
            this.btnYearly,
            this.btnWeekly,
            this.btnCalendar,
            this.btnSchedule,
            this.separator,
            this.btnExit});
			this.toolBar.Location = new System.Drawing.Point(0, 0);
			this.toolBar.Name = "toolBar";
			this.toolBar.Size = new System.Drawing.Size(352, 25);
			this.toolBar.TabIndex = 4;
			// 
			// btnMonthly
			// 
			this.btnMonthly.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnMonthly.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.MinApp.Properties.Resources._0;
			this.btnMonthly.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnMonthly.Name = "btnMonthly";
			this.btnMonthly.Size = new System.Drawing.Size(23, 22);
			this.btnMonthly.Text = "SingleMonth";
			this.btnMonthly.Click += new System.EventHandler(this.btnMonthly_Click);
			// 
			// btnYearly
			// 
			this.btnYearly.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnYearly.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.MinApp.Properties.Resources._1;
			this.btnYearly.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnYearly.Name = "btnYearly";
			this.btnYearly.Size = new System.Drawing.Size(23, 22);
			this.btnYearly.Text = "MonthRange";
			this.btnYearly.Click += new System.EventHandler(this.btnYearly_Click);
			// 
			// btnWeekly
			// 
			this.btnWeekly.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnWeekly.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.MinApp.Properties.Resources._2;
			this.btnWeekly.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnWeekly.Name = "btnWeekly";
			this.btnWeekly.Size = new System.Drawing.Size(23, 22);
			this.btnWeekly.Text = "List";
			this.btnWeekly.Click += new System.EventHandler(this.btnWeekly_Click);
			// 
			// btnCalendar
			// 
			this.btnCalendar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCalendar.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.MinApp.Properties.Resources._3;
			this.btnCalendar.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCalendar.Name = "btnCalendar";
			this.btnCalendar.Size = new System.Drawing.Size(23, 22);
			this.btnCalendar.Text = "WeekRange";
			this.btnCalendar.Click += new System.EventHandler(this.btnCalendar_Click);
			// 
			// btnSchedule
			// 
			this.btnSchedule.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnSchedule.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.MinApp.Properties.Resources._4;
			this.btnSchedule.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnSchedule.Name = "btnSchedule";
			this.btnSchedule.Size = new System.Drawing.Size(23, 22);
			this.btnSchedule.Text = "Timetable";
			this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
			// 
			// separator
			// 
			this.separator.Name = "separator";
			this.separator.Size = new System.Drawing.Size(6, 25);
			// 
			// btnExit
			// 
			this.btnExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnExit.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.MinApp.Properties.Resources._5;
			this.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new System.Drawing.Size(23, 22);
			this.btnExit.Text = "Exit";
			this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
			// 
			// MainForm
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(352, 324);
			this.Controls.Add(this._calendar);
			this.Controls.Add(this.toolBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MindFusion.Scheduling Sample: Minimal Application";
			this.Load += new System.EventHandler(this.MainForm_Load);
			this.Closing += new System.ComponentModel.CancelEventHandler(this.MainForm_Closing);
			((System.ComponentModel.ISupportInitialize)(this._calendar)).EndInit();
			this.toolBar.ResumeLayout(false);
			this.toolBar.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion
	}
}
