//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.CustomViewers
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
			this._panel = new System.Windows.Forms.Panel();
			this._btnCreate = new System.Windows.Forms.Button();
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
			this._panel.SuspendLayout();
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
			this._pnlInfo.Size = new System.Drawing.Size(472, 64);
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
			this._lbInfo.Size = new System.Drawing.Size(470, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this._calendar);
			this._pnlMain.Controls.Add(this.line);
			this._pnlMain.Controls.Add(this._panel);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(472, 498);
			this._pnlMain.TabIndex = 7;
			// 
			// _calendar
			// 
			this._calendar.AllowInplaceCreate = false;
			this._calendar.AllowInplaceEdit = false;
			this._calendar.CurrentTime = new System.DateTime(2008, 2, 29, 15, 53, 17, 511);
			this._calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this._calendar.Date = new System.DateTime(2006, 5, 16, 0, 0, 0, 0);
			this._calendar.DateTimeFormat = null;
			this._calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this._calendar.EndDate = new System.DateTime(2006, 6, 15, 0, 0, 0, 0);
			this._calendar.ItemSettings.MoveBandSize = 0;
			this._calendar.ItemSettings.ResizeBandSize = 0;
			this._calendar.ItemSettings.ShadowStyle = MindFusion.Scheduling.ShadowStyle.None;
			this._calendar.Location = new System.Drawing.Point(0, 0);
			this._calendar.Name = "_calendar";
			this._calendar.Size = new System.Drawing.Size(468, 463);
			this._calendar.TabIndex = 0;
			this._calendar.TextRendering = System.Drawing.Text.TextRenderingHint.AntiAlias;
			this._calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Silver;
			this._calendar.TimetableSettings.VisibleColumns = 2;
			this._calendar.ItemCloneKey = System.Windows.Forms.Keys.None;
			// 
			// line
			// 
			this.line.BackColor = System.Drawing.SystemColors.ControlDark;
			this.line.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.line.Location = new System.Drawing.Point(0, 463);
			this.line.Name = "line";
			this.line.Size = new System.Drawing.Size(468, 1);
			this.line.TabIndex = 2;
			// 
			// _panel
			// 
			this._panel.Controls.Add(this._btnCreate);
			this._panel.Dock = System.Windows.Forms.DockStyle.Bottom;
			this._panel.Location = new System.Drawing.Point(0, 464);
			this._panel.Name = "_panel";
			this._panel.Size = new System.Drawing.Size(468, 30);
			this._panel.TabIndex = 1;
			// 
			// _btnCreate
			// 
			this._btnCreate.Location = new System.Drawing.Point(3, 3);
			this._btnCreate.Name = "_btnCreate";
			this._btnCreate.Size = new System.Drawing.Size(96, 24);
			this._btnCreate.TabIndex = 0;
			this._btnCreate.Text = "Create...";
			this._btnCreate.UseVisualStyleBackColor = true;
			this._btnCreate.Click += new System.EventHandler(this.button1_Click);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 590);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(472, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(472, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(472, 24);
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
			this.ClientSize = new System.Drawing.Size(472, 612);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Custom Viewers";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._calendar)).EndInit();
			this._panel.ResumeLayout(false);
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

		private MindFusion.Scheduling.WinForms.Calendar _calendar;
		private System.Windows.Forms.Panel _panel;
		private System.Windows.Forms.Button _btnCreate;
		private System.Windows.Forms.Label line;
	}
}
