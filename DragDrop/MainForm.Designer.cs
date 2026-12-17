//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.DragDrop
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
			this._pnlTip = new System.Windows.Forms.Panel();
			this._lbTip = new System.Windows.Forms.Label();
			this._schedule = new MindFusion.Scheduling.WinForms.Calendar();
			this.line = new System.Windows.Forms.Label();
			this._optionsPanel = new System.Windows.Forms.Panel();
			this._grpMethod = new System.Windows.Forms.GroupBox();
			this._rbMethod1 = new System.Windows.Forms.RadioButton();
			this._rbMethod2 = new System.Windows.Forms.RadioButton();
			this._lbFree = new System.Windows.Forms.Label();
			this._hidden = new System.Windows.Forms.PictureBox();
			this._picFree = new System.Windows.Forms.PictureBox();
			this._picEvent = new System.Windows.Forms.PictureBox();
			this._lbAppointment = new System.Windows.Forms.Label();
			this._lbEvent = new System.Windows.Forms.Label();
			this._picAppointment = new System.Windows.Forms.PictureBox();
			this._lbTask = new System.Windows.Forms.Label();
			this._picTask = new System.Windows.Forms.PictureBox();
			this._statusBar = new System.Windows.Forms.StatusStrip();
			this._pnlSeparator = new System.Windows.Forms.Panel();
			this._mainMenu = new System.Windows.Forms.MenuStrip();
			this._menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this._menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this._menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this._menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this._pnlInfo.SuspendLayout();
			this._pnlMain.SuspendLayout();
			this._pnlTip.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._schedule)).BeginInit();
			this._optionsPanel.SuspendLayout();
			this._grpMethod.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this._hidden)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this._picFree)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this._picEvent)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this._picAppointment)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this._picTask)).BeginInit();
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
			this._pnlInfo.Size = new System.Drawing.Size(488, 64);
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
			this._lbInfo.Size = new System.Drawing.Size(486, 62);
			this._lbInfo.TabIndex = 1;
			// 
			// _pnlMain
			// 
			this._pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this._pnlMain.Controls.Add(this._pnlTip);
			this._pnlMain.Controls.Add(this._schedule);
			this._pnlMain.Controls.Add(this.line);
			this._pnlMain.Controls.Add(this._optionsPanel);
			this._pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this._pnlMain.Location = new System.Drawing.Point(0, 92);
			this._pnlMain.Name = "_pnlMain";
			this._pnlMain.Size = new System.Drawing.Size(488, 498);
			this._pnlMain.TabIndex = 7;
			// 
			// _pnlTip
			// 
			this._pnlTip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this._pnlTip.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this._pnlTip.Controls.Add(this._lbTip);
			this._pnlTip.Location = new System.Drawing.Point(291, 452);
			this._pnlTip.Name = "_pnlTip";
			this._pnlTip.Size = new System.Drawing.Size(40, 16);
			this._pnlTip.TabIndex = 2;
			this._pnlTip.Visible = false;
			// 
			// _lbTip
			// 
			this._lbTip.BackColor = System.Drawing.SystemColors.Info;
			this._lbTip.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this._lbTip.Location = new System.Drawing.Point(1, 1);
			this._lbTip.Name = "_lbTip";
			this._lbTip.Size = new System.Drawing.Size(38, 14);
			this._lbTip.TabIndex = 0;
			this._lbTip.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// _schedule
			// 
			this._schedule.CurrentTime = new System.DateTime(2008, 2, 29, 17, 48, 55, 297);
			this._schedule.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this._schedule.Date = new System.DateTime(2005, 9, 1, 0, 0, 0, 0);
			this._schedule.Dock = System.Windows.Forms.DockStyle.Fill;
			this._schedule.EndDate = new System.DateTime(2005, 10, 1, 0, 0, 0, 0);
			this._schedule.Location = new System.Drawing.Point(0, 0);
			this._schedule.MinItemLength = 5;
			this._schedule.Name = "_schedule";
			this._schedule.Size = new System.Drawing.Size(352, 494);
			this._schedule.TabIndex = 0;
			this._schedule.Theme = MindFusion.Scheduling.WinForms.ThemeType.Windows2003;
			this._schedule.TimetableSettings.ShowPadding = MindFusion.Scheduling.WinForms.State.Disabled;
			this._schedule.DragDrop += new System.Windows.Forms.DragEventHandler(this._schedule_DragDrop);
			this._schedule.DragLeave += new System.EventHandler(this._schedule_DragLeave);
			this._schedule.DragOver += new System.Windows.Forms.DragEventHandler(this._schedule_DragOver);
			// 
			// line
			// 
			this.line.BackColor = System.Drawing.SystemColors.ControlDark;
			this.line.Dock = System.Windows.Forms.DockStyle.Right;
			this.line.Location = new System.Drawing.Point(352, 0);
			this.line.Name = "line";
			this.line.Size = new System.Drawing.Size(1, 494);
			this.line.TabIndex = 7;
			// 
			// _optionsPanel
			// 
			this._optionsPanel.Controls.Add(this._grpMethod);
			this._optionsPanel.Controls.Add(this._lbFree);
			this._optionsPanel.Controls.Add(this._hidden);
			this._optionsPanel.Controls.Add(this._picFree);
			this._optionsPanel.Controls.Add(this._picEvent);
			this._optionsPanel.Controls.Add(this._lbAppointment);
			this._optionsPanel.Controls.Add(this._lbEvent);
			this._optionsPanel.Controls.Add(this._picAppointment);
			this._optionsPanel.Controls.Add(this._lbTask);
			this._optionsPanel.Controls.Add(this._picTask);
			this._optionsPanel.Dock = System.Windows.Forms.DockStyle.Right;
			this._optionsPanel.Location = new System.Drawing.Point(353, 0);
			this._optionsPanel.Name = "_optionsPanel";
			this._optionsPanel.Size = new System.Drawing.Size(131, 494);
			this._optionsPanel.TabIndex = 6;
			// 
			// _grpMethod
			// 
			this._grpMethod.Controls.Add(this._rbMethod1);
			this._grpMethod.Controls.Add(this._rbMethod2);
			this._grpMethod.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._grpMethod.Location = new System.Drawing.Point(9, 9);
			this._grpMethod.Name = "_grpMethod";
			this._grpMethod.Size = new System.Drawing.Size(112, 72);
			this._grpMethod.TabIndex = 5;
			this._grpMethod.TabStop = false;
			this._grpMethod.Text = "Drag Method";
			// 
			// _rbMethod1
			// 
			this._rbMethod1.Checked = true;
			this._rbMethod1.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._rbMethod1.Location = new System.Drawing.Point(8, 24);
			this._rbMethod1.Name = "_rbMethod1";
			this._rbMethod1.Size = new System.Drawing.Size(88, 16);
			this._rbMethod1.TabIndex = 0;
			this._rbMethod1.TabStop = true;
			this._rbMethod1.Text = "Method #1";
			// 
			// _rbMethod2
			// 
			this._rbMethod2.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._rbMethod2.Location = new System.Drawing.Point(8, 48);
			this._rbMethod2.Name = "_rbMethod2";
			this._rbMethod2.Size = new System.Drawing.Size(88, 16);
			this._rbMethod2.TabIndex = 0;
			this._rbMethod2.Text = "Method #2";
			// 
			// _lbFree
			// 
			this._lbFree.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this._lbFree.Location = new System.Drawing.Point(9, 388);
			this._lbFree.Name = "_lbFree";
			this._lbFree.Size = new System.Drawing.Size(112, 16);
			this._lbFree.TabIndex = 3;
			this._lbFree.Text = "Free";
			this._lbFree.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// _hidden
			// 
			this._hidden.Image = ((System.Drawing.Image)(resources.GetObject("_hidden.Image")));
			this._hidden.Location = new System.Drawing.Point(97, 483);
			this._hidden.Name = "_hidden";
			this._hidden.Size = new System.Drawing.Size(24, 24);
			this._hidden.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this._hidden.TabIndex = 4;
			this._hidden.TabStop = false;
			this._hidden.Visible = false;
			// 
			// _picFree
			// 
			this._picFree.Image = ((System.Drawing.Image)(resources.GetObject("_picFree.Image")));
			this._picFree.Location = new System.Drawing.Point(41, 337);
			this._picFree.Name = "_picFree";
			this._picFree.Size = new System.Drawing.Size(48, 48);
			this._picFree.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this._picFree.TabIndex = 2;
			this._picFree.TabStop = false;
			this._picFree.MouseDown += new System.Windows.Forms.MouseEventHandler(this._picFree_MouseDown);
			// 
			// _picEvent
			// 
			this._picEvent.Image = ((System.Drawing.Image)(resources.GetObject("_picEvent.Image")));
			this._picEvent.Location = new System.Drawing.Point(41, 257);
			this._picEvent.Name = "_picEvent";
			this._picEvent.Size = new System.Drawing.Size(48, 48);
			this._picEvent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this._picEvent.TabIndex = 2;
			this._picEvent.TabStop = false;
			this._picEvent.MouseDown += new System.Windows.Forms.MouseEventHandler(this._picEvent_MouseDown);
			// 
			// _lbAppointment
			// 
			this._lbAppointment.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this._lbAppointment.Location = new System.Drawing.Point(9, 148);
			this._lbAppointment.Name = "_lbAppointment";
			this._lbAppointment.Size = new System.Drawing.Size(112, 16);
			this._lbAppointment.TabIndex = 3;
			this._lbAppointment.Text = "Appointment";
			this._lbAppointment.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// _lbEvent
			// 
			this._lbEvent.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this._lbEvent.Location = new System.Drawing.Point(9, 308);
			this._lbEvent.Name = "_lbEvent";
			this._lbEvent.Size = new System.Drawing.Size(112, 16);
			this._lbEvent.TabIndex = 3;
			this._lbEvent.Text = "Event";
			this._lbEvent.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// _picAppointment
			// 
			this._picAppointment.Image = ((System.Drawing.Image)(resources.GetObject("_picAppointment.Image")));
			this._picAppointment.Location = new System.Drawing.Point(41, 97);
			this._picAppointment.Name = "_picAppointment";
			this._picAppointment.Size = new System.Drawing.Size(48, 48);
			this._picAppointment.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this._picAppointment.TabIndex = 2;
			this._picAppointment.TabStop = false;
			this._picAppointment.MouseDown += new System.Windows.Forms.MouseEventHandler(this._picAppointment_MouseDown);
			// 
			// _lbTask
			// 
			this._lbTask.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this._lbTask.Location = new System.Drawing.Point(9, 228);
			this._lbTask.Name = "_lbTask";
			this._lbTask.Size = new System.Drawing.Size(112, 16);
			this._lbTask.TabIndex = 3;
			this._lbTask.Text = "Task";
			this._lbTask.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// _picTask
			// 
			this._picTask.Image = ((System.Drawing.Image)(resources.GetObject("_picTask.Image")));
			this._picTask.Location = new System.Drawing.Point(41, 177);
			this._picTask.Name = "_picTask";
			this._picTask.Size = new System.Drawing.Size(48, 48);
			this._picTask.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this._picTask.TabIndex = 2;
			this._picTask.TabStop = false;
			this._picTask.MouseDown += new System.Windows.Forms.MouseEventHandler(this._picTask_MouseDown);
			// 
			// _statusBar
			// 
			this._statusBar.Location = new System.Drawing.Point(0, 590);
			this._statusBar.Name = "_statusBar";
			this._statusBar.Size = new System.Drawing.Size(488, 22);
			this._statusBar.TabIndex = 11;
			// 
			// _pnlSeparator
			// 
			this._pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
			this._pnlSeparator.Location = new System.Drawing.Point(0, 88);
			this._pnlSeparator.Name = "_pnlSeparator";
			this._pnlSeparator.Size = new System.Drawing.Size(488, 4);
			this._pnlSeparator.TabIndex = 8;
			// 
			// _mainMenu
			// 
			this._mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuFile,
            this._menuHelp});
			this._mainMenu.Location = new System.Drawing.Point(0, 0);
			this._mainMenu.Name = "_mainMenu";
			this._mainMenu.Size = new System.Drawing.Size(488, 24);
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
			this.ClientSize = new System.Drawing.Size(488, 612);
			this.Controls.Add(this._pnlMain);
			this.Controls.Add(this._pnlSeparator);
			this.Controls.Add(this._pnlInfo);
			this.Controls.Add(this._mainMenu);
			this.Controls.Add(this._statusBar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: Drag & Drop";
			this._pnlInfo.ResumeLayout(false);
			this._pnlMain.ResumeLayout(false);
			this._pnlTip.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._schedule)).EndInit();
			this._optionsPanel.ResumeLayout(false);
			this._optionsPanel.PerformLayout();
			this._grpMethod.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this._hidden)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this._picFree)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this._picEvent)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this._picAppointment)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this._picTask)).EndInit();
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
		private System.Windows.Forms.PictureBox _picAppointment;
		private System.Windows.Forms.Label _lbAppointment;
		private System.Windows.Forms.PictureBox _hidden;
		private System.Windows.Forms.PictureBox _picTask;
		private System.Windows.Forms.Label _lbTask;
		private System.Windows.Forms.Label _lbEvent;
		private System.Windows.Forms.PictureBox _picEvent;
		private System.Windows.Forms.PictureBox _picFree;
		private System.Windows.Forms.Label _lbFree;
		private System.Windows.Forms.Panel _pnlTip;
		private System.Windows.Forms.GroupBox _grpMethod;
		private System.Windows.Forms.RadioButton _rbMethod1;
		private System.Windows.Forms.RadioButton _rbMethod2;
		private System.Windows.Forms.Panel _optionsPanel;
		private System.Windows.Forms.Label line;
		private System.Windows.Forms.Label _lbTip;
	}
}
