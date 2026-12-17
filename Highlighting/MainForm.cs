//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.Highlighting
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

		private void _calendar_DateClick(object sender, ResourceDateEventArgs e)
		{
			if (e.Clicks == 1 && e.Button == MouseButtons.Right)
			{
				DateStyle style = new DateStyle();
				style.From = e.Date;
				style.To = e.Date;
				style.Style = new Style();
				style.Style.Brush = new MindFusion.Drawing.SolidBrush(Color.Yellow);

				_calendar.DayStyles.Add(style);

				_clickedDate = e.Date;
				_clickedResource = e.Resource;

				_calendar.Invalidate();

				if (_menuAtCursor.Checked)
				{
					_contextMenu.Show(_calendar,
						_calendar.PointToClient(Cursor.Position));
				}
				else
				{
					_contextMenu.Show(_calendar,
						new Point(e.Bounds.Left, e.Bounds.Bottom));
				}
			}
		}

		/// <summary>
		/// Handles the Closed event of the context menu.
		/// </summary>
		private void OnContextMenuClosed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			_calendar.DayStyles.Clear();

			_clickedResource = null;
			_clickedDate = DateTime.MinValue;

			_calendar.Invalidate();
		}

		private void _menuSingleMonth_Click(object sender, System.EventArgs e)
		{
			_calendar.CurrentView = CalendarView.SingleMonth;

			_menuSingleMonth.Checked = true;
			_menuTimetable.Checked = false;
			_menuResource.Checked = false;
		}

		private void _menuTimetable_Click(object sender, System.EventArgs e)
		{
			_calendar.CurrentView = CalendarView.Timetable;

			_menuSingleMonth.Checked = false;
			_menuTimetable.Checked = true;
			_menuResource.Checked = false;
		}

		private void _menuResource_Click(object sender, System.EventArgs e)
		{
			_calendar.CurrentView = CalendarView.ResourceView;

			_menuSingleMonth.Checked = false;
			_menuTimetable.Checked = false;
			_menuResource.Checked = true;
		}

		private void _menuAtCursor_Click(object sender, System.EventArgs e)
		{
			_menuAtCursor.Checked = true;
			_menuAtCellBorder.Checked = false;
		}

		private void _menuAtCellBorder_Click(object sender, System.EventArgs e)
		{
			_menuAtCursor.Checked = false;
			_menuAtCellBorder.Checked = true;
		}

		private void _calendar_Draw(object sender, MindFusion.Scheduling.WinForms.DrawEventArgs e)
		{
			if (_clickedDate != DateTime.MinValue && _clickedResource != null)
			{
				if (e.Resource == _clickedResource)
				{
					if (e.Element == CustomDrawElements.ResourceViewCell)
					{
						DateTime from = e.Date + e.StartTime;
						DateTime to = e.Date + e.EndTime;

						if (from <= _clickedDate && _clickedDate <= to)
						{
							Rectangle bounds = e.Bounds;
							bounds.Inflate(-1, -1);
							e.Graphics.FillRectangle(Brushes.Yellow, bounds);
						}
					}
					else if (e.Element == CustomDrawElements.TimetableCell)
					{
						DateTime from = e.Date + e.StartTime;
						DateTime to = e.Date + e.EndTime;

						if (from <= _clickedDate && _clickedDate < to)
						{
							Rectangle bounds = e.Bounds;
							bounds.Inflate(-1, -1);
							e.Graphics.FillRectangle(Brushes.Yellow, bounds);
						}
					}
				}
			}
		}


		private string _appPath;
		private DateTime _clickedDate = DateTime.MinValue;
		private Resource _clickedResource = null;
	}
}
