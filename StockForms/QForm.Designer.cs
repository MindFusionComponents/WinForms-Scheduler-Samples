//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.StockForms
{
	partial class QForm
	{
		private System.Windows.Forms.Label _lbQuestion;
		private System.Windows.Forms.RadioButton _rbOccurrence;
		private System.Windows.Forms.RadioButton _rbSeries;
		private System.Windows.Forms.Button _btnOk;
		private System.Windows.Forms.Button _btnCancel;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QForm));
			this._lbQuestion = new System.Windows.Forms.Label();
			this._rbOccurrence = new System.Windows.Forms.RadioButton();
			this._rbSeries = new System.Windows.Forms.RadioButton();
			this._btnOk = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// _lbQuestion
			// 
			this._lbQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
						| System.Windows.Forms.AnchorStyles.Right)));
			this._lbQuestion.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbQuestion.Location = new System.Drawing.Point(8, 24);
			this._lbQuestion.Name = "_lbQuestion";
			this._lbQuestion.Size = new System.Drawing.Size(216, 48);
			this._lbQuestion.TabIndex = 0;
			this._lbQuestion.Text = "This is a recurring event. Do you want to open only this ocurrence or the series?" +
				"";
			// 
			// _rbOccurrence
			// 
			this._rbOccurrence.Checked = true;
			this._rbOccurrence.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._rbOccurrence.Location = new System.Drawing.Point(64, 72);
			this._rbOccurrence.Name = "_rbOccurrence";
			this._rbOccurrence.Size = new System.Drawing.Size(160, 16);
			this._rbOccurrence.TabIndex = 1;
			this._rbOccurrence.TabStop = true;
			this._rbOccurrence.Text = "&Open this occurrence.";
			// 
			// _rbSeries
			// 
			this._rbSeries.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._rbSeries.Location = new System.Drawing.Point(64, 96);
			this._rbSeries.Name = "_rbSeries";
			this._rbSeries.Size = new System.Drawing.Size(160, 16);
			this._rbSeries.TabIndex = 2;
			this._rbSeries.Text = "Open the &series.";
			// 
			// _btnOk
			// 
			this._btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this._btnOk.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnOk.Location = new System.Drawing.Point(41, 144);
			this._btnOk.Name = "_btnOk";
			this._btnOk.Size = new System.Drawing.Size(72, 24);
			this._btnOk.TabIndex = 3;
			this._btnOk.Text = "OK";
			// 
			// _btnCancel
			// 
			this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnCancel.Location = new System.Drawing.Point(121, 144);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(72, 24);
			this._btnCancel.TabIndex = 4;
			this._btnCancel.Text = "Cancel";
			// 
			// QForm
			// 
			this.AcceptButton = this._btnOk;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(234, 183);
			this.Controls.Add(this._btnOk);
			this.Controls.Add(this._rbOccurrence);
			this.Controls.Add(this._lbQuestion);
			this.Controls.Add(this._rbSeries);
			this.Controls.Add(this._btnCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "QForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Open Recurring Item";
			this.ResumeLayout(false);

		}
		#endregion
	}
}
