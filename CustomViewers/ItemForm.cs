//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.CustomViewers
{
	public partial class ItemForm : Form
	{
		public ItemForm()
		{
			InitializeComponent();
		}
		/// <summary>
		/// Gets the text entered for the item header.
		/// </summary>
		public string ItemHeader
		{
			get { return _tbHeader.Text; }
		}

		/// <summary>
		/// Gets the text entered for the item description.
		/// </summary>
		public string ItemDescription
		{
			get { return _tbDescription.Text; }
		}

		/// <summary>
		/// Gets the date entered for the item start.
		/// </summary>
		public DateTime ItemStartTime
		{
			get { return _dtStart.Value; }
		}
	}
}