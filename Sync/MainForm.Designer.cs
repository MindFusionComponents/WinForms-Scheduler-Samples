//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//



namespace MindFusion.Scheduling.WinForms.Samples.CS.Sync
{
	partial class MainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this._pnlInfo = new System.Windows.Forms.Panel();
			this._lbInfo = new System.Windows.Forms.WebBrowser();
			this._pnlMain = new System.Windows.Forms.Panel();
			this._year = new MindFusion.Scheduling.WinForms.Calendar();
			this._splitter = new System.Windows.Forms.Splitter();
			this._calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._year)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this._calendar)).BeginInit();
			this._mainMenu.SuspendLayout();
			this.SuspendLayout();
			// 
			// _pnlInfo
			// 
			this._pnlInfo.BackColor = System.Drawing.Color.Goldenrod;
			this._pnlInfo.Controls.Add(this._lbInfo);
			this._pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlInfo.Location = new System.Drawing.Point(0, 24);
			this._pnlInfo.Name = "_pnlInfo";
			this._pnlInfo.Padding = new System.Windows.Forms.Padding(1);
			this._pnlInfo.Size = new System.Drawing.Size(712, 64);
			this._pnlInfo.TabIndex = 2;
			// 
			// _lbInfo
			// 
			this._lbInfo.AllowNavigation = false;
			this._lbInfo.Dock = System.Windows.Forms.DockStyle.Fill;
			this._lbInfo.IsWebBrowserContextMenuEnabled = false;
			this._lbInfo.Location = new System.Drawing.Point(1, 1);
			this._lbInfo.MinimumSize = new System.Drawing.Size(20, 20);
			this._lbInfo.Name = "_lbInfo";
			this._lbInfo.ScriptErrorsSuppressed = true;
			this._lbInfo.Size = new System.Drawing.Size(710, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this._year);
			this._pnlMain.Controls.Add(this._splitter);
			this._pnlMain.Controls.Add(this._calendar);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(712, 419);
			this._pnlMain.TabIndex = 7;
			// 
			// _year
			// 
			this._year.CurrentTime = new System.DateTime(2008, 3, 4, 15, 10, 55, 544);
			this._year.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.MonthRange;
			this._year.Date = new System.DateTime(2005, 9, 1, 0, 0, 0, 0);
			this._year.Dock = System.Windows.Forms.DockStyle.Fill;
			this._year.EndDate = new System.DateTime(2005, 10, 2, 0, 0, 0, 0);
			this._year.Location = new System.Drawing.Point(435, 0);
			this._year.MonthSettings.HeaderStyle = MindFusion.Scheduling.WinForms.MonthHeaderStyles.Title;
			this._year.MonthSettings.MainHeaderHeight = 18;
			this._year.Name = "_year";
			this._year.Size = new System.Drawing.Size(273, 415);
			this._year.TabIndex = 0;
			this._year.Theme = MindFusion.Scheduling.WinForms.ThemeType.Windows2003;
			this._year.TimetableSettings.MinuteFormat = MindFusion.Scheduling.WinForms.MinuteFormat.LeadingZero;
			this._year.WeekRangeSettings.VisibleRows = 8;
			this._year.DateClick += new System.EventHandler<MindFusion.Scheduling.WinForms.ResourceDateEventArgs>(this._year_DateClick);
			// 
			// _splitter
			// 
			this._splitter.Location = new System.Drawing.Point(432, 0);
			this._splitter.Name = "_splitter";
			this._splitter.Size = new System.Drawing.Size(3, 415);
			this._splitter.TabIndex = 4;
			this._splitter.TabStop = false;
			// 
			// _calendar
			// 
			this._calendar.CurrentTime = new System.DateTime(2008, 3, 4, 15, 7, 33, 864);
			this._calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.WeekRange;
			this._calendar.Date = new System.DateTime(2005, 9, 2, 0, 0, 0, 0);
			this._calendar.Dock = System.Windows.Forms.DockStyle.Left;
			this._calendar.EndDate = new System.DateTime(2005, 10, 2, 0, 0, 0, 0);
			this._calendar.Location = new System.Drawing.Point(0, 0);
			this._calendar.Name = "_calendar";
			this._calendar.Size = new System.Drawing.Size(432, 415);
			this._calendar.TabIndex = 2;
			this._calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Windows2003;
			this._calendar.TimetableSettings.MinuteFormat = MindFusion.Scheduling.WinForms.MinuteFormat.LeadingZero;
			this._calendar.Scroll += new System.EventHandler(this._calendar_Scroll);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 511);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(712, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(712, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(712, 24);
			this._mainMenu.TabIndex = 14;
			// 
			// _menuFile
			// 
			this._menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuExit});
			this._menuFile.Name = "_menuFile";
			this._menuFile.Size = new System.Drawing.Size(37, 20);
			this._menuFile.Text = "&File";
			// 
			// _menuExit
			// 
			this._menuExit.Name = "_menuExit";
			this._menuExit.Size = new System.Drawing.Size(92, 22);
			this._menuExit.Text = "E&xit";
			this._menuExit.Click += new System.EventHandler(this.OnExit);
			// 
			// _menuHelp
			// 
			this._menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuAbout});
			this._menuHelp.Name = "_menuHelp";
			this._menuHelp.Size = new System.Drawing.Size(44, 20);
			this._menuHelp.Text = "&Help";
			// 
			// _menuAbout
			// 
			this._menuAbout.Name = "_menuAbout";
			this._menuAbout.Size = new System.Drawing.Size(116, 22);
			this._menuAbout.Text = "&About...";
			this._menuAbout.Click += new System.EventHandler(this.OnAbout);
			// 
			// MainForm
			// 
			this.ClientSize = new System.Drawing.Size(712, 533);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Synchronization";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._year)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this._calendar)).EndInit();
			this._mainMenu.ResumeLayout(false);
			this._mainMenu.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion

		private System.Windows.Forms.Panel _pnlInfo;
		private System.Windows.Forms.Panel _pnlMain;
		private System.Windows.Forms.Panel _pnlSeparator;
		private System.Windows.Forms.WebBrowser _lbInfo;
		private System.Windows.Forms.StatusStrip _statusBar;
		private System.Windows.Forms.MenuStrip _mainMenu;
		private System.Windows.Forms.ToolStripMenuItem _menuFile;
		private System.Windows.Forms.ToolStripMenuItem _menuExit;
		private System.Windows.Forms.ToolStripMenuItem _menuHelp;
		private System.Windows.Forms.ToolStripMenuItem _menuAbout;

		private MindFusion.Scheduling.WinForms.Calendar _year;
		private MindFusion.Scheduling.WinForms.Calendar _calendar;
		private System.Windows.Forms.Splitter _splitter;
	}
}
