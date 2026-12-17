//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.MultipleResourceSelection
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();

			_appPath = System.IO.Path.GetDirectoryName(Application.ExecutablePath);

			_lbInfo.DocumentText = Properties.Resources.Info;
			_lbInfo.DocumentCompleted += new WebBrowserDocumentCompletedEventHandler(OnDocumentCompleted);

			checkedResources = new Hashtable();
			foreach (Resource r in calendar.Schedule.Resources)
				checkedResources.Add(r, false);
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

		private void calendar_Draw(object sender, DrawEventArgs e)
		{
			if (e.Element == CustomDrawElements.ResourceViewCell)
			{
				// Paint this cell only if it belongs to a checked resource
				bool check = (bool)checkedResources[e.Resource];

				if (!check)
					return;

				// Only process non-empty continuous selections
				if (calendar.Selection.IsEmpty)
					return;

				if (calendar.Selection.Ranges.Count > 2)
					return;

				MindFusion.Drawing.IGraphics g = e.Graphics;
				Rectangle b = e.Bounds;
				DateTime start = e.Date + e.StartTime;
				DateTime end = e.Date + e.EndTime;

				Brush brush = new SolidBrush(Color.FromArgb(100, Color.Blue));

				DateTime selStart = (DateTime)calendar.Selection.Ranges[0];
				DateTime selEnd = (DateTime)calendar.Selection.Ranges[1];

				if (selStart <= start && end <= selEnd)
				{
					// The cell is completely contained in the selection
					g.FillRectangle(brush, b);
				}
				else if (start <= selStart && selEnd <= end)
				{
					// The selection is completely contained in the cell
					int width = b.Width;

					double lead = (int)(((double)(selStart - start).Ticks /
						(double)(end - start).Ticks) * width);
					double follow = (int)(((double)(end - selEnd).Ticks /
						(double)(end - start).Ticks) * width);

					Rectangle newb = new Rectangle(
						b.X + (int)lead,
						b.Y,
						b.Width - (int)(lead + follow),
						b.Height);

					g.FillRectangle(brush, newb);
				}
				else if (selStart < start && start < selEnd)
				{
					// The selection starts before this cell and
					// ends within this cell
					int width = b.Width;

					double follow = (int)(((double)(end - selEnd).Ticks /
						(double)(end - start).Ticks) * width);

					Rectangle newb = new Rectangle(
						b.X,
						b.Y,
						b.Width - (int)follow,
						b.Height);

					g.FillRectangle(brush, newb);
				}
				else if (selStart < end && end < selEnd)
				{
					// The selection starts within the cell and
					// ends after the cell
					int width = b.Width;

					double lead = (int)(((double)(selStart - start).Ticks /
						(double)(end - start).Ticks) * width);

					Rectangle newb = new Rectangle(
						b.X + (int)lead,
						b.Y,
						b.Width - (int)lead,
						b.Height);

					g.FillRectangle(brush, newb);
				}
			}
			else if (e.Element == CustomDrawElements.ResourceViewRowHeader)
			{
				// Draw the check/uncheck icon for that row
				MindFusion.Drawing.IGraphics g = e.Graphics;
				Rectangle b = e.Bounds;

				Rectangle dest = new Rectangle(
					b.X + 20, b.Y + 4, 10, 10);

				g.DrawRectangle(Pens.DimGray, dest);

				if ((bool)checkedResources[e.Resource])
				{
					g.DrawLine(Pens.DimGray, b.X + 22, b.Y + 6, b.X + 28, b.Y + 12);
					g.DrawLine(Pens.DimGray, b.X + 28, b.Y + 6, b.X + 22, b.Y + 12);
				}
			}
		}

		private void calendar_ItemCreated(object sender, MindFusion.Scheduling.ItemEventArgs e)
		{
			// Create the corresponding items for the other selected resources
			foreach (Resource r in checkedResources.Keys)
			{
				if (!(bool)checkedResources[r])
					continue;

				// Do not add the item again for the resource
				// it was created for
				if (e.Item.Resources.Contains(r))
					continue;

				e.Item.Resources.Add(r);
			}
		}

		private void calendar_ResourceViewRowHeaderClick(object sender, MindFusion.Scheduling.WinForms.ResourceDateEventArgs e)
		{
			Rectangle b = e.Bounds;
			Rectangle dest = new Rectangle(
				b.X + 20, b.Y + 4, 10, 10);

			Point mouse = calendar.PointToClient(Control.MousePosition);

			if (dest.Contains(mouse))
			{
				checkedResources[e.Resource] = !(bool)checkedResources[e.Resource];
				calendar.Invalidate();
			}
		}


		private string _appPath;
		private Hashtable checkedResources;
	}
}
