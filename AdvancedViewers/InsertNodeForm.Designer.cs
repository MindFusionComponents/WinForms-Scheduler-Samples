//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.AdvancedViewers
{
	partial class InsertNodeForm
	{
		private System.Windows.Forms.Label _lbText;
		private System.Windows.Forms.TextBox _tbText;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InsertNodeForm));
			this._lbText = new System.Windows.Forms.Label();
			this._tbText = new System.Windows.Forms.TextBox();
			this._btnOK = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// _lbText
			// 
			this._lbText.Location = new System.Drawing.Point(8, 24);
			this._lbText.Name = "_lbText";
			this._lbText.Size = new System.Drawing.Size(64, 16);
			this._lbText.TabIndex = 0;
			this._lbText.Text = "Node text:";
			// 
			// _tbText
			// 
			this._tbText.Location = new System.Drawing.Point(72, 22);
			this._tbText.Name = "_tbText";
			this._tbText.Size = new System.Drawing.Size(200, 20);
			this._tbText.TabIndex = 1;
			// 
			// _btnOK
			// 
			this._btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this._btnOK.Location = new System.Drawing.Point(64, 56);
			this._btnOK.Name = "_btnOK";
			this._btnOK.Size = new System.Drawing.Size(72, 23);
			this._btnOK.TabIndex = 2;
			this._btnOK.Text = "OK";
			// 
			// _btnCancel
			// 
			this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this._btnCancel.Location = new System.Drawing.Point(144, 56);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(72, 23);
			this._btnCancel.TabIndex = 3;
			this._btnCancel.Text = "Cancel";
			// 
			// InsertNodeForm
			// 
			this.AcceptButton = this._btnOK;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(280, 96);
			this.Controls.Add(this._btnCancel);
			this.Controls.Add(this._btnOK);
			this.Controls.Add(this._tbText);
			this.Controls.Add(this._lbText);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "InsertNodeForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Insert Node";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion
	}
}
