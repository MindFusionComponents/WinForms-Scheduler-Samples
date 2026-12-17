//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Zones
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
			this._calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this.line = new System.Windows.Forms.Label();
			this._pnlButtons = new System.Windows.Forms.Panel();
			this._btnDefineZoneA = new System.Windows.Forms.Button();
			this._btnDefineZoneB = new System.Windows.Forms.Button();
			this._btnDeleteZone = new System.Windows.Forms.Button();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._calendar)).BeginInit();
			this._pnlButtons.SuspendLayout();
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
			this._pnlInfo.Size = new System.Drawing.Size(632, 120);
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
			this._lbInfo.Size = new System.Drawing.Size(630, 118);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this._calendar);
			this._pnlMain.Controls.Add(this.line);
			this._pnlMain.Controls.Add(this._pnlButtons);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 148);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(632, 443);
			this._pnlMain.TabIndex = 7;
			// 
			// _calendar
			// 
			this._calendar.CurrentTime = new System.DateTime(2008, 3, 4, 15, 38, 42, 571);
			this._calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this._calendar.CustomDraw = MindFusion.Scheduling.WinForms.CustomDrawElements.TimetableCell;
			this._calendar.Date = new System.DateTime(2006, 10, 9, 0, 0, 0, 0);
			this._calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this._calendar.EndDate = new System.DateTime(2006, 11, 8, 0, 0, 0, 0);
			this._calendar.Location = new System.Drawing.Point(0, 0);
			this._calendar.Name = "_calendar";
			this._calendar.Selection.SelectedElementsStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("_calendar.Selection.SelectedElementsStyle")));
			this._calendar.Size = new System.Drawing.Size(628, 408);
			this._calendar.TabIndex = 0;
			this._calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Vista;
			this._calendar.TimetableSettings.CellStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("_calendar.TimetableSettings.CellStyle")));
			this._calendar.TimetableSettings.Dates.Add(new System.DateTime(2006, 10, 9, 0, 0, 0, 0));
			this._calendar.TimetableSettings.Dates.Add(new System.DateTime(2006, 10, 10, 0, 0, 0, 0));
			this._calendar.TimetableSettings.ItemOffset = 30;
			this._calendar.TimetableSettings.ShowItemSpans = MindFusion.Scheduling.WinForms.State.Disabled;
			this._calendar.TimetableSettings.SnapInterval = System.TimeSpan.Parse("00:01:00");
			this._calendar.TimetableSettings.VisibleColumns = 2;
			this._calendar.ItemModifying += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemModifyConfirmEventArgs>(this._calendar_ItemModifying);
			this._calendar.Draw += new System.EventHandler<MindFusion.Scheduling.WinForms.DrawEventArgs>(this._calendar_Draw);
			this._calendar.ItemCreating += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemConfirmEventArgs>(this._calendar_ItemCreating);
			this._calendar.ItemCreated += new System.EventHandler<MindFusion.Scheduling.ItemEventArgs>(this._calendar_ItemCreated);
			this._calendar.ItemClick += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemMouseEventArgs>(this._calendar_ItemClick);
			// 
			// line
			// 
			this.line.BackColor = System.Drawing.SystemColors.ControlDark;
			this.line.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.line.Location = new System.Drawing.Point(0, 408);
			this.line.Name = "line";
			this.line.Size = new System.Drawing.Size(628, 1);
			this.line.TabIndex = 5;
			// 
			// _pnlButtons
			// 
			this._pnlButtons.Controls.Add(this._btnDefineZoneA);
			this._pnlButtons.Controls.Add(this._btnDefineZoneB);
			this._pnlButtons.Controls.Add(this._btnDeleteZone);
			this._pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
			this._pnlButtons.Location = new System.Drawing.Point(0, 409);
			this._pnlButtons.Name = "_pnlButtons";
			this._pnlButtons.Size = new System.Drawing.Size(628, 30);
			this._pnlButtons.TabIndex = 4;
			// 
			// _btnDefineZoneA
			// 
			this._btnDefineZoneA.Location = new System.Drawing.Point(3, 3);
			this._btnDefineZoneA.Name = "_btnDefineZoneA";
			this._btnDefineZoneA.Size = new System.Drawing.Size(96, 24);
			this._btnDefineZoneA.TabIndex = 1;
			this._btnDefineZoneA.Text = "Define zone A";
			this._btnDefineZoneA.Click += new System.EventHandler(this._btnDefineZoneA_Click);
			// 
			// _btnDefineZoneB
			// 
			this._btnDefineZoneB.Location = new System.Drawing.Point(105, 3);
			this._btnDefineZoneB.Name = "_btnDefineZoneB";
			this._btnDefineZoneB.Size = new System.Drawing.Size(96, 24);
			this._btnDefineZoneB.TabIndex = 1;
			this._btnDefineZoneB.Text = "Define zone B";
			this._btnDefineZoneB.Click += new System.EventHandler(this._btnDefineZoneB_Click);
			// 
			// _btnDeleteZone
			// 
			this._btnDeleteZone.Location = new System.Drawing.Point(207, 3);
			this._btnDeleteZone.Name = "_btnDeleteZone";
			this._btnDeleteZone.Size = new System.Drawing.Size(96, 24);
			this._btnDeleteZone.TabIndex = 1;
			this._btnDeleteZone.Text = "Delete zone";
			this._btnDeleteZone.Click += new System.EventHandler(this._btnDeleteZone_Click);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 591);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(632, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 144);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(632, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(632, 24);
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
			this.ClientSize = new System.Drawing.Size(632, 613);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Zones";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._calendar)).EndInit();
			this._pnlButtons.ResumeLayout(false);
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

		private System.Windows.Forms.Panel _pnlButtons;
		private System.Windows.Forms.Button _btnDefineZoneA;
		private System.Windows.Forms.Button _btnDefineZoneB;
		private System.Windows.Forms.Button _btnDeleteZone;
		private MindFusion.Scheduling.WinForms.Calendar _calendar;
		private System.Windows.Forms.Label line;
	}
}
