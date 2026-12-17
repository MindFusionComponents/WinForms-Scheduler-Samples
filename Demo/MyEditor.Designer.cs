//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//


namespace MindFusion.Scheduling.WinForms.Samples.CS.Demo
{
	partial class MyEditor
	{
		private System.Windows.Forms.TextBox _textHeader;
		private System.Windows.Forms.TextBox _textDescription;
		private System.Windows.Forms.Label _labelHeader;
		private System.Windows.Forms.Button _btnOk;
		private System.Windows.Forms.Button _btnCancel;
		private System.Windows.Forms.Label _frame;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label _labelDescription;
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

		#region Component Designer generated code
		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this._textHeader = new System.Windows.Forms.TextBox();
			this._textDescription = new System.Windows.Forms.TextBox();
			this._labelHeader = new System.Windows.Forms.Label();
			this._btnOk = new System.Windows.Forms.Button();
			this._btnCancel = new System.Windows.Forms.Button();
			this._frame = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this._labelDescription = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// _textHeader
			// 
			this._textHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
				| System.Windows.Forms.AnchorStyles.Right)));
			this._textHeader.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this._textHeader.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this._textHeader.Location = new System.Drawing.Point(3, 3);
			this._textHeader.Name = "_textHeader";
			this._textHeader.Size = new System.Drawing.Size(146, 14);
			this._textHeader.TabIndex = 0;
			this._textHeader.Text = "";
			this._textHeader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// _textDescription
			// 
			this._textDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
				| System.Windows.Forms.AnchorStyles.Left)
				| System.Windows.Forms.AnchorStyles.Right)));
			this._textDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this._textDescription.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this._textDescription.Location = new System.Drawing.Point(3, 20);
			this._textDescription.Multiline = true;
			this._textDescription.Name = "_textDescription";
			this._textDescription.Size = new System.Drawing.Size(122, 73);
			this._textDescription.TabIndex = 1;
			this._textDescription.Text = "";
			// 
			// _labelHeader
			// 
			this._labelHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
				| System.Windows.Forms.AnchorStyles.Right)));
			this._labelHeader.BackColor = System.Drawing.SystemColors.ControlDark;
			this._labelHeader.Location = new System.Drawing.Point(2, 2);
			this._labelHeader.Name = "_labelHeader";
			this._labelHeader.Size = new System.Drawing.Size(148, 16);
			this._labelHeader.TabIndex = 2;
			// 
			// _btnOk
			// 
			this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this._btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this._btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this._btnOk.Location = new System.Drawing.Point(127, 19);
			this._btnOk.Name = "_btnOk";
			this._btnOk.Size = new System.Drawing.Size(23, 23);
			this._btnOk.TabIndex = 2;
			this._btnOk.Text = "OK";
			this._btnOk.Click += new System.EventHandler(this._btnOk_Click);
			// 
			// _btnCancel
			// 
			this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this._btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));
			this._btnCancel.Location = new System.Drawing.Point(127, 43);
			this._btnCancel.Name = "_btnCancel";
			this._btnCancel.Size = new System.Drawing.Size(23, 23);
			this._btnCancel.TabIndex = 3;
			this._btnCancel.Text = "X";
			this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
			// 
			// _frame
			// 
			this._frame.BackColor = System.Drawing.Color.MediumSlateBlue;
			this._frame.Dock = System.Windows.Forms.DockStyle.Fill;
			this._frame.Location = new System.Drawing.Point(0, 0);
			this._frame.Name = "_frame";
			this._frame.Size = new System.Drawing.Size(152, 96);
			this._frame.TabIndex = 5;
			// 
			// label1
			// 
			this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
				| System.Windows.Forms.AnchorStyles.Left)
				| System.Windows.Forms.AnchorStyles.Right)));
			this.label1.Location = new System.Drawing.Point(1, 1);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(150, 94);
			this.label1.TabIndex = 6;
			// 
			// _labelDescription
			// 
			this._labelDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
				| System.Windows.Forms.AnchorStyles.Left)
				| System.Windows.Forms.AnchorStyles.Right)));
			this._labelDescription.BackColor = System.Drawing.SystemColors.ControlDark;
			this._labelDescription.Location = new System.Drawing.Point(2, 19);
			this._labelDescription.Name = "_labelDescription";
			this._labelDescription.Size = new System.Drawing.Size(124, 75);
			this._labelDescription.TabIndex = 7;
			// 
			// MyEditor
			// 
			this.Controls.Add(this._btnOk);
			this.Controls.Add(this._textDescription);
			this.Controls.Add(this._textHeader);
			this.Controls.Add(this._labelHeader);
			this.Controls.Add(this._btnCancel);
			this.Controls.Add(this._labelDescription);
			this.Controls.Add(this.label1);
			this.Controls.Add(this._frame);
			this.Name = "MyEditor";
			this.Size = new System.Drawing.Size(152, 96);
			this.ResumeLayout(false);

		}
		#endregion
	}
}
