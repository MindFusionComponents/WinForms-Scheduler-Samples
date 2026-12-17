//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Drawing;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.Sync
{
	/// <summary>
	/// Summary description for MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		/// <summary>
		/// Initializes a new instance of the MainForm class.
		/// </summary>
		public MainForm()
		{
			InitializeComponent();

			_appPath = System.IO.Path.GetDirectoryName(Application.ExecutablePath);

			_lbInfo.DocumentText = Properties.Resources.Info;
			_lbInfo.DocumentCompleted += new WebBrowserDocumentCompletedEventHandler(OnDocumentCompleted);

			_year.MonthRangeSettings.HeaderStyle = MonthRangeHeaderStyles.None;
			_year.MonthSettings.HeaderStyle = MonthHeaderStyles.Title;
			_year.MonthSettings.MainHeaderHeight = 20;
			_year.MonthSettings.DaySettings.HeaderSize = 0;

			_calendar.WeekRangeSettings.HeaderShadowStyle = ShadowStyle.Fading;

			DateTime start = DateTime.Now.Date;
			DateTime end = start + new TimeSpan(365 * TimeSpan.TicksPerDay);

			// Set the date displayed in the calendar
			_calendar.Date = start;
			_calendar.EndDate = end;
			_calendar.AllowInplaceEdit = false;

			// Listen for selection changes in the Calendar
			_calendar.Selection.Changed += new EventHandler(Selection_Changed);

			_yearFormat = new DateStyle();
			_yearFormat.Style = new Style();
			_yearFormat.Style.Brush = new MindFusion.Drawing.SolidBrush(Color.LightSlateGray);
			_yearFormat.Style.HeaderTextColor = Color.Yellow;
			_year.DayStyles.Add(_yearFormat);

			UpdateYearView();
		}

		protected override bool ProcessMnemonic(char charCode)
		{
			// .NET 5 WebBrowser steals focus on each keypress otherwise
			return false;
		}

		private void OnDocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
		{
			if (_lbInfo.Document != null)
			{
				_lbInfo.Document.Click += Document_Click;
				_lbInfo.Document.Body.Style = "font-family: Verdana, Arial, Helvetica, sans-serif; " +
					"font-size: 7.5pt; margin: 2pt; padding: 0pt; background-color: #ffffee; cursor: default;";
			}
		}

		/// <summary>
		/// Handles the Web browser document's Click event.
		/// </summary>
		private void Document_Click(object sender, HtmlElementEventArgs e)
		{
			e.ReturnValue = true;

			HtmlElement pointed = _lbInfo.Document.GetElementFromPoint(e.ClientMousePosition);
			if (pointed == null)
				return;

			if (pointed.TagName.ToLower() == "a")
			{
				string href = pointed.GetAttribute("href").ToLower();
				if (href.StartsWith("help:"))
				{
					string topic = href.Substring(5);
					string helpFile = ResolveHelpPath(_appPath);

					if (System.IO.File.Exists(helpFile))
					{
						Help.ShowHelp(this, helpFile, HelpNavigator.Topic, topic);

						// Prevent link follow
						e.ReturnValue = false;
					}
				}
			}
		}

		private static string ResolveHelpPath(string baseDir)
		{
			string[] helpFiles = new string[]
			{
				"MindFusion.Scheduling.chm",
				"MindFusion WinForms.chm"
			};

			System.IO.DirectoryInfo dirInfo = new System.IO.DirectoryInfo(baseDir);
			int i = 0;
			while (dirInfo != null)
			{
				string helpFile = System.IO.Path.Combine(dirInfo.FullName, helpFiles[i]);
				if (System.IO.File.Exists(helpFile))
					return helpFile;

				i++;
				if (i == helpFiles.Length)
				{
					i = 0;
					dirInfo = dirInfo.Parent;
				}
			}

			return string.Empty;
		}

		private void OnAbout(object sender, System.EventArgs e)
		{
			System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(
				typeof(MindFusion.Scheduling.WinForms.Calendar));

			if (assembly == null)
				return;

			Type aboutFormType = assembly.GetType(
				"MindFusion.Scheduling.WinForms.AboutForm");

			if (aboutFormType == null)
				return;

			((Form)Activator.CreateInstance(aboutFormType)).ShowDialog(this);
		}

		private void OnExit(object sender, System.EventArgs e)
		{
			this.Close();
		}

		private void _calendar_Scroll(object sender, System.EventArgs e)
		{
			// When the contents of the calendar view are scrolled, update the
			// year view
			UpdateYearView();
		}

		private void Selection_Changed(object sender, EventArgs e)
		{
			if (_calendar.Selection.IsEmpty)
				return;

			_year.Selection.Set(
				(DateTime)_calendar.Selection.Ranges[0],
				(DateTime)_calendar.Selection.Ranges[1]);
		}

		private void UpdateYearView()
		{
			DateTime first = _calendar.GetFirstVisibleDate();
			DateTime last = _calendar.GetLastVisibleDate();

			_yearFormat.From = first;
			_yearFormat.To = last;
			_year.Date = first;
		}

		private void _year_DateClick(object sender, MindFusion.Scheduling.WinForms.ResourceDateEventArgs e)
		{
			if (e.Clicks > 1)
			{
				_calendar.EnsureVisible(e.Date);
				_calendar.Invalidate();
				UpdateYearView();
			}
		}


		private string _appPath;
		private DateStyle _yearFormat;
	}
}
