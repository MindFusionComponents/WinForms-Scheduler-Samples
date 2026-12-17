//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Resources
{
	partial class ResourceForm
	{
		private System.Windows.Forms.Button _btnOK;
		private System.Windows.Forms.Button _btnCancel;
		private System.Windows.Forms.TextBox _name;
		private System.Windows.Forms.Label _lblFrom;
		private System.Windows.Forms.DateTimePicker _from;
		private System.Windows.Forms.DateTimePicker _fromTime;
		private System.Windows.Forms.DateTimePicker _to;
		private System.Windows.Forms.Label _lblTo;
		private System.Windows.Forms.DateTimePicker _toTime;
		private System.Windows.Forms.Label _lblName;
		private System.Windows.Forms.Label _lblPerson;
		private System.Windows.Forms.ComboBox _person;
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
			this._btnOK = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this._name = new System.Windows.Forms.TextBox();
			this._lblFrom = new System.Windows.Forms.Label();
			this._from = new System.Windows.Forms.DateTimePicker();
			this._fromTime = new System.Windows.Forms.DateTimePicker();
			this._to = new System.Windows.Forms.DateTimePicker();
			this._lblTo = new System.Windows.Forms.Label();
			this._toTime = new System.Windows.Forms.DateTimePicker();
			this._lblName = new System.Windows.Forms.Label();
			this._lblPerson = new System.Windows.Forms.Label();
			this._person = new System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			// 
			// _btnOK
			// 
			this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnOK.Location = new System.Drawing.Point(168, 192);
			this._btnOK.Name = "_btnOK";
			this._btnOK.Size = new System.Drawing.Size(72, 24);
			this._btnOK.TabIndex = 10;
			this._btnOK.Text = "OK";
			this._btnOK.Click += new System.EventHandler(this._btnOK_Click);
			// 
			// _btnCancel
			// 
			this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._btnCancel.Location = new System.Drawing.Point(248, 192);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(72, 24);
			this._btnCancel.TabIndex = 11;
			this._btnCancel.Text = "Cancel";
			// 
			// _name
			// 
			this._name.Location = new System.Drawing.Point(56, 32);
			this._name.Name = "_name";
			this._name.Size = new System.Drawing.Size(264, 20);
			this._name.TabIndex = 1;
			// 
			// _lblFrom
			// 
			this._lblFrom.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lblFrom.Location = new System.Drawing.Point(8, 72);
			this._lblFrom.Name = "_lblFrom";
			this._lblFrom.Size = new System.Drawing.Size(40, 16);
			this._lblFrom.TabIndex = 2;
			this._lblFrom.Text = "From:";
			// 
			// _from
			// 
			this._from.CustomFormat = "MMM d, yyyy";
			this._from.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this._from.Location = new System.Drawing.Point(56, 70);
			this._from.Name = "_from";
			this._from.Size = new System.Drawing.Size(96, 20);
			this._from.TabIndex = 3;
			// 
			// _fromTime
			// 
			this._fromTime.CustomFormat = "hh:mm tt";
			this._fromTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this._fromTime.Location = new System.Drawing.Point(160, 70);
			this._fromTime.Name = "_fromTime";
			this._fromTime.Size = new System.Drawing.Size(96, 20);
			this._fromTime.TabIndex = 4;
			// 
			// _to
			// 
			this._to.CustomFormat = "MMM d, yyyy";
			this._to.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this._to.Location = new System.Drawing.Point(56, 102);
			this._to.Name = "_to";
			this._to.Size = new System.Drawing.Size(96, 20);
			this._to.TabIndex = 6;
			// 
			// _lblTo
			// 
			this._lblTo.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lblTo.Location = new System.Drawing.Point(8, 104);
			this._lblTo.Name = "_lblTo";
			this._lblTo.Size = new System.Drawing.Size(40, 16);
			this._lblTo.TabIndex = 5;
			this._lblTo.Text = "To:";
			// 
			// _toTime
			// 
			this._toTime.CustomFormat = "hh:mm tt";
			this._toTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this._toTime.Location = new System.Drawing.Point(160, 102);
			this._toTime.Name = "_toTime";
			this._toTime.Size = new System.Drawing.Size(96, 20);
			this._toTime.TabIndex = 7;
			// 
			// _lblName
			// 
			this._lblName.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lblName.Location = new System.Drawing.Point(8, 34);
			this._lblName.Name = "_lblName";
			this._lblName.Size = new System.Drawing.Size(40, 16);
			this._lblName.TabIndex = 0;
			this._lblName.Text = "Name:";
			// 
			// _lblPerson
			// 
			this._lblPerson.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this._lblPerson.Location = new System.Drawing.Point(8, 146);
			this._lblPerson.Name = "_lblPerson";
			this._lblPerson.Size = new System.Drawing.Size(48, 16);
			this._lblPerson.TabIndex = 8;
			this._lblPerson.Text = "Person:";
			// 
			// _person
			// 
			this._person.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this._person.Location = new System.Drawing.Point(56, 144);
			this._person.Name = "_person";
			this._person.Size = new System.Drawing.Size(264, 21);
			this._person.TabIndex = 9;
			// 
			// ResourceForm
			// 
			this.AcceptButton = this._btnOK;
			this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
			this.CancelButton = this._btnCancel;
			this.ClientSize = new System.Drawing.Size(328, 223);
			this.Controls.Add(this._person);
			this.Controls.Add(this._from);
			this.Controls.Add(this._lblFrom);
			this.Controls.Add(this._name);
			this.Controls.Add(this._btnCancel);
			this.Controls.Add(this._btnOK);
			this.Controls.Add(this._fromTime);
			this.Controls.Add(this._to);
			this.Controls.Add(this._lblTo);
			this.Controls.Add(this._toTime);
			this.Controls.Add(this._lblName);
			this.Controls.Add(this._lblPerson);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "ResourceForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Add/Edit Resource";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
		#endregion
	}
}
