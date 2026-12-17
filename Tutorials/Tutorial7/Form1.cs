//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

using MindFusion.Scheduling.Outlook;


namespace MindFusion.Scheduling.WinForms.Samples.CS.Tutorial1
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
		private MindFusion.Scheduling.WinForms.Calendar calendar;
		private System.Windows.Forms.Button _btnImport;
		private System.Windows.Forms.Button _btnExport;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			this.calendar = new MindFusion.Scheduling.WinForms.Calendar();
			this._btnImport = new System.Windows.Forms.Button();
			this._btnExport = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.calendar)).BeginInit();
			this.SuspendLayout();
			// 
			// calendar
			// 
			this.calendar.CurrentTime = new System.DateTime(2008, 10, 29, 14, 4, 1, 744);
			this.calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this.calendar.Date = new System.DateTime(2006, 10, 16, 0, 0, 0, 0);
			this.calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.calendar.EndDate = new System.DateTime(2006, 10, 26, 0, 0, 0, 0);
			this.calendar.Location = new System.Drawing.Point(0, 0);
			this.calendar.Name = "calendar";
			this.calendar.Size = new System.Drawing.Size(292, 273);
			this.calendar.TabIndex = 0;
			this.calendar.TimetableSettings.ShowDayHeader = MindFusion.Scheduling.WinForms.State.Enabled;
			// 
			// _btnImport
			// 
			this._btnImport.Location = new System.Drawing.Point(120, 240);
			this._btnImport.Name = "_btnImport";
			this._btnImport.Size = new System.Drawing.Size(72, 24);
			this._btnImport.TabIndex = 1;
			this._btnImport.Text = "Import";
			this._btnImport.Click += new System.EventHandler(this._btnImport_Click);
			// 
			// _btnExport
			// 
			this._btnExport.Location = new System.Drawing.Point(200, 240);
			this._btnExport.Name = "_btnExport";
			this._btnExport.Size = new System.Drawing.Size(64, 24);
			this._btnExport.TabIndex = 2;
			this._btnExport.Text = "Export";
			this._btnExport.Click += new System.EventHandler(this._btnExport_Click);
			// 
			// Form1
			// 
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.ClientSize = new System.Drawing.Size(292, 273);
			this.Controls.Add(this._btnExport);
			this.Controls.Add(this._btnImport);
			this.Controls.Add(this.calendar);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "Form1";
			this.Text = "Form1";
			((System.ComponentModel.ISupportInitialize)(this.calendar)).EndInit();
			this.ResumeLayout(false);

		}
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}

		private void _btnImport_Click(object sender, System.EventArgs e)
		{
			try
			{
				OutlookImporter importer = new OutlookImporter(calendar.Schedule);
				importer.ImportItems();
			}
			catch (Exception ex)
			{
				// Probably Outlook is not installed
				MessageBox.Show(ex.Message);
			}
		}

		private void _btnExport_Click(object sender, System.EventArgs e)
		{
			try
			{
				OutlookExporter exporter = new OutlookExporter(calendar.Schedule);
				exporter.ExportItems();
			}
			catch (Exception ex)
			{
				// Probably Outlook is not installed
				MessageBox.Show(ex.Message);
			}
		}
	}
}
