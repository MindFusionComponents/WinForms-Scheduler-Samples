//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.Demo
{
	/// <summary>
	/// Summary description for ResourceForm.
	/// </summary>
	public partial class ResourceForm : System.Windows.Forms.Form
	{
		/// <summary>
		/// Initializes a new instance of the ResourceForm class.
		/// </summary>
		public ResourceForm()
		{
			InitializeComponent();
		}

		/// <summary>
		/// Gets the entered resource name.
		/// </summary>
		public string ResourceName
		{
			get { return _tbName.Text; }
		}
	}
}
