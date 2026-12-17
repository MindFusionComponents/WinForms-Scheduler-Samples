//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.MultipleGrouping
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
			this._pnlInfo = new System.Windows.Forms.Panel();
			this._lbInfo = new System.Windows.Forms.WebBrowser();
			this._pnlMain = new System.Windows.Forms.Panel();
			this.calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this.panel1 = new System.Windows.Forms.Panel();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.groupby2Resources = new System.Windows.Forms.RadioButton();
			this.groupby2Tasks = new System.Windows.Forms.RadioButton();
			this.groupby2Locations = new System.Windows.Forms.RadioButton();
			this.groupby2Contacts = new System.Windows.Forms.RadioButton();
			this.groupby2None = new System.Windows.Forms.RadioButton();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupby1Resources = new System.Windows.Forms.RadioButton();
			this.groupby1Tasks = new System.Windows.Forms.RadioButton();
			this.groupby1Locations = new System.Windows.Forms.RadioButton();
			this.groupby1Contacts = new System.Windows.Forms.RadioButton();
			this.groupby1None = new System.Windows.Forms.RadioButton();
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
			this.panel1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox1.SuspendLayout();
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
			this._pnlMain.Controls.Add(this.panel1);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(632, 499);
			this._pnlMain.TabIndex = 7;
			// 
			// calendar
			// 
			this.calendar.CurrentTime = new System.DateTime(2008, 3, 4, 14, 26, 2, 942);
			this.calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.ResourceView;
			this.calendar.Date = new System.DateTime(2012, 3, 1, 0, 0, 0, 0);
			this.calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.calendar.EndDate = new System.DateTime(2012, 4, 1, 0, 0, 0, 0);
			this.calendar.Location = new System.Drawing.Point(0, 0);
			this.calendar.Name = "calendar";
			this.calendar.ResourceViewSettings.AllowResizeRowHeaders = MindFusion.Scheduling.WinForms.State.Enabled;
			this.calendar.ResourceViewSettings.RowHeaderSize = 180;
			this.calendar.ResourceViewSettings.ViewStyle = MindFusion.Scheduling.WinForms.ResourceViewStyle.Lanes;
			this.calendar.Size = new System.Drawing.Size(628, 351);
			this.calendar.TabIndex = 0;
			this.calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Light;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.groupBox2);
			this.panel1.Controls.Add(this.groupBox1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new System.Drawing.Point(0, 351);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(628, 144);
			this.panel1.TabIndex = 1;
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.groupby2Resources);
			this.groupBox2.Controls.Add(this.groupby2Tasks);
			this.groupBox2.Controls.Add(this.groupby2Locations);
			this.groupBox2.Controls.Add(this.groupby2Contacts);
			this.groupBox2.Controls.Add(this.groupby2None);
			this.groupBox2.Enabled = false;
			this.groupBox2.Location = new System.Drawing.Point(152, 6);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(136, 128);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Then group by";
			// 
			// groupby2Resources
			// 
			this.groupby2Resources.AutoSize = true;
			this.groupby2Resources.Location = new System.Drawing.Point(6, 103);
			this.groupby2Resources.Name = "groupby2Resources";
			this.groupby2Resources.Size = new System.Drawing.Size(76, 17);
			this.groupby2Resources.TabIndex = 4;
			this.groupby2Resources.Text = "Resources";
			this.groupby2Resources.UseVisualStyleBackColor = true;
			this.groupby2Resources.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby2Tasks
			// 
			this.groupby2Tasks.AutoSize = true;
			this.groupby2Tasks.Location = new System.Drawing.Point(6, 82);
			this.groupby2Tasks.Name = "groupby2Tasks";
			this.groupby2Tasks.Size = new System.Drawing.Size(54, 17);
			this.groupby2Tasks.TabIndex = 5;
			this.groupby2Tasks.Text = "Tasks";
			this.groupby2Tasks.UseVisualStyleBackColor = true;
			this.groupby2Tasks.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby2Locations
			// 
			this.groupby2Locations.AutoSize = true;
			this.groupby2Locations.Location = new System.Drawing.Point(6, 61);
			this.groupby2Locations.Name = "groupby2Locations";
			this.groupby2Locations.Size = new System.Drawing.Size(71, 17);
			this.groupby2Locations.TabIndex = 3;
			this.groupby2Locations.Text = "Locations";
			this.groupby2Locations.UseVisualStyleBackColor = true;
			this.groupby2Locations.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby2Contacts
			// 
			this.groupby2Contacts.AutoSize = true;
			this.groupby2Contacts.Location = new System.Drawing.Point(6, 40);
			this.groupby2Contacts.Name = "groupby2Contacts";
			this.groupby2Contacts.Size = new System.Drawing.Size(67, 17);
			this.groupby2Contacts.TabIndex = 1;
			this.groupby2Contacts.Text = "Contacts";
			this.groupby2Contacts.UseVisualStyleBackColor = true;
			this.groupby2Contacts.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby2None
			// 
			this.groupby2None.AutoSize = true;
			this.groupby2None.Checked = true;
			this.groupby2None.Location = new System.Drawing.Point(6, 19);
			this.groupby2None.Name = "groupby2None";
			this.groupby2None.Size = new System.Drawing.Size(51, 17);
			this.groupby2None.TabIndex = 2;
			this.groupby2None.TabStop = true;
			this.groupby2None.Text = "None";
			this.groupby2None.UseVisualStyleBackColor = true;
			this.groupby2None.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.groupby1Resources);
			this.groupBox1.Controls.Add(this.groupby1Tasks);
			this.groupBox1.Controls.Add(this.groupby1Locations);
			this.groupBox1.Controls.Add(this.groupby1Contacts);
			this.groupBox1.Controls.Add(this.groupby1None);
			this.groupBox1.Location = new System.Drawing.Point(10, 6);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(136, 128);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Group by";
			// 
			// groupby1Resources
			// 
			this.groupby1Resources.AutoSize = true;
			this.groupby1Resources.Location = new System.Drawing.Point(6, 103);
			this.groupby1Resources.Name = "groupby1Resources";
			this.groupby1Resources.Size = new System.Drawing.Size(76, 17);
			this.groupby1Resources.TabIndex = 0;
			this.groupby1Resources.Text = "Resources";
			this.groupby1Resources.UseVisualStyleBackColor = true;
			this.groupby1Resources.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby1Tasks
			// 
			this.groupby1Tasks.AutoSize = true;
			this.groupby1Tasks.Location = new System.Drawing.Point(6, 82);
			this.groupby1Tasks.Name = "groupby1Tasks";
			this.groupby1Tasks.Size = new System.Drawing.Size(54, 17);
			this.groupby1Tasks.TabIndex = 0;
			this.groupby1Tasks.Text = "Tasks";
			this.groupby1Tasks.UseVisualStyleBackColor = true;
			this.groupby1Tasks.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby1Locations
			// 
			this.groupby1Locations.AutoSize = true;
			this.groupby1Locations.Location = new System.Drawing.Point(6, 61);
			this.groupby1Locations.Name = "groupby1Locations";
			this.groupby1Locations.Size = new System.Drawing.Size(71, 17);
			this.groupby1Locations.TabIndex = 0;
			this.groupby1Locations.Text = "Locations";
			this.groupby1Locations.UseVisualStyleBackColor = true;
			this.groupby1Locations.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby1Contacts
			// 
			this.groupby1Contacts.AutoSize = true;
			this.groupby1Contacts.Location = new System.Drawing.Point(6, 40);
			this.groupby1Contacts.Name = "groupby1Contacts";
			this.groupby1Contacts.Size = new System.Drawing.Size(67, 17);
			this.groupby1Contacts.TabIndex = 0;
			this.groupby1Contacts.Text = "Contacts";
			this.groupby1Contacts.UseVisualStyleBackColor = true;
			this.groupby1Contacts.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
			// 
			// groupby1None
			// 
			this.groupby1None.AutoSize = true;
			this.groupby1None.Checked = true;
			this.groupby1None.Location = new System.Drawing.Point(6, 19);
			this.groupby1None.Name = "groupby1None";
			this.groupby1None.Size = new System.Drawing.Size(51, 17);
			this.groupby1None.TabIndex = 0;
			this.groupby1None.TabStop = true;
			this.groupby1None.Text = "None";
			this.groupby1None.UseVisualStyleBackColor = true;
			this.groupby1None.CheckedChanged += new System.EventHandler(this.groupby_CheckedChanged);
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
			this.Text = "MindFusion.Scheduling Sample: Multiple Grouping";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.calendar)).EndInit();
			this.panel1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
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
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.RadioButton groupby1None;
		private System.Windows.Forms.RadioButton groupby1Resources;
		private System.Windows.Forms.RadioButton groupby1Tasks;
		private System.Windows.Forms.RadioButton groupby1Locations;
		private System.Windows.Forms.RadioButton groupby1Contacts;
		private System.Windows.Forms.RadioButton groupby2Resources;
		private System.Windows.Forms.RadioButton groupby2Tasks;
		private System.Windows.Forms.RadioButton groupby2Locations;
		private System.Windows.Forms.RadioButton groupby2Contacts;
		private System.Windows.Forms.RadioButton groupby2None;
	}
}
