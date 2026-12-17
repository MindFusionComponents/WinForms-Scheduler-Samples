//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Highlighting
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
			this.components = new System.ComponentModel.Container();
			MindFusion.Scheduling.Contact contact1 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact2 = new MindFusion.Scheduling.Contact();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this._pnlInfo = new System.Windows.Forms.Panel();
			this._lbInfo = new System.Windows.Forms.WebBrowser();
			this._pnlMain = new System.Windows.Forms.Panel();
			this._calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuView = new System.Windows.Forms.ToolStripMenuItem();
			this._menuSingleMonth = new System.Windows.Forms.ToolStripMenuItem();
			this._menuTimetable = new System.Windows.Forms.ToolStripMenuItem();
			this._menuResource = new System.Windows.Forms.ToolStripMenuItem();
			this._menuPosition = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAtCursor = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAtCellBorder = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			this._menuAction1 = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAction2 = new System.Windows.Forms.ToolStripMenuItem();
			this._menuSep = new System.Windows.Forms.ToolStripSeparator();
			this._menuAction3 = new System.Windows.Forms.ToolStripMenuItem();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._calendar)).BeginInit();
			this._mainMenu.SuspendLayout();
			this._contextMenu.SuspendLayout();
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
			this._pnlMain.Controls.Add(this._calendar);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(632, 499);
			this._pnlMain.TabIndex = 7;
			// 
			// _calendar
			// 
			contact1.FirstName = "Aby";
			contact1.Id = "CNT12ab1585-c17e-4ec3-bf44-d390d8163176";
			contact1.LastName = "S";
			contact1.MiddleName = "S";
			contact2.FirstName = "John";
			contact2.Id = "CNT8e87b8fe-6d1a-4434-83c4-75da72c70acb";
			contact2.MiddleName = "Withers";
			this._calendar.Contacts.Add(contact1);
			this._calendar.Contacts.Add(contact2);
			this._calendar.CurrentTime = new System.DateTime(2008, 3, 4, 9, 30, 21, 211);
			this._calendar.CustomDraw = ((MindFusion.Scheduling.WinForms.CustomDrawElements)((MindFusion.Scheduling.WinForms.CustomDrawElements.TimetableCell | MindFusion.Scheduling.WinForms.CustomDrawElements.ResourceViewCell)));
			this._calendar.Date = new System.DateTime(2006, 8, 8, 0, 0, 0, 0);
			this._calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this._calendar.EndDate = new System.DateTime(2006, 9, 7, 0, 0, 0, 0);
			this._calendar.GroupType = MindFusion.Scheduling.WinForms.GroupType.GroupByContacts;
			this._calendar.Location = new System.Drawing.Point(0, 0);
			this._calendar.Name = "_calendar";
			this._calendar.ResourceViewSettings.ViewStyle = MindFusion.Scheduling.WinForms.ResourceViewStyle.Lanes;
			this._calendar.Selection.Enabled = MindFusion.Scheduling.WinForms.State.Disabled;
			this._calendar.Size = new System.Drawing.Size(628, 495);
			this._calendar.TabIndex = 0;
			this._calendar.Draw += new System.EventHandler<MindFusion.Scheduling.WinForms.DrawEventArgs>(this._calendar_Draw);
			this._calendar.DateClick += new System.EventHandler<MindFusion.Scheduling.WinForms.ResourceDateEventArgs>(this._calendar_DateClick);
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
            this._menuView,
            this._menuPosition,
            this._menuHelp});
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
			// _menuView
			// 
			this._menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuSingleMonth,
            this._menuTimetable,
            this._menuResource});
			this._menuView.Name = "_menuView";
			this._menuView.Size = new System.Drawing.Size(44, 20);
			this._menuView.Text = "&View";
			// 
			// _menuSingleMonth
			// 
			this._menuSingleMonth.Checked = true;
			this._menuSingleMonth.CheckState = System.Windows.Forms.CheckState.Checked;
			this._menuSingleMonth.Name = "_menuSingleMonth";
			this._menuSingleMonth.Size = new System.Drawing.Size(145, 22);
			this._menuSingleMonth.Text = "&Single Month";
			this._menuSingleMonth.Click += new System.EventHandler(this._menuSingleMonth_Click);
			// 
			// _menuTimetable
			// 
			this._menuTimetable.Name = "_menuTimetable";
			this._menuTimetable.Size = new System.Drawing.Size(145, 22);
			this._menuTimetable.Text = "&Timetable";
			this._menuTimetable.Click += new System.EventHandler(this._menuTimetable_Click);
			// 
			// _menuResource
			// 
			this._menuResource.Name = "_menuResource";
			this._menuResource.Size = new System.Drawing.Size(145, 22);
			this._menuResource.Text = "&Resource";
			this._menuResource.Click += new System.EventHandler(this._menuResource_Click);
			// 
			// _menuPosition
			// 
			this._menuPosition.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuAtCursor,
            this._menuAtCellBorder});
			this._menuPosition.Name = "_menuPosition";
			this._menuPosition.Size = new System.Drawing.Size(62, 20);
			this._menuPosition.Text = "&Position";
			// 
			// _menuAtCursor
			// 
			this._menuAtCursor.Name = "_menuAtCursor";
			this._menuAtCursor.Size = new System.Drawing.Size(147, 22);
			this._menuAtCursor.Text = "&At Cursor";
			this._menuAtCursor.Click += new System.EventHandler(this._menuAtCursor_Click);
			// 
			// _menuAtCellBorder
			// 
			this._menuAtCellBorder.Checked = true;
			this._menuAtCellBorder.CheckState = System.Windows.Forms.CheckState.Checked;
			this._menuAtCellBorder.Name = "_menuAtCellBorder";
			this._menuAtCellBorder.Size = new System.Drawing.Size(147, 22);
			this._menuAtCellBorder.Text = "At Cell &Border";
			this._menuAtCellBorder.Click += new System.EventHandler(this._menuAtCellBorder_Click);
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
			// _contextMenu
			// 
			this._contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuAction1,
            this._menuAction2,
            this._menuSep,
            this._menuAction3});
			this._contextMenu.Name = "_contextMenu";
			this._contextMenu.Size = new System.Drawing.Size(119, 76);
			this._contextMenu.Closed += new System.Windows.Forms.ToolStripDropDownClosedEventHandler(this.OnContextMenuClosed);
			// 
			// _menuAction1
			// 
			this._menuAction1.Name = "_menuAction1";
			this._menuAction1.Size = new System.Drawing.Size(118, 22);
			this._menuAction1.Text = "Action 1";
			// 
			// _menuAction2
			// 
			this._menuAction2.Name = "_menuAction2";
			this._menuAction2.Size = new System.Drawing.Size(118, 22);
			this._menuAction2.Text = "Action 2";
			// 
			// _menuSep
			// 
			this._menuSep.Name = "_menuSep";
			this._menuSep.Size = new System.Drawing.Size(115, 6);
			// 
			// _menuAction3
			// 
			this._menuAction3.Name = "_menuAction3";
			this._menuAction3.Size = new System.Drawing.Size(118, 22);
			this._menuAction3.Text = "Action 3";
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
			this.Text = "MindFusion.Scheduling Sample: Highlighting";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._calendar)).EndInit();
			this._mainMenu.ResumeLayout(false);
			this._mainMenu.PerformLayout();
			this._contextMenu.ResumeLayout(false);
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
		private System.Windows.Forms.ContextMenuStrip _contextMenu;
		private System.Windows.Forms.ToolStripMenuItem _menuAction1;
		private System.Windows.Forms.ToolStripMenuItem _menuAction2;
		private System.Windows.Forms.ToolStripMenuItem _menuAction3;
		private System.Windows.Forms.ToolStripMenuItem _menuView;
		private System.Windows.Forms.ToolStripMenuItem _menuSingleMonth;
		private System.Windows.Forms.ToolStripMenuItem _menuTimetable;
		private System.Windows.Forms.ToolStripMenuItem _menuResource;
		private System.Windows.Forms.ToolStripMenuItem _menuPosition;
		private System.Windows.Forms.ToolStripMenuItem _menuAtCursor;
		private System.Windows.Forms.ToolStripMenuItem _menuAtCellBorder;
		private System.Windows.Forms.ToolStripSeparator _menuSep;
	}
}
