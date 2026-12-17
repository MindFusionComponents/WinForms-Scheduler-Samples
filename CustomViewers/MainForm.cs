//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.CustomViewers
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

			MyItem item = new MyItem();
			item.StartTime = new DateTime(2006, 5, 16, 8, 0, 0);
			item.EndTime = new DateTime(2006, 5, 16, 13, 0, 0);
			item.HeaderText = "Gotta go to da doctor";
			item.DescriptionText = "My head is givin' me this terrible feeling every time I start thinkin'.";
			item.Locked = true;
			_calendar.Schedule.Items.Add(item);

			item = new MyItem();
			item.StartTime = new DateTime(2006, 5, 16, 9, 0, 0);
			item.EndTime = new DateTime(2006, 5, 16, 14, 0, 0);
			item.HeaderText = "Should visit me ma";
			item.DescriptionText = "She said to go to pay her a visit after da doctor.";
			item.Locked = true;
			_calendar.Schedule.Items.Add(item);

			_calendar.VScrollPos = 14;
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

		private void button1_Click(object sender, EventArgs e)
		{
			ItemForm form = new ItemForm();

			if (form.ShowDialog(this) == DialogResult.OK)
			{
				string header = form.ItemHeader;
				string description = form.ItemDescription;
				DateTime start = new DateTime(2006, 5, 16) + form.ItemStartTime.TimeOfDay;
				DateTime end = start + TimeSpan.FromHours(5);

				MyItem item = new MyItem();
				item.StartTime = start;
				item.EndTime = end;
				item.HeaderText = header;
				item.DescriptionText = description;
				item.Locked = true;
				_calendar.Schedule.Items.Add(item);
			}
		}


		private string _appPath;
	}

	class LetterViewer : IItemViewer
	{
		static LetterViewer()
		{
			Image = Resource.GetImage("Letter");
		}

		public void Draw(ItemDrawContext context)
		{
			Calendar calendar = context.Calendar;
			MindFusion.Drawing.IGraphics g = context.Graphics;

			Rectangle bounds = context.Bounds;

			if (!context.StartsHere)
			{
				TimetableSettings settings = calendar.TimetableSettings;

				TimeSpan invisible = calendar.GetFirstVisibleDate() - context.Item.StartTime;
				int invisibleCells = (int)Math.Ceiling(invisible.TotalMinutes / settings.CellTime.TotalMinutes);

				int offset = invisibleCells * settings.CellSize;

				bounds.Y -= offset;
				bounds.Height += offset;
			}

			g.DrawImage(Image, bounds.X, bounds.Y);

			RectangleF textBounds = new RectangleF(
				bounds.X + 35,
				bounds.Y + 52,
				135,
				25);

			System.Drawing.Drawing2D.GraphicsState s = g.Save();
			g.TranslateTransform(textBounds.X, textBounds.Y);
			g.RotateTransform(4);
			g.TranslateTransform(-textBounds.X, -textBounds.Y);

			string text = context.Item.StartTime.ToString("h:mm") + "\n" +
				context.Item.HeaderText;

			g.DrawString(text, context.Style.HeaderFont,
				Brushes.Black, textBounds, StringFormat.GenericDefault);

			g.Restore(s);

			RectangleF contentsBounds = new RectangleF(
				bounds.X + 35,
				bounds.Y + 80,
				135,
				140);

			s = g.Save();
			g.TranslateTransform(contentsBounds.X, contentsBounds.Y);
			g.RotateTransform(4);
			g.TranslateTransform(-contentsBounds.X, -contentsBounds.Y);

			g.DrawString(context.Item.DescriptionText, context.Style.Font,
				Brushes.DimGray, contentsBounds, StringFormat.GenericDefault);

			g.Restore(s);
		}


		private static Image Image = null;
	}

	[ItemViewer(typeof(LetterViewer))]
	class MyItem : Appointment
	{
	}
}
