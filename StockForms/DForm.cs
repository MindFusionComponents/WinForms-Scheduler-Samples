//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System ;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.StockForms
{
	/// <summary>
	/// Summary description for DForm.
	/// </summary>
	public partial class DForm : System.Windows.Forms.Form
	{
		/// <summary>
		/// Initializes a new instance of the DForm class.
		/// </summary>
		public DForm()
		{
			InitializeComponent();
		}


		public bool DeleteOccurrence
		{
			get { return _rbThisOne.Checked;	}
		}

		public bool DeleteSeries
		{
			get { return _rbAll.Checked; }
		}
	}
}
