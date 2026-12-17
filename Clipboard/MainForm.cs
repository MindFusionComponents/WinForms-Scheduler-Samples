//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;


namespace MindFusion.Scheduling.WinForms.Samples.CS.Clipboard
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

			// Setup the dates displayed in the Schedule view
			DateTime today = DateTime.Now.Date;

			_schedule.TimetableSettings.Dates.Clear();
			_schedule.TimetableSettings.Dates.Add(today);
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

		private void _schedule_ItemClick(object sender, MindFusion.Scheduling.WinForms.ItemMouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				// Select the right-clicked item
				_schedule.ItemSelection.Clear();
				_schedule.ItemSelection.Add(e.Item);

				// Remember the item
				_clickedItem = e.Item;

				// Check data availability
				IDataObject data = System.Windows.Forms.Clipboard.GetDataObject();
				_menuPaste.Enabled = data.GetDataPresent(typeof(ItemData));

				// Pop-up the context menu
				Point where = _schedule.PointToClient(Control.MousePosition);
				_menuItem.Show(_schedule, where);
			}
		}

		private void _schedule_DateClick(object sender, MindFusion.Scheduling.WinForms.ResourceDateEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				// Select the right-clicked date
				_schedule.Selection.Set(e.Date, e.Date + _schedule.TimetableSettings.CellTime);

				// Remember the date
				_clickedDate = e.Date;

				// Update the menu
				IDataObject data = System.Windows.Forms.Clipboard.GetDataObject();
				_menuPaste.Enabled = data.GetDataPresent(typeof(ItemData));

				// Pop-up the context menu
				Point where = _schedule.PointToClient(Control.MousePosition);

				_menuCell.Show(_schedule, where);
			}
		}

		private void _menuCopy_Click(object sender, System.EventArgs e)
		{
			// Copy the clicked item
			MemoryStream stream = new MemoryStream();
			BinaryWriter writer = new BinaryWriter(stream);

			_clickedItem.SaveTo(writer, new BinarySerializationContext(_schedule.Schedule));

			writer.Close();

			DataObject data = new DataObject(
				new ItemData(_clickedItem.GetType().FullName, stream.GetBuffer()));
			System.Windows.Forms.Clipboard.SetDataObject(data, true);
		}

		private void _menuPaste_Click(object sender, System.EventArgs e)
		{
			// Check data availability
			IDataObject data = System.Windows.Forms.Clipboard.GetDataObject();
			if (!data.GetDataPresent(typeof(ItemData)))
				return;

			string[] formats = data.GetFormats();
			object oo = data.GetData(formats[0]);
			ItemData itemData = data.GetData(typeof(ItemData)) as ItemData;

			// Create the item
			Item newItem = null;
			if (itemData.Type == "MindFusion.Scheduling.Appointment")
				newItem = new Appointment();

			if (newItem == null)
				return;

			// Deserialize the item
			MemoryStream stream = new MemoryStream(itemData.Data);
			BinaryReader reader = new BinaryReader(stream);

			newItem.LoadFrom(reader, new BinarySerializationContext(_schedule.Schedule));

			reader.Close();

			// Set the appropriate start and end time for the
			// newly created item
			TimeSpan length = newItem.EndTime - newItem.StartTime;
			newItem.StartTime = _clickedDate;
			newItem.EndTime = _clickedDate + length;

			// Ensure the item has unique id
			newItem.Id = Guid.NewGuid().ToString();

			// Add the item to the schedule
			_schedule.Schedule.Items.Add(newItem);
		}

		public string DocumentText
		{
			get { return _lbInfo.DocumentText; }
			set { _lbInfo.DocumentText = value; }
		}


		private string _appPath;
		private Item _clickedItem;
		private DateTime _clickedDate;
	}


	[Serializable]
	public class ItemData
	{
		public ItemData(string type, byte[] data)
		{
			_type = type;
			_data = data;
		}


		public string Type
		{
			get { return _type; }
		}

		public byte[] Data
		{
			get { return _data; }
		}


		private string _type;
		private byte[] _data;
	}
}
