//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.ResourceSchedule
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();

			_appPath = System.IO.Path.GetDirectoryName(Application.ExecutablePath);

			_lbInfo.DocumentText = Properties.Resources.Info;
			_lbInfo.DocumentCompleted += new WebBrowserDocumentCompletedEventHandler(OnDocumentCompleted);

			centered = new StringFormat();
			centered.Alignment = StringAlignment.Center;
			centered.LineAlignment = StringAlignment.Center;

			cleft = new StringFormat();
			cleft.Alignment = StringAlignment.Near;
			cleft.LineAlignment = StringAlignment.Center;

			// Create and add individual resources
			ColorData data = null;
			Resource resource = null;

			resource = new Resource();
			resource.Name = "Helpdesk\nDACH-Ka\nANBE";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.FromArgb(192, 192, 192);
			data.HeaderBack3 = Color.Yellow;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "Installation\nDACH-Ka\nANWIN";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.FromArgb(0, 255, 0);
			data.HeaderBack3 = Color.Yellow;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "Intervention\nDACH-Ka\nJOPU";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.Yellow;
			data.HeaderBack3 = Color.Yellow;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "OFFICE\nDACH-Ka\nTHOWI";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.Red;
			data.HeaderBack3 = Color.Yellow;
			data.HeaderFore1 = Color.White;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "Training\nDACH-Ka\nIMMA";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.FromArgb(255, 0, 255);
			data.HeaderBack3 = Color.Yellow;
			data.HeaderFore1 = Color.White;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "Exhibition\nDACH-Ka\nPreuss";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.FromArgb(0, 0, 255);
			data.HeaderBack3 = Color.FromArgb(0, 255, 255);
			data.HeaderFore1 = Color.White;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "Maintenance\nDACH-Ka\nTimaric";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.FromArgb(51, 153, 102);
			data.HeaderBack3 = Color.FromArgb(0, 255, 255);
			data.HeaderFore1 = Color.White;
			resource.Tag = data;

			resource = new Resource();
			resource.Name = "Hotline\nDACH-Ka\nKubutat";
			calendar.Resources.Add(resource);

			data = new ColorData();
			data.HeaderBack1 = Color.Black;
			data.HeaderBack3 = Color.FromArgb(0, 255, 255);
			data.HeaderFore1 = Color.White;
			resource.Tag = data;

			// Some sample appointments
			Appointment app = null;

			app = new Appointment();
			app.StartTime = new DateTime(2007, 6, 10);
			app.EndTime = new DateTime(2007, 6, 15);
			app.AllDayEvent = true;
			app.HeaderText = "TN014201";
			app.Resources.Add(calendar.Resources[0]);
			app.Style.HeaderBrush = new MindFusion.Drawing.SolidBrush(Color.FromArgb(0, 255, 0));
			app.SelectedStyle.HeaderBrush = new MindFusion.Drawing.SolidBrush(Color.FromArgb(0, 255, 0));
			app.Style.HeaderTextAlignment = MindFusion.Drawing.TextAlignment.TopLeft;
			app.SelectedStyle.HeaderTextAlignment = MindFusion.Drawing.TextAlignment.TopLeft;
			calendar.Schedule.Items.Add(app);

			for (int i = 0; i < 5; i++)
			{
				app = new Appointment();
				app.StartTime = new DateTime(2007, 6, 15 + i);
				app.EndTime = new DateTime(2007, 6, 16 + i);
				app.AllDayEvent = true;
				app.HeaderText = "Holiday";
				app.Resources.Add(calendar.Resources[0]);
				app.Style.HeaderBrush = new MindFusion.Drawing.SolidBrush(Color.FromArgb(255, 0, 0));
				app.SelectedStyle.HeaderBrush = new MindFusion.Drawing.SolidBrush(Color.FromArgb(255, 0, 0));
				app.Style.HeaderTextColor = Color.White;
				app.SelectedStyle.HeaderTextColor = Color.White;
				app.Style.HeaderTextAlignment = MindFusion.Drawing.TextAlignment.TopLeft;
				app.SelectedStyle.HeaderTextAlignment = MindFusion.Drawing.TextAlignment.TopLeft;
				calendar.Schedule.Items.Add(app);
			}

			// etc.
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
			if (e.Element == CustomDrawElements.ResourceViewRowHeader)
			{
				Resource r = e.Resource;
				ColorData c = r.Tag as ColorData;
				Rectangle bds = e.Bounds;
				MindFusion.Drawing.IGraphics g = e.Graphics;

				if (bds.Height == 0)
					return;

				string[] texts = r.Name.Split('\n');
				Rectangle[] bounds = new Rectangle[3];
				bounds[0] = bds;
				bounds[0].Height = bds.Height / 4;
				bounds[1] = bds;
				bounds[1].Y = bounds[0].Y + bounds[0].Height;
				bounds[1].Height = bds.Height / 4;
				bounds[2] = bds;
				bounds[2].Y = bounds[1].Y + bounds[1].Height;
				bounds[2].Height = bds.Height - bounds[2].Y;

				Color[] backs = new Color[3]
				{
					c.HeaderBack1,
					c.HeaderBack2,
					c.HeaderBack3
				};

				Color[] fores = new Color[3]
				{
					c.HeaderFore1,
					c.HeaderFore2,
					c.HeaderFore3
				};

				for (int i = 0; i < 3; i++)
				{
					if (bounds[i].Height == 0)
						continue;

					Brush b = new SolidBrush(backs[i]);
					Brush f = new SolidBrush(fores[i]);

					g.FillRectangle(b, bounds[i]);
					g.DrawString(texts[i], e.Style.HeaderFont, f,
						new RectangleF(bounds[i].X, bounds[i].Y, bounds[i].Width, bounds[i].Height), centered);
					g.DrawLine(Pens.Black, bounds[i].Right - 1, bounds[i].Top,
						bounds[i].Right - 1, bounds[i].Bottom - 1);
					g.DrawLine(Pens.Black, bounds[i].Left, bounds[i].Bottom - 1,
						bounds[i].Right - 1, bounds[i].Bottom - 1);

					f.Dispose();
					b.Dispose();
				}
			}
			else if (e.Element == CustomDrawElements.ResourceViewTimelineCell)
			{
				Rectangle b = e.Bounds;

				string text = e.Text;
				bool isWeek = false;

				CultureInfo culture = calendar.Culture;

				if (e.Text == "Week")
				{
					isWeek = true;
					// Calculate the exact week
					int week = culture.Calendar.GetWeekOfYear(
						e.Date, CalendarWeekRule.FirstDay,
						culture.DateTimeFormat.FirstDayOfWeek);

					text = string.Format("week {0}", week);
				}

				Brush bbrush = Brushes.White;
				if (e.Date == DateTime.Now.Date)
					bbrush = Brushes.Orange;
				else if (e.Date.DayOfWeek == calendar.FirstWeekendDay ||
					IsSecondWeekend(e.Date))
					bbrush = Brushes.Silver;

				e.Graphics.FillRectangle(bbrush, b);
				e.Graphics.DrawLine(Pens.Silver, b.Left, b.Top, b.Left, b.Bottom);

				Brush textBrush = new SolidBrush(e.Style.HeaderTextColor);

				Rectangle textDest = b;

				GraphicsState state = null;
				if (!isWeek)
				{
					textDest = new Rectangle(
						b.X, b.Y,
						b.Height, b.Width);

					// Rotate the text
					state = e.Graphics.Save();

					float off = 0;
					if (textDest.Width > textDest.Height)
						off = (float)Math.Max(textDest.Width, textDest.Height) / 2;
					else
						off = (float)Math.Min(textDest.Width, textDest.Height) / 2;

					e.Graphics.TranslateTransform(textDest.Left + off, textDest.Top + off);
					e.Graphics.RotateTransform(270);
					e.Graphics.TranslateTransform(-textDest.Left - off, -textDest.Top - off);
				}

				e.Graphics.DrawString(text, e.Style.HeaderFont, textBrush,
					new RectangleF(textDest.X, textDest.Y, textDest.Width, textDest.Height), isWeek ? cleft : centered);

				if (!isWeek)
				{
					e.Graphics.Restore(state);
				}

				textBrush.Dispose();
			}
			else if (e.Element == CustomDrawElements.ResourceViewCell)
			{
				if (IsSecondWeekend(e.Date))
				{
					e.Graphics.DrawLine(Pens.Silver,
						e.Bounds.Right - 1, e.Bounds.Top,
						e.Bounds.Right - 1, e.Bounds.Bottom);
				}
			}
			else if (e.Element == CustomDrawElements.ResourceViewItem)
			{
				Rectangle b = e.Bounds;
				Point[] poly = new Point[]
					{
						new Point(b.Right - 8, b.Top + 1),
						new Point(b.Right - 1, b.Top + 1),
						new Point(b.Right - 1, b.Top + 8)
					};

				e.Graphics.FillPolygon(Brushes.Red, poly);
			}
		}

		private void calendar_ItemTooltipDisplaying(object sender, ItemTooltipEventArgs e)
		{
			e.Tooltip = "This is a custom tooltip for item " + e.Item.HeaderText;
		}

		/// <summary>
		/// Checks whether the specified date is the second weekend day.
		/// </summary>
		private bool IsSecondWeekend(DateTime date)
		{
			return date.DayOfWeek == (DayOfWeek)((int)(calendar.FirstWeekendDay + 1) % Enum.GetValues(typeof(DayOfWeek)).Length);
		}


		private string _appPath;
		private StringFormat centered;
		private StringFormat cleft;
	}

	class ColorData
	{
		public ColorData()
		{
			HeaderFore1 = Color.Black;
			HeaderFore2 = Color.Black;
			HeaderFore3 = Color.Black;
			HeaderBack1 = Color.White;
			HeaderBack2 = Color.White;
			HeaderBack3 = Color.White;
		}

		public Color HeaderFore1;
		public Color HeaderBack1;
		public Color HeaderFore2;
		public Color HeaderBack2;
		public Color HeaderFore3;
		public Color HeaderBack3;
	}
}
