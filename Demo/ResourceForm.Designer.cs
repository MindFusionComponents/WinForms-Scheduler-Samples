//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Demo
{
	partial class ResourceForm
	{
		private System.Windows.Forms.Label _lblName;
		private System.Windows.Forms.TextBox _tbName;
		private System.Windows.Forms.Button _btnOK;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResourceForm));
			this._lblName = new System.Windows.Forms.Label();
			this._tbName = new System.Windows.Forms.TextBox();
			this._btnOK = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// _lblName
			// 
			this._lblName.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lblName.Location = new System.Drawing.Point(8, 16);
			this._lblName.Name = "_lblName";
			this._lblName.Size = new System.Drawing.Size(40, 16);
			this._lblName.TabIndex = 0;
			this._lblName.Text = "Name:";
			// 
			// _tbName
			// 
			this._tbName.Location = new System.Drawing.Point(8, 32);
			this._tbName.Name = "_tbName";
			this._tbName.Size = new System.Drawing.Size(264, 20);
			this._tbName.TabIndex = 1;
			// 
			// _btnOK
			// 
			this._btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnOK.Location = new System.Drawing.Point(56, 80);
			this._btnOK.Name = "_btnOK";
			this._btnOK.Size = new System.Drawing.Size(80, 24);
			this._btnOK.TabIndex = 2;
			this._btnOK.Text = "OK";
			// 
			// _btnCancel
			// 
			this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnCancel.Location = new System.Drawing.Point(144, 80);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(80, 24);
			this._btnCancel.TabIndex = 2;
			this._btnCancel.Text = "Cancel";
			// 
			// ResourceForm
			// 
			this.AcceptButton = this._btnOK;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(280, 111);
			this.Controls.Add(this._btnOK);
			this.Controls.Add(this._tbName);
			this.Controls.Add(this._lblName);
			this.Controls.Add(this._btnCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "ResourceForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Add Resource";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion
	}
}
