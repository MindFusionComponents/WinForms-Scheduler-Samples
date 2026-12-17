//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.CustomViewers
{
	partial class ItemForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemForm));
			this._tbHeader = new System.Windows.Forms.TextBox();
			this._tbDescription = new System.Windows.Forms.TextBox();
			this._btnOK = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this._dtStart = new System.Windows.Forms.DateTimePicker();
			this._lblHeader = new System.Windows.Forms.Label();
			this._lblDescription = new System.Windows.Forms.Label();
			this._lbStart = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// _tbHeader
			// 
			this._tbHeader.Location = new System.Drawing.Point(80, 30);
			this._tbHeader.Name = "_tbHeader";
			this._tbHeader.Size = new System.Drawing.Size(200, 20);
			this._tbHeader.TabIndex = 1;
			// 
			// _tbDescription
			// 
			this._tbDescription.Location = new System.Drawing.Point(80, 54);
			this._tbDescription.Multiline = true;
			this._tbDescription.Name = "_tbDescription";
			this._tbDescription.Size = new System.Drawing.Size(200, 50);
			this._tbDescription.TabIndex = 3;
			// 
			// _btnOK
			// 
			this._btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this._btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this._btnOK.Location = new System.Drawing.Point(75, 170);
			this._btnOK.Name = "_btnOK";
			this._btnOK.Size = new System.Drawing.Size(64, 24);
			this._btnOK.TabIndex = 6;
			this._btnOK.Text = "OK";
			this._btnOK.UseVisualStyleBackColor = true;
			// 
			// _btnCancel
			// 
			this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this._btnCancel.Location = new System.Drawing.Point(150, 170);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(64, 23);
			this._btnCancel.TabIndex = 7;
			this._btnCancel.Text = "Cancel";
			this._btnCancel.UseVisualStyleBackColor = true;
			// 
			// _dtStart
			// 
			this._dtStart.CustomFormat = "h:mm tt";
			this._dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this._dtStart.Location = new System.Drawing.Point(80, 118);
			this._dtStart.Name = "_dtStart";
			this._dtStart.ShowUpDown = true;
			this._dtStart.Size = new System.Drawing.Size(88, 20);
			this._dtStart.TabIndex = 5;
			// 
			// _lblHeader
			// 
			this._lblHeader.AutoSize = true;
			this._lblHeader.Location = new System.Drawing.Point(8, 32);
			this._lblHeader.Name = "_lblHeader";
			this._lblHeader.Size = new System.Drawing.Size(45, 13);
			this._lblHeader.TabIndex = 0;
			this._lblHeader.Text = "Header:";
			// 
			// _lblDescription
			// 
			this._lblDescription.AutoSize = true;
			this._lblDescription.Location = new System.Drawing.Point(8, 56);
			this._lblDescription.Name = "_lblDescription";
			this._lblDescription.Size = new System.Drawing.Size(63, 13);
			this._lblDescription.TabIndex = 2;
			this._lblDescription.Text = "Description:";
			// 
			// _lbStart
			// 
			this._lbStart.AutoSize = true;
			this._lbStart.Location = new System.Drawing.Point(8, 120);
			this._lbStart.Name = "_lbStart";
			this._lbStart.Size = new System.Drawing.Size(54, 13);
			this._lbStart.TabIndex = 4;
			this._lbStart.Text = "Start time:";
			// 
			// ItemForm
			// 
			this.AcceptButton = this._btnOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(286, 205);
			this.Controls.Add(this._lbStart);
			this.Controls.Add(this._lblDescription);
			this.Controls.Add(this._lblHeader);
			this.Controls.Add(this._dtStart);
			this.Controls.Add(this._btnCancel);
			this.Controls.Add(this._btnOK);
			this.Controls.Add(this._tbDescription);
			this.Controls.Add(this._tbHeader);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ItemForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Add Item";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox _tbHeader;
		private System.Windows.Forms.TextBox _tbDescription;
		private System.Windows.Forms.Button _btnOK;
		private System.Windows.Forms.Button _btnCancel;
		private System.Windows.Forms.DateTimePicker _dtStart;
		private System.Windows.Forms.Label _lblHeader;
		private System.Windows.Forms.Label _lblDescription;
		private System.Windows.Forms.Label _lbStart;
	}
}