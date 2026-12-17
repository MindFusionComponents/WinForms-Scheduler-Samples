//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Demo
{
	partial class ContactDialog
	{
		private System.Windows.Forms.Label _lbFirstName;
		private System.Windows.Forms.Label _lbLastName;
		private System.Windows.Forms.TextBox _tbFirstName;
		private System.Windows.Forms.TextBox _tbLastName;
		private System.Windows.Forms.Button _btnOk;
		private System.Windows.Forms.Button _btnCancel;
		private System.Windows.Forms.TextBox _tbAddress;
		private System.Windows.Forms.Label _lbAdress;
		private System.Windows.Forms.TextBox _tbEmail;
		private System.Windows.Forms.Label _lbEmail;
		private System.Windows.Forms.Label _lbPhone;
		private System.Windows.Forms.TextBox _tbPhone;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContactDialog));
			this._lbFirstName = new System.Windows.Forms.Label();
			this._lbLastName = new System.Windows.Forms.Label();
			this._tbFirstName = new System.Windows.Forms.TextBox();
			this._tbLastName = new System.Windows.Forms.TextBox();
			this._btnOk = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this._tbAddress = new System.Windows.Forms.TextBox();
			this._lbAdress = new System.Windows.Forms.Label();
			this._tbEmail = new System.Windows.Forms.TextBox();
			this._lbEmail = new System.Windows.Forms.Label();
			this._lbPhone = new System.Windows.Forms.Label();
			this._tbPhone = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// _lbFirstName
			// 
			this._lbFirstName.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbFirstName.Location = new System.Drawing.Point(8, 32);
			this._lbFirstName.Name = "_lbFirstName";
			this._lbFirstName.Size = new System.Drawing.Size(88, 16);
			this._lbFirstName.TabIndex = 0;
			this._lbFirstName.Text = "First Name:";
			// 
			// _lbLastName
			// 
			this._lbLastName.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbLastName.Location = new System.Drawing.Point(152, 32);
			this._lbLastName.Name = "_lbLastName";
			this._lbLastName.Size = new System.Drawing.Size(88, 16);
			this._lbLastName.TabIndex = 2;
			this._lbLastName.Text = "Last Name:";
			// 
			// _tbFirstName
			// 
			this._tbFirstName.Location = new System.Drawing.Point(8, 48);
			this._tbFirstName.Name = "_tbFirstName";
			this._tbFirstName.Size = new System.Drawing.Size(128, 20);
			this._tbFirstName.TabIndex = 1;
			// 
			// _tbLastName
			// 
			this._tbLastName.Location = new System.Drawing.Point(152, 48);
			this._tbLastName.Name = "_tbLastName";
			this._tbLastName.Size = new System.Drawing.Size(128, 20);
			this._tbLastName.TabIndex = 3;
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
			// _tbAddress
			// 
			this._tbAddress.AcceptsReturn = true;
			this._tbAddress.Location = new System.Drawing.Point(8, 104);
			this._tbAddress.Multiline = true;
			this._tbAddress.Name = "_tbAddress";
			this._tbAddress.Size = new System.Drawing.Size(272, 56);
			this._tbAddress.TabIndex = 5;
			// 
			// _lbAdress
			// 
			this._lbAdress.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbAdress.Location = new System.Drawing.Point(8, 88);
			this._lbAdress.Name = "_lbAdress";
			this._lbAdress.Size = new System.Drawing.Size(88, 16);
			this._lbAdress.TabIndex = 4;
			this._lbAdress.Text = "Address:";
			// 
			// _tbEmail
			// 
			this._tbEmail.Location = new System.Drawing.Point(8, 192);
			this._tbEmail.Name = "_tbEmail";
			this._tbEmail.Size = new System.Drawing.Size(128, 20);
			this._tbEmail.TabIndex = 7;
			// 
			// _lbEmail
			// 
			this._lbEmail.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbEmail.Location = new System.Drawing.Point(8, 176);
			this._lbEmail.Name = "_lbEmail";
			this._lbEmail.Size = new System.Drawing.Size(88, 16);
			this._lbEmail.TabIndex = 6;
			this._lbEmail.Text = "E-mail:";
			// 
			// _lbPhone
			// 
			this._lbPhone.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lbPhone.Location = new System.Drawing.Point(152, 176);
			this._lbPhone.Name = "_lbPhone";
			this._lbPhone.Size = new System.Drawing.Size(88, 16);
			this._lbPhone.TabIndex = 8;
			this._lbPhone.Text = "Phone:";
			// 
			// _tbPhone
			// 
			this._tbPhone.Location = new System.Drawing.Point(152, 192);
			this._tbPhone.Name = "_tbPhone";
			this._tbPhone.Size = new System.Drawing.Size(128, 20);
			this._tbPhone.TabIndex = 9;
			// 
			// ContactDialog
			// 
			this.AcceptButton = this._btnOk;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(292, 301);
			this.Controls.Add(this._btnOk);
			this.Controls.Add(this._tbFirstName);
			this.Controls.Add(this._tbLastName);
			this.Controls.Add(this._tbAddress);
			this.Controls.Add(this._tbEmail);
			this.Controls.Add(this._tbPhone);
			this.Controls.Add(this._lbFirstName);
			this.Controls.Add(this._lbLastName);
			this.Controls.Add(this._btnCancel);
			this.Controls.Add(this._lbAdress);
			this.Controls.Add(this._lbEmail);
			this.Controls.Add(this._lbPhone);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ContactDialog";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Contact Info";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion
	}
}
