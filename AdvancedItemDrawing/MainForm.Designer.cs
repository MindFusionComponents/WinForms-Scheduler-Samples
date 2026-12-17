//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.AdvancedItemDrawing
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this._pnlInfo = new System.Windows.Forms.Panel();
			this._lbInfo = new System.Windows.Forms.WebBrowser();
			this._pnlMain = new System.Windows.Forms.Panel();
			this.line = new System.Windows.Forms.Label();
			this.pnlOptions = new System.Windows.Forms.Panel();
			this.line3 = new System.Windows.Forms.Label();
			this.line2 = new System.Windows.Forms.Label();
			this.icon5 = new System.Windows.Forms.PictureBox();
			this.icon4 = new System.Windows.Forms.PictureBox();
			this.icon3 = new System.Windows.Forms.PictureBox();
			this.icon2 = new System.Windows.Forms.PictureBox();
			this.icon1 = new System.Windows.Forms.PictureBox();
			this.lbIcon = new System.Windows.Forms.Label();
			this.lbRoundness = new System.Windows.Forms.Label();
			this.trackRoundness = new System.Windows.Forms.TrackBar();
			this.lbTransparency = new System.Windows.Forms.Label();
			this.trackTransparency = new System.Windows.Forms.TrackBar();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemTheme = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemStandard = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemSilver = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemLila = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemBlack = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemDark = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemWindows2003 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemVista = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemLight = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemView = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemSingleMonth = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemList = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemTimetable = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemWeekRange = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this.contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.menuItemContentsImage = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemNone = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemSep = new System.Windows.Forms.ToolStripSeparator();
			this.menuItemTopLeft = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemTop = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemTopRight = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemRight = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemBottomRight = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemBottom = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemBottomLeft = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemLeft = new System.Windows.Forms.ToolStripMenuItem();
			this.calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			this.pnlOptions.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.icon5)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.icon4)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.icon3)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.icon2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.icon1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.trackRoundness)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.trackTransparency)).BeginInit();
			this._mainMenu.SuspendLayout();
			this.contextMenu.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.calendar)).BeginInit();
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
			this._pnlInfo.Size = new System.Drawing.Size(712, 128);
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
			this._lbInfo.Size = new System.Drawing.Size(710, 126);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this.calendar);
			this._pnlMain.Controls.Add(this.line);
			this._pnlMain.Controls.Add(this.pnlOptions);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 156);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(712, 475);
			this._pnlMain.TabIndex = 7;
			// 
			// line
			// 
			this.line.BackColor = System.Drawing.SystemColors.ControlDark;
			this.line.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.line.Location = new System.Drawing.Point(0, 434);
			this.line.Name = "line";
			this.line.Size = new System.Drawing.Size(708, 1);
			this.line.TabIndex = 9;
			// 
			// pnlOptions
			// 
			this.pnlOptions.Controls.Add(this.line3);
			this.pnlOptions.Controls.Add(this.line2);
			this.pnlOptions.Controls.Add(this.icon5);
			this.pnlOptions.Controls.Add(this.icon4);
			this.pnlOptions.Controls.Add(this.icon3);
			this.pnlOptions.Controls.Add(this.icon2);
			this.pnlOptions.Controls.Add(this.icon1);
			this.pnlOptions.Controls.Add(this.lbIcon);
			this.pnlOptions.Controls.Add(this.lbRoundness);
			this.pnlOptions.Controls.Add(this.trackRoundness);
			this.pnlOptions.Controls.Add(this.lbTransparency);
			this.pnlOptions.Controls.Add(this.trackTransparency);
			this.pnlOptions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlOptions.Location = new System.Drawing.Point(0, 435);
			this.pnlOptions.Name = "pnlOptions";
			this.pnlOptions.Size = new System.Drawing.Size(708, 36);
			this.pnlOptions.TabIndex = 8;
			// 
			// line3
			// 
			this.line3.BackColor = System.Drawing.SystemColors.ControlDark;
			this.line3.Location = new System.Drawing.Point(352, 2);
			this.line3.Name = "line3";
			this.line3.Size = new System.Drawing.Size(1, 32);
			this.line3.TabIndex = 10;
			// 
			// line2
			// 
			this.line2.BackColor = System.Drawing.SystemColors.ControlDark;
			this.line2.Location = new System.Drawing.Point(181, 2);
			this.line2.Name = "line2";
			this.line2.Size = new System.Drawing.Size(1, 32);
			this.line2.TabIndex = 10;
			// 
			// icon5
			// 
			this.icon5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.icon5.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.AdvancedItemDrawing.Resources.Icon5;
			this.icon5.Location = new System.Drawing.Point(523, 10);
			this.icon5.Name = "icon5";
			this.icon5.Size = new System.Drawing.Size(16, 16);
			this.icon5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.icon5.TabIndex = 9;
			this.icon5.TabStop = false;
			this.icon5.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnIconMouseDown);
			// 
			// icon4
			// 
			this.icon4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.icon4.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.AdvancedItemDrawing.Resources.Icon4;
			this.icon4.Location = new System.Drawing.Point(501, 10);
			this.icon4.Name = "icon4";
			this.icon4.Size = new System.Drawing.Size(16, 16);
			this.icon4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.icon4.TabIndex = 9;
			this.icon4.TabStop = false;
			this.icon4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnIconMouseDown);
			// 
			// icon3
			// 
			this.icon3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.icon3.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.AdvancedItemDrawing.Resources.Icon3;
			this.icon3.Location = new System.Drawing.Point(479, 10);
			this.icon3.Name = "icon3";
			this.icon3.Size = new System.Drawing.Size(16, 16);
			this.icon3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.icon3.TabIndex = 9;
			this.icon3.TabStop = false;
			this.icon3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnIconMouseDown);
			// 
			// icon2
			// 
			this.icon2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.icon2.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.AdvancedItemDrawing.Resources.Icon2;
			this.icon2.Location = new System.Drawing.Point(457, 10);
			this.icon2.Name = "icon2";
			this.icon2.Size = new System.Drawing.Size(16, 16);
			this.icon2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.icon2.TabIndex = 9;
			this.icon2.TabStop = false;
			this.icon2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnIconMouseDown);
			// 
			// icon1
			// 
			this.icon1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.icon1.Image = global::MindFusion.Scheduling.WinForms.Samples.CS.AdvancedItemDrawing.Resources.Icon1;
			this.icon1.Location = new System.Drawing.Point(435, 10);
			this.icon1.Name = "icon1";
			this.icon1.Size = new System.Drawing.Size(16, 16);
			this.icon1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.icon1.TabIndex = 9;
			this.icon1.TabStop = false;
			this.icon1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnIconMouseDown);
			// 
			// lbIcon
			// 
			this.lbIcon.AutoSize = true;
			this.lbIcon.Location = new System.Drawing.Point(356, 10);
			this.lbIcon.Name = "lbIcon";
			this.lbIcon.Size = new System.Drawing.Size(73, 13);
			this.lbIcon.TabIndex = 8;
			this.lbIcon.Text = "Header icons:";
			// 
			// lbRoundness
			// 
			this.lbRoundness.AutoSize = true;
			this.lbRoundness.Location = new System.Drawing.Point(185, 10);
			this.lbRoundness.Name = "lbRoundness";
			this.lbRoundness.Size = new System.Drawing.Size(64, 13);
			this.lbRoundness.TabIndex = 8;
			this.lbRoundness.Text = "Roundness:";
			// 
			// trackRoundness
			// 
			this.trackRoundness.AutoSize = false;
			this.trackRoundness.Location = new System.Drawing.Point(255, 6);
			this.trackRoundness.Name = "trackRoundness";
			this.trackRoundness.Size = new System.Drawing.Size(95, 20);
			this.trackRoundness.TabIndex = 7;
			this.trackRoundness.Value = 6;
			this.trackRoundness.Scroll += new System.EventHandler(this.trackRoundness_Scroll);
			// 
			// lbTransparency
			// 
			this.lbTransparency.AutoSize = true;
			this.lbTransparency.Location = new System.Drawing.Point(3, 10);
			this.lbTransparency.Name = "lbTransparency";
			this.lbTransparency.Size = new System.Drawing.Size(75, 13);
			this.lbTransparency.TabIndex = 8;
			this.lbTransparency.Text = "Transparency:";
			// 
			// trackTransparency
			// 
			this.trackTransparency.AutoSize = false;
			this.trackTransparency.Location = new System.Drawing.Point(84, 6);
			this.trackTransparency.Name = "trackTransparency";
			this.trackTransparency.Size = new System.Drawing.Size(95, 20);
			this.trackTransparency.TabIndex = 7;
			this.trackTransparency.Value = 10;
			this.trackTransparency.Scroll += new System.EventHandler(this.trackTransparency_Scroll);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 631);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(712, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 152);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(712, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this.menuItemTheme,
            this.menuItemView,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "mainMenu";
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
			// menuItemTheme
			// 
			this.menuItemTheme.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemStandard,
            this.menuItemSilver,
            this.menuItemLila,
            this.menuItemWindows2003,
            this.menuItemVista,
			this.menuItemBlack,
			this.menuItemDark,
			this.menuItemLight});
			this.menuItemTheme.Name = "menuItemTheme";
			this.menuItemTheme.Size = new System.Drawing.Size(56, 20);
			this.menuItemTheme.Text = "&Theme";
			this.menuItemTheme.DropDownOpening += new System.EventHandler(this.menuItemTheme_DropDownOpening);
			// 
			// menuItemStandard
			// 
			this.menuItemStandard.Name = "menuItemStandard";
			this.menuItemStandard.Size = new System.Drawing.Size(147, 22);
			this.menuItemStandard.Text = "&Standard";
			this.menuItemStandard.Click += new System.EventHandler(this.menuItemStandard_Click);
			// 
			// menuItemSilver
			// 
			this.menuItemSilver.Name = "menuItemSilver";
			this.menuItemSilver.Size = new System.Drawing.Size(147, 22);
			this.menuItemSilver.Text = "S&ilver";
			this.menuItemSilver.Click += new System.EventHandler(this.menuItemSilver_Click);
			// 
			// menuItemDark
			// 
			this.menuItemDark.Name = "menuItemDark";
			this.menuItemDark.Size = new System.Drawing.Size(147, 22);
			this.menuItemDark.Text = "&Dark";
			this.menuItemDark.Click += new System.EventHandler(this.menuItemDark_Click);
			// 
			// menuItemBlack
			// 
			this.menuItemBlack.Name = "menuItemBlack";
			this.menuItemBlack.Size = new System.Drawing.Size(147, 22);
			this.menuItemBlack.Text = "&Black";
			this.menuItemBlack.Click += new System.EventHandler(this.menuItemBlack_Click);
			// 
			// menuItemLila
			// 
			this.menuItemLila.Name = "menuItemLila";
			this.menuItemLila.Size = new System.Drawing.Size(147, 22);
			this.menuItemLila.Text = "&Lila";
			this.menuItemLila.Click += new System.EventHandler(this.menuItemLila_Click);
			// 
			// menuItemWindows2003
			// 
			this.menuItemWindows2003.Name = "menuItemWindows2003";
			this.menuItemWindows2003.Size = new System.Drawing.Size(147, 22);
			this.menuItemWindows2003.Text = "&Windows2003";
			this.menuItemWindows2003.Click += new System.EventHandler(this.menuItemWindows2003_Click);
			// 
			// menuItemVista
			// 
			this.menuItemVista.Name = "menuItemVista";
			this.menuItemVista.Size = new System.Drawing.Size(147, 22);
			this.menuItemVista.Text = "&Vista";
			this.menuItemVista.Click += new System.EventHandler(this.menuItemVista_Click);
			// 
			// menuItemLight
			// 
			this.menuItemLight.Name = "menuItemLight";
			this.menuItemLight.Size = new System.Drawing.Size(147, 22);
			this.menuItemLight.Text = "L&ight";
			this.menuItemLight.Click += new System.EventHandler(this.menuItemLight_Click);
			// 
			// menuItemView
			// 
			this.menuItemView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemSingleMonth,
            this.menuItemList,
            this.menuItemTimetable,
            this.menuItemWeekRange});
			this.menuItemView.Name = "menuItemView";
			this.menuItemView.Size = new System.Drawing.Size(44, 20);
			this.menuItemView.Text = "&View";
			this.menuItemView.DropDownOpening += new System.EventHandler(this.menuItemView_DropDownOpening);
			// 
			// menuItemSingleMonth
			// 
			this.menuItemSingleMonth.Name = "menuItemSingleMonth";
			this.menuItemSingleMonth.Size = new System.Drawing.Size(142, 22);
			this.menuItemSingleMonth.Text = "&SingleMonth";
			this.menuItemSingleMonth.Click += new System.EventHandler(this.menuItemSingleMonth_Click);
			// 
			// menuItemList
			// 
			this.menuItemList.Name = "menuItemList";
			this.menuItemList.Size = new System.Drawing.Size(142, 22);
			this.menuItemList.Text = "&List";
			this.menuItemList.Click += new System.EventHandler(this.menuItemList_Click);
			// 
			// menuItemTimetable
			// 
			this.menuItemTimetable.Name = "menuItemTimetable";
			this.menuItemTimetable.Size = new System.Drawing.Size(142, 22);
			this.menuItemTimetable.Text = "&Timetable";
			this.menuItemTimetable.Click += new System.EventHandler(this.menuItemTimetable_Click);
			// 
			// menuItemWeekRange
			// 
			this.menuItemWeekRange.Name = "menuItemWeekRange";
			this.menuItemWeekRange.Size = new System.Drawing.Size(142, 22);
			this.menuItemWeekRange.Text = "&WeekRange";
			this.menuItemWeekRange.Click += new System.EventHandler(this.menuItemWeekRange_Click);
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
			// contextMenu
			// 
			this.contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemContentsImage});
			this.contextMenu.Name = "contextMenu";
			this.contextMenu.Size = new System.Drawing.Size(159, 26);
			// 
			// menuItemContentsImage
			// 
			this.menuItemContentsImage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemNone,
            this.menuItemSep,
            this.menuItemTopLeft,
            this.menuItemTop,
            this.menuItemTopRight,
            this.menuItemRight,
            this.menuItemBottomRight,
            this.menuItemBottom,
            this.menuItemBottomLeft,
            this.menuItemLeft});
			this.menuItemContentsImage.Name = "menuItemContentsImage";
			this.menuItemContentsImage.Size = new System.Drawing.Size(158, 22);
			this.menuItemContentsImage.Text = "Contents Image";
			this.menuItemContentsImage.DropDownOpening += new System.EventHandler(this.menuItemContentsImage_DropDownOpening);
			// 
			// menuItemNone
			// 
			this.menuItemNone.Name = "menuItemNone";
			this.menuItemNone.Size = new System.Drawing.Size(147, 22);
			this.menuItemNone.Text = "None";
			this.menuItemNone.Click += new System.EventHandler(this.menuItemNone_Click);
			// 
			// menuItemSep
			// 
			this.menuItemSep.Name = "menuItemSep";
			this.menuItemSep.Size = new System.Drawing.Size(144, 6);
			// 
			// menuItemTopLeft
			// 
			this.menuItemTopLeft.Name = "menuItemTopLeft";
			this.menuItemTopLeft.Size = new System.Drawing.Size(147, 22);
			this.menuItemTopLeft.Text = "Top-Left";
			this.menuItemTopLeft.Click += new System.EventHandler(this.menuItemTopLeft_Click);
			// 
			// menuItemTop
			// 
			this.menuItemTop.Name = "menuItemTop";
			this.menuItemTop.Size = new System.Drawing.Size(147, 22);
			this.menuItemTop.Text = "Top";
			this.menuItemTop.Click += new System.EventHandler(this.menuItemTop_Click);
			// 
			// menuItemTopRight
			// 
			this.menuItemTopRight.Name = "menuItemTopRight";
			this.menuItemTopRight.Size = new System.Drawing.Size(147, 22);
			this.menuItemTopRight.Text = "Top-Right";
			this.menuItemTopRight.Click += new System.EventHandler(this.menuItemTopRight_Click);
			// 
			// menuItemRight
			// 
			this.menuItemRight.Name = "menuItemRight";
			this.menuItemRight.Size = new System.Drawing.Size(147, 22);
			this.menuItemRight.Text = "Right";
			this.menuItemRight.Click += new System.EventHandler(this.menuItemRight_Click);
			// 
			// menuItemBottomRight
			// 
			this.menuItemBottomRight.Name = "menuItemBottomRight";
			this.menuItemBottomRight.Size = new System.Drawing.Size(147, 22);
			this.menuItemBottomRight.Text = "Bottom-Right";
			this.menuItemBottomRight.Click += new System.EventHandler(this.menuItemBottomRight_Click);
			// 
			// menuItemBottom
			// 
			this.menuItemBottom.Name = "menuItemBottom";
			this.menuItemBottom.Size = new System.Drawing.Size(147, 22);
			this.menuItemBottom.Text = "Bottom";
			this.menuItemBottom.Click += new System.EventHandler(this.menuItemBottom_Click);
			// 
			// menuItemBottomLeft
			// 
			this.menuItemBottomLeft.Name = "menuItemBottomLeft";
			this.menuItemBottomLeft.Size = new System.Drawing.Size(147, 22);
			this.menuItemBottomLeft.Text = "Bottom-Left";
			this.menuItemBottomLeft.Click += new System.EventHandler(this.menuItemBottomLeft_Click);
			// 
			// menuItemLeft
			// 
			this.menuItemLeft.Name = "menuItemLeft";
			this.menuItemLeft.Size = new System.Drawing.Size(147, 22);
			this.menuItemLeft.Text = "Left";
			this.menuItemLeft.Click += new System.EventHandler(this.menuItemLeft_Click);
			// 
			// calendar
			// 
			this.calendar.AllowDrop = true;
			this.calendar.CurrentTime = new System.DateTime(2008, 2, 21, 14, 32, 12, 561);
			this.calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this.calendar.Date = new System.DateTime(2008, 2, 21, 0, 0, 0, 0);
			this.calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.calendar.EndDate = new System.DateTime(2008, 3, 22, 0, 0, 0, 0);
			this.calendar.ItemSettings.HeaderSize = 24;
			this.calendar.ItemSettings.MoveBandSize = 0;
			this.calendar.ItemSettings.Padding = 0;
			this.calendar.ItemSettings.PointedItemStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ItemSettings.PointedItemStyle")));
			this.calendar.ItemSettings.PointedSelectedItemStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ItemSettings.PointedSelectedItemStyle")));
			this.calendar.ItemSettings.ResizeBandSize = 0;
			this.calendar.ItemSettings.SelectedItemStyle = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ItemSettings.SelectedItemStyle")));
			this.calendar.ItemSettings.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
			this.calendar.ItemSettings.ShadowOffset = 3;
			this.calendar.ItemSettings.Size = 24;
			this.calendar.ItemSettings.Style = ((MindFusion.Scheduling.Style)(resources.GetObject("calendar.ItemSettings.Style")));
			this.calendar.ItemSettings.UseExtendedStyles = MindFusion.Scheduling.WinForms.State.Enabled;
			this.calendar.ListViewSettings.CellSettings.HeaderPosition = MindFusion.Scheduling.WinForms.Position.None;
			this.calendar.ListViewSettings.CellSpacing = 0;
			this.calendar.ListViewSettings.CellUnits = MindFusion.Scheduling.WinForms.TimeUnit.Hour;
			this.calendar.ListViewSettings.EnableSnapping = MindFusion.Scheduling.WinForms.State.Disabled;
			this.calendar.ListViewSettings.FreeDrag = MindFusion.Scheduling.WinForms.State.Enabled;
			this.calendar.ListViewSettings.Orientation = MindFusion.Scheduling.WinForms.Orientation.Horizontal;
			this.calendar.ListViewSettings.RotateHeaderTexts = MindFusion.Scheduling.WinForms.State.Disabled;
			this.calendar.ListViewSettings.TitleFormat = "ddd, dd\nHH:mm";
			this.calendar.Location = new System.Drawing.Point(0, 0);
			this.calendar.MonthSettings.DaySettings.HeaderSize = 18;
			this.calendar.Name = "calendar";
			this.calendar.Size = new System.Drawing.Size(708, 434);
			this.calendar.TabIndex = 0;
			this.calendar.Theme = MindFusion.Scheduling.WinForms.ThemeType.Lila;
			this.calendar.TimetableSettings.ShowItemSpans = MindFusion.Scheduling.WinForms.State.Disabled;
			this.calendar.ItemCreated += new System.EventHandler<MindFusion.Scheduling.ItemEventArgs>(this.calendar_ItemCreated);
			this.calendar.DragDrop += new System.Windows.Forms.DragEventHandler(this.calendar_DragDrop);
			this.calendar.ItemClick += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemMouseEventArgs>(this.calendar_ItemClick);
			this.calendar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.calendar_MouseDown);
			this.calendar.DragOver += new System.Windows.Forms.DragEventHandler(this.calendar_DragOver);
			// 
			// MainForm
			// 
			this.ClientSize = new System.Drawing.Size(712, 653);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.IsMdiContainer = true;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MindFusion.Scheduling Sample: Advanced Item Drawing";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			this.pnlOptions.ResumeLayout(false);
			this.pnlOptions.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.icon5)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.icon4)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.icon3)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.icon2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.icon1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.trackRoundness)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.trackTransparency)).EndInit();
			this._mainMenu.ResumeLayout(false);
			this._mainMenu.PerformLayout();
			this.contextMenu.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.calendar)).EndInit();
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
		private System.Windows.Forms.TrackBar trackTransparency;
		private System.Windows.Forms.ToolStripMenuItem menuItemTheme;
		private System.Windows.Forms.ToolStripMenuItem menuItemView;
		private System.Windows.Forms.ToolStripMenuItem menuItemSingleMonth;
		private System.Windows.Forms.ToolStripMenuItem menuItemList;
		private System.Windows.Forms.ToolStripMenuItem menuItemTimetable;
		private System.Windows.Forms.ToolStripMenuItem menuItemWeekRange;
		private System.Windows.Forms.ToolStripMenuItem menuItemStandard;
		private System.Windows.Forms.ToolStripMenuItem menuItemSilver;
		private System.Windows.Forms.ToolStripMenuItem menuItemLila;
		private System.Windows.Forms.ToolStripMenuItem menuItemBlack;
		private System.Windows.Forms.ToolStripMenuItem menuItemDark;
		private System.Windows.Forms.ToolStripMenuItem menuItemWindows2003;
		private System.Windows.Forms.ToolStripMenuItem menuItemVista;
		private System.Windows.Forms.ToolStripMenuItem menuItemLight;
		private System.Windows.Forms.Panel pnlOptions;
		private System.Windows.Forms.Label lbRoundness;
		private System.Windows.Forms.TrackBar trackRoundness;
		private System.Windows.Forms.Label lbTransparency;
		private System.Windows.Forms.PictureBox icon1;
		private System.Windows.Forms.Label lbIcon;
		private System.Windows.Forms.Label line;
		private System.Windows.Forms.PictureBox icon5;
		private System.Windows.Forms.PictureBox icon4;
		private System.Windows.Forms.PictureBox icon3;
		private System.Windows.Forms.PictureBox icon2;
		private System.Windows.Forms.Label line3;
		private System.Windows.Forms.Label line2;
		private System.Windows.Forms.ContextMenuStrip contextMenu;
		private System.Windows.Forms.ToolStripMenuItem menuItemContentsImage;
		private System.Windows.Forms.ToolStripMenuItem menuItemNone;
		private System.Windows.Forms.ToolStripSeparator menuItemSep;
		private System.Windows.Forms.ToolStripMenuItem menuItemTopLeft;
		private System.Windows.Forms.ToolStripMenuItem menuItemTop;
		private System.Windows.Forms.ToolStripMenuItem menuItemTopRight;
		private System.Windows.Forms.ToolStripMenuItem menuItemRight;
		private System.Windows.Forms.ToolStripMenuItem menuItemBottomRight;
		private System.Windows.Forms.ToolStripMenuItem menuItemBottom;
		private System.Windows.Forms.ToolStripMenuItem menuItemBottomLeft;
		private System.Windows.Forms.ToolStripMenuItem menuItemLeft;
	}
}

