//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.StockForms
{
	/// <summary>
	/// Summary description for QForm.
	/// </summary>
	public partial class QForm : System.Windows.Forms.Form
	{
		/// <summary>
		/// Initializes a new instance of the QForm class.
		/// </summary>
		public QForm()
		{
			InitializeComponent();
		}


		public bool OpenOccurrence
		{
			get { return _rbOccurrence.Checked;	}
		}

		public bool OpenSeries
		{
			get { return _rbSeries.Checked; }
		}
	}
}
