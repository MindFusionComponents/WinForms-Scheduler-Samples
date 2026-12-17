//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.AdvancedViewers
{
	/// <summary>
	/// Summary description for InsertNodeForm.
	/// </summary>
	public partial class InsertNodeForm : System.Windows.Forms.Form
	{
		/// <summary>
		/// Initializes a new instance of the InsertNodeForm class.
		/// </summary>
		public InsertNodeForm()
		{
			InitializeComponent();
		}


		public string NodeText
		{
			get { return _tbText.Text; }
		}
	}
}
