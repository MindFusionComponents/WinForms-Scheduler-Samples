namespace ScheduleDB
{
	partial class MainForm
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.calendar = new MindFusion.Scheduling.WinForms.Calendar();
			((System.ComponentModel.ISupportInitialize)(this.calendar)).BeginInit();
			this.SuspendLayout();
			// 
			// calendar
			// 
			this.calendar.CurrentView = MindFusion.Scheduling.WinForms.CalendarView.Timetable;
			this.calendar.Date = new System.DateTime(2023, 4, 7, 0, 0, 0, 0);
			this.calendar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.calendar.EndDate = new System.DateTime(2023, 5, 7, 0, 0, 0, 0);
			this.calendar.LicenseKey = null;
			this.calendar.Location = new System.Drawing.Point(0, 0);
			this.calendar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.calendar.Name = "calendar";
			this.calendar.Size = new System.Drawing.Size(784, 488);
			this.calendar.TabIndex = 0;
			this.calendar.ItemClick += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemMouseEventArgs>(this.calendar_ItemClick);
			this.calendar.ItemDeleted += new System.EventHandler<MindFusion.Scheduling.ItemEventArgs>(this.OnCalendarItemDeleted);
			this.calendar.ItemCreated += new System.EventHandler<MindFusion.Scheduling.ItemEventArgs>(this.OnCalendarItemCreated);
			this.calendar.ItemModified += new System.EventHandler<MindFusion.Scheduling.WinForms.ItemModifiedEventArgs>(this.OnCalendarItemModified);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(784, 488);
			this.Controls.Add(this.calendar);
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "MainForm";
			this.Text = "MindFusion.Scheduling Sample: ScheduleDB";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.OnFormClosed);
			((System.ComponentModel.ISupportInitialize)(this.calendar)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private MindFusion.Scheduling.WinForms.Calendar calendar;
	}
}