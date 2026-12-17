//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.ResourceTable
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
			MindFusion.Scheduling.Contact contact1 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact2 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact3 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact4 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact5 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact6 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact7 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact8 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact9 = new MindFusion.Scheduling.Contact();
			MindFusion.Scheduling.Contact contact10 = new MindFusion.Scheduling.Contact();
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
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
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
			this._pnlInfo.Size = new System.Drawing.Size(904, 64);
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
			this._lbInfo.Size = new System.Drawing.Size(902, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this._calendar);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(904, 530);
			this._pnlMain.TabIndex = 7;
			// 
			// _calendar
			// 
			this._calendar.AllowInplaceEdit = false;
			contact1.FirstName = "Mike";
			contact1.Id = "IdMike";
			contact1.Name = "Mike";
			contact2.FirstName = "Greg";
			contact2.Id = "IdGreg";
			contact2.Name = "Greg";
			contact3.FirstName = "Tom";
			contact3.Id = "IdTom";
			contact3.Name = "Tom";
			contact4.FirstName = "Mando";
			contact4.Id = "IdMando";
			contact4.Name = "Mando";
			contact5.FirstName = "Alfredo";
			contact5.Id = "IdAlfredo";
			contact5.Name = "Alfredo";
			contact6.FirstName = "Chuck";
			contact6.Id = "IdChuck";
			contact6.Name = "Chuck";
			contact7.FirstName = "JJ";
			contact7.Id = "IdJJ";
			contact7.Name = "JJ";
			contact8.FirstName = "Luis";
			contact8.Id = "IdLuis";
			contact8.Name = "Luis";
			contact9.FirstName = "Scott";
			contact9.Id = "IdScott";
			contact9.Name = "Scott";
			contact10.FirstName = "Ramon";
			contact10.Id = "IdRamon";
			contact10.Name = "Ramon";
			this._calendar.Contacts.Add(contact1);
			this._calendar.Contacts.Add(contact2);
			this._calendar.Contacts.Add(contact3);
			this._calendar.Contacts.Add(contact4);
			this._calendar.Contacts.Add(contact5);
			this._calendar.Contacts.Add(contact6);
			this._calendar.Contacts.Add(contact7);
			this._calendar.Contacts.Add(contact8);
			this._calendar.Contacts.Add(contact9);
			this._calendar.Contacts.Add(contact10);
			this._calendar.CurrentTime = new System.DateTime(2008, 3, 4, 14, 53, 30, 932);
			this._calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.ResourceView;
			this._calendar.CustomDraw = ((MindFusion.Scheduling.WinForms.CustomDrawElements)((MindFusion.Scheduling.WinForms.CustomDrawElements.ResourceViewRowHeader | MindFusion.Scheduling.WinForms.CustomDrawElements.ResourceViewCellComplete)));
			this._calendar.Date = new System.DateTime(2006, 3, 27, 0, 0, 0, 0);
			this._calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this._calendar.Enabled = false;
			this._calendar.EndDate = new System.DateTime(2006, 4, 1, 0, 0, 0, 0);
			this._calendar.GroupType = MindFusion.Scheduling.WinForms.GroupType.GroupByContacts;
			this._calendar.ItemSettings.SelectedItemStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("_calendar.ItemSettings.SelectedItemStyle")));
			this._calendar.ItemSettings.ShowMoreItemsCue = MindFusion.Scheduling.WinForms.State.Disabled;
			this._calendar.ItemSettings.Spacing = 0;
			this._calendar.ItemSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("_calendar.ItemSettings.Style")));
			this._calendar.Location = new System.Drawing.Point(0, 0);
			this._calendar.Name = "_calendar";
			this._calendar.ResourceViewSettings.BottomTimelineSettings.Format = "ddd (MM/d)";
			this._calendar.ResourceViewSettings.BottomTimelineSettings.Size = 15;
			this._calendar.ResourceViewSettings.BottomTimelineSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("_calendar.ResourceViewSettings.BottomTimelineSettings.Style")));
			this._calendar.ResourceViewSettings.BottomTimelineSettings.TickSize = 15;
			this._calendar.ResourceViewSettings.ExpandableRows = MindFusion.Scheduling.WinForms.State.Disabled;
			this._calendar.ResourceViewSettings.GridStyle = MindFusion.Scheduling.WinForms.LineStyle.Solid;
			this._calendar.ResourceViewSettings.InnerGridStyle = MindFusion.Scheduling.WinForms.LineStyle.Invisible;
			this._calendar.ResourceViewSettings.LaneSize = 16;
			this._calendar.ResourceViewSettings.ScrollStep = System.TimeSpan.Parse("01:00:00");
			this._calendar.ResourceViewSettings.ShowPaddingDates = MindFusion.Scheduling.WinForms.State.Disabled;
			this._calendar.ResourceViewSettings.ShowResourceDuration = MindFusion.Scheduling.WinForms.State.Disabled;
			this._calendar.ResourceViewSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("_calendar.ResourceViewSettings.Style")));
			this._calendar.ResourceViewSettings.Timelines = 1;
			this._calendar.ResourceViewSettings.TimelineScale = 180;
			this._calendar.ResourceViewSettings.ViewStyle = MindFusion.Scheduling.WinForms.ResourceViewStyle.Lanes;
			this._calendar.Size = new System.Drawing.Size(900, 526);
			this._calendar.TabIndex = 0;
			this._calendar.TextRendering = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
			this._calendar.Draw += new System.EventHandler<MindFusion.Scheduling.WinForms.DrawEventArgs>(this.calendar_Draw);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 622);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(904, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(904, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(904, 24);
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
			this.ClientSize = new System.Drawing.Size(904, 644);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Resource Table";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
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

		private MindFusion.Scheduling.WinForms.Calendar _calendar;
	}
}
