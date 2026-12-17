//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.ListView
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this._pnlInfo = new System.Windows.Forms.Panel();
			this._lbInfo = new System.Windows.Forms.WebBrowser();
			this._pnlMain = new System.Windows.Forms.Panel();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemTools = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemToggleFreeDrag = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemToggleSubHeaders = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemSep = new System.Windows.Forms.ToolStripSeparator();
			this._menuItemSnapToCell = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemSnapToSecond = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemSnapToHour = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemSnapToDay = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			((System.ComponentModel.ISupportInitialize)(this.calendar)).BeginInit();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			this._mainMenu.SuspendLayout();
			this.SuspendLayout();
			// 
			// calendar
			// 
			this.calendar.AllowInplaceEdit = false;
			this.calendar.CurrentTime = new System.DateTime(2008, 3, 4, 14, 13, 43, 960);
			this.calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.List;
			this.calendar.Date = new System.DateTime(2008, 10, 27, 0, 0, 0, 0);
			this.calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.calendar.EndDate = new System.DateTime(2008, 11, 27, 0, 0, 0, 0);
			this.calendar.ItemSettings.SelectedItemStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ItemSettings.SelectedItemStyle")));
			this.calendar.ItemSettings.Size = 32;
			this.calendar.ItemSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ItemSettings.Style")));
			this.calendar.ListViewSettings.CellSettings.HeaderPosition = MindFusion.Scheduling.WinForms.Position.None;
			this.calendar.ListViewSettings.CellSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ListViewSettings.CellSettings.Style")));
			this.calendar.ListViewSettings.CellUnits = MindFusion.Scheduling.WinForms.TimeUnit.Week;
			this.calendar.ListViewSettings.HeaderShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
			this.calendar.ListViewSettings.HeaderShadowOffset = 2;
			this.calendar.ListViewSettings.HeaderShadowStyle = MindFusion.Scheduling.ShadowStyle.Fading;
			this.calendar.ListViewSettings.HeaderSize = 20;
			this.calendar.ListViewSettings.NumberOfCells = 52;
			this.calendar.ListViewSettings.Orientation = MindFusion.Scheduling.WinForms.Orientation.Horizontal;
			this.calendar.ListViewSettings.RotateHeaderTexts = MindFusion.Scheduling.WinForms.State.Disabled;
			this.calendar.ListViewSettings.TitleFormat = "ddd MM/dd/yyyy";
			this.calendar.ListViewSettings.VisibleCells = 4;
			this.calendar.ListViewSettings.VisibleColumns = 3;
			this.calendar.Location = new System.Drawing.Point(0, 0);
			this.calendar.Name = "calendar";
			this.calendar.Size = new System.Drawing.Size(628, 495);
			this.calendar.TabIndex = 0;
			this.calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Silver;
			// 
			// _pnlInfo
			// 
			this._pnlInfo.BackColor = System.Drawing.Color.Goldenrod;
			this._pnlInfo.Controls.Add(this._lbInfo);
			this._pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlInfo.Location = new System.Drawing.Point(0, 24);
			this._pnlInfo.Name = "_pnlInfo";
			this._pnlInfo.Padding = new System.Windows.Forms.Padding(1);
			this._pnlInfo.Size = new System.Drawing.Size(632, 64);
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
			this._lbInfo.Size = new System.Drawing.Size(630, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this.calendar);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(632, 499);
			this._pnlMain.TabIndex = 7;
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
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(632, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuItemTools});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(632, 24);
			this._mainMenu.TabIndex = 13;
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
			// _menuItemTools
			// 
			this._menuItemTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuItemToggleFreeDrag,
            this._menuItemToggleSubHeaders,
            this._menuItemSep,
            this._menuItemSnapToCell,
            this._menuItemSnapToSecond,
            this._menuItemSnapToHour,
            this._menuItemSnapToDay});
			this._menuItemTools.Name = "_menuItemTools";
			this._menuItemTools.Size = new System.Drawing.Size(48, 20);
			this._menuItemTools.Text = "&Tools";
			this._menuItemTools.DropDownOpening += new System.EventHandler(this._menuItemTools_DropDownOpening);
			// 
			// _menuItemToggleFreeDrag
			// 
			this._menuItemToggleFreeDrag.Name = "_menuItemToggleFreeDrag";
			this._menuItemToggleFreeDrag.Size = new System.Drawing.Size(188, 22);
			this._menuItemToggleFreeDrag.Text = "Toggle &Free Dragging";
			this._menuItemToggleFreeDrag.Click += new System.EventHandler(this._menuItemToggleFreeDrag_Click);
			// 
			// _menuItemToggleSubHeaders
			// 
			this._menuItemToggleSubHeaders.Name = "_menuItemToggleSubHeaders";
			this._menuItemToggleSubHeaders.Size = new System.Drawing.Size(188, 22);
			this._menuItemToggleSubHeaders.Text = "Toggle &Sub-Headers";
			this._menuItemToggleSubHeaders.Click += new System.EventHandler(this._menuItemToggleSubHeaders_Click);
			// 
			// _menuItemSep
			// 
			this._menuItemSep.Name = "_menuItemSep";
			this._menuItemSep.Size = new System.Drawing.Size(185, 6);
			// 
			// _menuItemSnapToCell
			// 
			this._menuItemSnapToCell.Name = "_menuItemSnapToCell";
			this._menuItemSnapToCell.Size = new System.Drawing.Size(188, 22);
			this._menuItemSnapToCell.Text = "Snap to &Cell";
			this._menuItemSnapToCell.Click += new System.EventHandler(this._menuItemSnapToCell_Click);
			// 
			// _menuItemSnapToSecond
			// 
			this._menuItemSnapToSecond.Name = "_menuItemSnapToSecond";
			this._menuItemSnapToSecond.Size = new System.Drawing.Size(188, 22);
			this._menuItemSnapToSecond.Text = "Snap to S&econd";
			this._menuItemSnapToSecond.Click += new System.EventHandler(this._menuItemSnapToSecond_Click);
			// 
			// _menuItemSnapToHour
			// 
			this._menuItemSnapToHour.Name = "_menuItemSnapToHour";
			this._menuItemSnapToHour.Size = new System.Drawing.Size(188, 22);
			this._menuItemSnapToHour.Text = "Snap to &Hour";
			this._menuItemSnapToHour.Click += new System.EventHandler(this._menuItemSnapToHour_Click);
			// 
			// _menuItemSnapToDay
			// 
			this._menuItemSnapToDay.Name = "_menuItemSnapToDay";
			this._menuItemSnapToDay.Size = new System.Drawing.Size(188, 22);
			this._menuItemSnapToDay.Text = "Snap to &Day";
			this._menuItemSnapToDay.Click += new System.EventHandler(this._menuItemSnapToDay_Click);
			// 
			// _menuAbout
			// 
			this._menuAbout.Name = "_menuAbout";
			this._menuAbout.Size = new System.Drawing.Size(116, 22);
			this._menuAbout.Text = "&About...";
			this._menuAbout.Click += new System.EventHandler(this.OnAbout);
			// 
			// _menuHelp
			// 
			this._menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuAbout});
			this._menuHelp.Name = "_menuHelp";
			this._menuHelp.Size = new System.Drawing.Size(44, 20);
			this._menuHelp.Text = "&Help";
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
			this.Text = "MindFusion.Scheduling Sample: List View";
			((System.ComponentModel.ISupportInitialize)(this.calendar)).EndInit();
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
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

		private Calendar calendar;
		private System.Windows.Forms.ToolStripMenuItem _menuItemTools;
		private System.Windows.Forms.ToolStripMenuItem _menuItemToggleFreeDrag;
		private System.Windows.Forms.ToolStripMenuItem _menuItemToggleSubHeaders;
		private System.Windows.Forms.ToolStripSeparator _menuItemSep;
		private System.Windows.Forms.ToolStripMenuItem _menuItemSnapToCell;
		private System.Windows.Forms.ToolStripMenuItem _menuItemSnapToSecond;
		private System.Windows.Forms.ToolStripMenuItem _menuItemSnapToHour;
		private System.Windows.Forms.ToolStripMenuItem _menuItemSnapToDay;

	}
}
