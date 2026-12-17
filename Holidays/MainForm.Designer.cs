//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Holidays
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
			MindFusion.Scheduling.WinForms.DayOfWeekStyle dayOfWeekStyle1 = new MindFusion.Scheduling.WinForms.DayOfWeekStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			MindFusion.Scheduling.WinForms.DayOfWeekStyle dayOfWeekStyle2 = new MindFusion.Scheduling.WinForms.DayOfWeekStyle();
			this._pnlInfo = new System.Windows.Forms.Panel();
			this._lbInfo = new System.Windows.Forms.WebBrowser();
			this._pnlMain = new System.Windows.Forms.Panel();
			this.calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.calendar)).BeginInit();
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
			this._pnlInfo.Size = new System.Drawing.Size(792, 64);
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
			this._lbInfo.Size = new System.Drawing.Size(790, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this.calendar);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(792, 459);
			this._pnlMain.TabIndex = 7;
			// 
			// calendar
			// 
			this.calendar.CurrentTime = new System.DateTime(2008, 2, 29, 15, 15, 55, 687);
			this.calendar.CustomDraw = MindFusion.Scheduling.WinForms.CustomDrawElements.CellHeader;
			this.calendar.Date = new System.DateTime(2010, 11, 1, 0, 0, 0, 0);
			this.calendar.DateTimeFormat = null;
			dayOfWeekStyle1.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("dayOfWeekStyle1.Style")));
			dayOfWeekStyle2.DayOfWeek = System.DayOfWeek.Saturday;
			dayOfWeekStyle2.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("dayOfWeekStyle2.Style")));
			this.calendar.DayOfWeekStyles.Add(dayOfWeekStyle1);
			this.calendar.DayOfWeekStyles.Add(dayOfWeekStyle2);
			this.calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.calendar.EndDate = new System.DateTime(2005, 10, 1, 0, 0, 0, 0);
			this.calendar.Location = new System.Drawing.Point(0, 0);
			this.calendar.MonthSettings.DaySettings.ShowToday = MindFusion.Scheduling.WinForms.State.Disabled;
			this.calendar.MonthSettings.DaySettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.MonthSettings.DaySettings.Style")));
			this.calendar.MonthSettings.HeaderSpacing = 2;
			this.calendar.MonthSettings.MainHeaderHeight = 48;
			this.calendar.MonthSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.MonthSettings.Style")));
			this.calendar.MonthSettings.SubHeaderHeight = 32;
			this.calendar.Name = "calendar";
			this.calendar.ShowToolTips = true;
			this.calendar.Size = new System.Drawing.Size(788, 455);
			this.calendar.TabIndex = 0;
			this.calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Silver;
			this.calendar.TooltipDisplaying += new System.EventHandler<MindFusion.Scheduling.WinForms.TooltipEventArgs>(this.calendar_TooltipDisplaying);
			this.calendar.Draw += new System.EventHandler<MindFusion.Scheduling.WinForms.DrawEventArgs>(this.calendar_Draw);
			this.calendar.VisibleDateChanged += new System.EventHandler<MindFusion.Scheduling.WinForms.DateChangedEventArgs>(this.calendar_VisibleDateChanged);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 551);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(792, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(792, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(792, 24);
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
			this.ClientSize = new System.Drawing.Size(792, 573);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Holidays";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.calendar)).EndInit();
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

		private MindFusion.Scheduling.WinForms.Calendar calendar;
	}
}
