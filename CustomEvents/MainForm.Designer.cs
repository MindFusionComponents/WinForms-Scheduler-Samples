//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.CustomEvents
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
			this._schedule = new MindFusion.Scheduling.WinForms.Calendar();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuSave = new System.Windows.Forms.ToolStripMenuItem();
			this._menuOpen = new System.Windows.Forms.ToolStripMenuItem();
			this._menuItemSep = new System.Windows.Forms.ToolStripSeparator();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._saveDialog = new System.Windows.Forms.SaveFileDialog();
			this._openDialog = new System.Windows.Forms.OpenFileDialog();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._schedule)).BeginInit();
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
			this._pnlInfo.Size = new System.Drawing.Size(452, 64);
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
			this._lbInfo.Size = new System.Drawing.Size(450, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this._schedule);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(452, 498);
			this._pnlMain.TabIndex = 7;
			// 
			// _schedule
			// 
			this._schedule.CurrentTime = new System.DateTime(2008, 2, 29, 15, 27, 47, 250);
			this._schedule.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this._schedule.Date = new System.DateTime(2005, 9, 1, 0, 0, 0, 0);
			this._schedule.Dock = System.Windows.Forms.DockStyle.Fill;
			this._schedule.EndDate = new System.DateTime(2005, 10, 1, 0, 0, 0, 0);
			this._schedule.Location = new System.Drawing.Point(0, 0);
			this._schedule.Name = "_schedule";
			this._schedule.Size = new System.Drawing.Size(448, 494);
			this._schedule.TabIndex = 0;
			this._schedule.WeekRangeSettings.HeaderStyle = MindFusion.Scheduling.WinForms.WeekRangeHeaderStyle.Title;
			this._schedule.Draw += new System.EventHandler<MindFusion.Scheduling.WinForms.DrawEventArgs>(this._schedule_Draw);
			this._schedule.ItemClick += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemMouseEventArgs>(this._schedule_ItemClick);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 590);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(452, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(452, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(452, 24);
			this._mainMenu.TabIndex = 3;
			// 
			// _menuFile
			// 
			this._menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuSave,
            this._menuOpen,
            this._menuItemSep,
            this._menuExit});
			this._menuFile.Name = "_menuFile";
			this._menuFile.Size = new System.Drawing.Size(37, 20);
			this._menuFile.Text = "&File";
			// 
			// _menuSave
			// 
			this._menuSave.Name = "_menuSave";
			this._menuSave.Size = new System.Drawing.Size(112, 22);
			this._menuSave.Text = "&Save...";
			this._menuSave.Click += new System.EventHandler(this._menuSave_Click);
			// 
			// _menuOpen
			// 
			this._menuOpen.Name = "_menuOpen";
			this._menuOpen.Size = new System.Drawing.Size(112, 22);
			this._menuOpen.Text = "&Open...";
			this._menuOpen.Click += new System.EventHandler(this._menuOpen_Click);
			// 
			// _menuItemSep
			// 
			this._menuItemSep.Name = "_menuItemSep";
			this._menuItemSep.Size = new System.Drawing.Size(109, 6);
			// 
			// _menuExit
			// 
			this._menuExit.Name = "_menuExit";
			this._menuExit.Size = new System.Drawing.Size(112, 22);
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
			// _saveDialog
			// 
			this._saveDialog.DefaultExt = "sch";
			this._saveDialog.Filter = "Schedules (*.sch)|*.sch|All files|*.*||";
			this._saveDialog.Title = "Save Schedule";
			// 
			// _openDialog
			// 
			this._openDialog.DefaultExt = "sch";
			this._openDialog.Filter = "Schedules (*.sch)|*.sch|All files|*.*||";
			this._openDialog.Title = "Open Schedule";
			// 
			// MainForm
			// 
			this.ClientSize = new System.Drawing.Size(452, 612);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Custom Events";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._schedule)).EndInit();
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

		private MindFusion.Scheduling.WinForms.Calendar _schedule;
		private System.Windows.Forms.SaveFileDialog _saveDialog;
		private System.Windows.Forms.OpenFileDialog _openDialog;
		private System.Windows.Forms.ToolStripMenuItem _menuSave;
		private System.Windows.Forms.ToolStripSeparator _menuItemSep;
		private System.Windows.Forms.ToolStripMenuItem _menuOpen;
	}
}
