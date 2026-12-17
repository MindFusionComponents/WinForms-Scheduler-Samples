//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;


namespace MindFusion.Scheduling.WinForms.Samples.CS.Demo
{
	/// <summary>
	/// Custom Appointment.
	/// </summary>
	[ItemEditor(typeof(MyEditor))]
	public class MyApp : Appointment
	{
		/// <summary>
		/// Initializes a new instance of MyApp class.
		/// </summary>
		public MyApp()
		{
		}
	}
}
