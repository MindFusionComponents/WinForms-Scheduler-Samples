//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Demo
{
	partial class DateRangeDialog
	{
		private System.Windows.Forms.Button _btnOk;
		private System.Windows.Forms.Button _btnCancel;
		private System.Windows.Forms.Label _lbSelect;
		private MindFusion.Scheduling.WinForms.Calendar _calendar;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (components != null)
				{
					components.Dispose();
				}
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DateRangeDialog));
			this._lbSelect = new System.Windows.Forms.Label();
			this._btnOk = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this._calendar = new MindFusion.Scheduling.WinForms.Calendar();
			((System.ComponentModel.ISupportInitialize)(this._calendar)).BeginInit();
			this.SuspendLayout();
			// 
			// _lbSelect
			// 
			this._lbSelect.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbSelect.Location = new System.Drawing.Point(8, 32);
			this._lbSelect.Name = "_lbSelect";
			this._lbSelect.Size = new System.Drawing.Size(88, 16);
			this._lbSelect.TabIndex = 0;
			this._lbSelect.Text = "Select dates:";
			// 
			// _btnOk
			// 
			this._btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this._btnOk.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnOk.Location = new System.Drawing.Point(94, 264);
			this._btnOk.Name = "_btnOk";
			this._btnOk.Size = new System.Drawing.Size(48, 24);
			this._btnOk.TabIndex = 10;
			this._btnOk.Text = "OK";
			// 
			// _btnCancel
			// 
			this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnCancel.Location = new System.Drawing.Point(150, 264);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(48, 24);
			this._btnCancel.TabIndex = 11;
			this._btnCancel.Text = "Cancel";
			// 
			// _calendar
			// 
			this._calendar.CurrentTime = new System.DateTime(2008, 10, 29, 13, 55, 5, 694);
			this._calendar.Date = new System.DateTime(2005, 9, 8, 0, 0, 0, 0);
			this._calendar.DateTimeFormat = ((System.Globalization.DateTimeFormatInfo)(resources.GetObject("_calendar.DateTimeFormat")));
			this._calendar.EndDate = new System.DateTime(2005, 10, 8, 0, 0, 0, 0);
			this._calendar.Location = new System.Drawing.Point(8, 48);
			this._calendar.Name = "_calendar";
			this._calendar.Size = new System.Drawing.Size(272, 192);
			this._calendar.TabIndex = 12;
			// 
			// DateRangeDialog
			// 
			this.AcceptButton = this._btnOk;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(292, 301);
			this.Controls.Add(this._calendar);
			this.Controls.Add(this._btnOk);
			this.Controls.Add(this._lbSelect);
			this.Controls.Add(this._btnCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "DateRangeDialog";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Date Range";
			((System.ComponentModel.ISupportInitialize)(this._calendar)).EndInit();
			this.ResumeLayout(false);

		}
		#endregion
	}
}
