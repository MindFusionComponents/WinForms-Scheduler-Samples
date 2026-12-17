//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.StockForms
{
	partial class DForm
	{
		private System.Windows.Forms.Label _lbQuestion;
		private System.Windows.Forms.Button _btnOk;
		private System.Windows.Forms.Button _btnCancel;
		private System.Windows.Forms.RadioButton _rbAll;
		private System.Windows.Forms.RadioButton _rbThisOne;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DForm));
			this._lbQuestion = new System.Windows.Forms.Label();
			this._rbAll = new System.Windows.Forms.RadioButton();
			this._rbThisOne = new System.Windows.Forms.RadioButton();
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
			this._lbQuestion.Text = "Do you want to delete all occurrences of the recurring event, or just this one?";
			// 
			// _rbAll
			// 
			this._rbAll.Checked = true;
			this._rbAll.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._rbAll.Location = new System.Drawing.Point(64, 72);
			this._rbAll.Name = "_rbAll";
			this._rbAll.Size = new System.Drawing.Size(160, 16);
			this._rbAll.TabIndex = 1;
			this._rbAll.TabStop = true;
			this._rbAll.Text = "Delete &all occurrences.";
			// 
			// _rbThisOne
			// 
			this._rbThisOne.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._rbThisOne.Location = new System.Drawing.Point(64, 96);
			this._rbThisOne.Name = "_rbThisOne";
			this._rbThisOne.Size = new System.Drawing.Size(160, 16);
			this._rbThisOne.TabIndex = 2;
			this._rbThisOne.Text = "Delete this &one.";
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
			// DForm
			// 
			this.AcceptButton = this._btnOk;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(234, 183);
			this.Controls.Add(this._btnOk);
			this.Controls.Add(this._rbAll);
			this.Controls.Add(this._lbQuestion);
			this.Controls.Add(this._rbThisOne);
			this.Controls.Add(this._btnCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "DForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Confirm Delete";
			this.ResumeLayout(false);

		}
		#endregion
	}
}
