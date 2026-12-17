using System.Data.SqlClient;
using System.Data.SQLite;

using MindFusion.Scheduling;
using MindFusion.Scheduling.WinForms;


namespace ScheduleDB;

public partial class MainForm : Form
{
	SQLiteConnection databaseConnection;
	string databaseFile = "schedule.db";

	public MainForm()
	{
		InitializeComponent();

		bool existingDatabase = File.Exists(databaseFile);

		databaseConnection = CreateConnection();
		if (databaseConnection == null)
			Close();

		var timetable = calendar.TimetableSettings;
		timetable.Dates.Clear();

		var monday = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);

		for (int i = 0; i <= 20; i++)
		{
			timetable.Dates.Add(
				monday.AddDays(i));
		}
		timetable.VisibleColumns = 7;
		
		timetable.StartTime = 6 * 60;
		timetable.EndTime = 20 * 60;

		if (!existingDatabase)
			InitDatabase();

		LoadSchedule();
	}

	void OnFormClosed(object sender, FormClosedEventArgs e)
	{
		databaseConnection.Close();
	}

	void LoadSchedule()
	{
		List<int> loadedAppointments = new List<int>();
		var startDate = calendar.TimetableSettings.Dates[0];
		var endDate = calendar.TimetableSettings.Dates[calendar.TimetableSettings.Dates.Count - 1].AddDays(1).AddMilliseconds(-1);

		// read contacts
		var readCommand = databaseConnection.CreateCommand();
		readCommand.CommandText = "SELECT * FROM Contacts";

		var dataReader = readCommand.ExecuteReader();
		while (dataReader.Read())
		{
			var contact = new Contact
			{
				Tag = dataReader.GetInt32(0),
				FirstName = dataReader.GetString(1),
				LastName = dataReader.GetString(2),
			};

			calendar.Schedule.Contacts.Add(contact);
			calendar.Contacts.Add(contact);

			// read appointments of current contact
			var readCommand1 = databaseConnection.CreateCommand();
			readCommand1.CommandText = "SELECT * FROM ContactAppointments WHERE ContactId = @Id";
			var args = readCommand1.Parameters;
			args.AddWithValue("Id", (int)contact.Tag);
			var dataReader1 = readCommand1.ExecuteReader();
			while (dataReader1.Read())
			{
				// read appointment data
				var readCommand2 = databaseConnection.CreateCommand();
				readCommand2.CommandText = "SELECT * FROM Appointments WHERE Id = $Id";
				args = readCommand2.Parameters;
				args.AddWithValue("Id", dataReader1.GetInt32(1));
				var dataReader2 = readCommand2.ExecuteReader();
				while (dataReader2.Read())
				{
					var appointmentId = dataReader2.GetInt32(0);
					if (!loadedAppointments.Contains(appointmentId))
					{
						var appointment = new Appointment
						{
							Tag = appointmentId,
							StartTime = dataReader2.GetDateTime(1),
							EndTime = dataReader2.GetDateTime(2),
							HeaderText = dataReader2.GetString(3)
						};
						appointment.Contacts.Add(contact);
						calendar.Schedule.Items.Add(appointment);
						loadedAppointments.Add(appointmentId);

						// read appointment recurrence
						var readCommand3 = databaseConnection.CreateCommand();
						readCommand3.CommandText = "SELECT * FROM Recurrences WHERE AppointmentId = $Id";
						args = readCommand3.Parameters;
						args.AddWithValue("Id", dataReader1.GetInt32(1));
						var dataReader3 = readCommand3.ExecuteReader();
						while (dataReader3.Read())
						{
							Recurrence recurrence = new Recurrence();
							recurrence.Pattern = (RecurrencePattern)dataReader3.GetInt32(1);
							recurrence.Weeks = dataReader3.GetInt32(2);
							recurrence.DaysOfWeek = (DaysOfWeek)dataReader3.GetInt32(3);
							recurrence.StartDate = dataReader3.GetDateTime(4);
							recurrence.RecurrenceEnd = (RecurrenceEnd)dataReader3.GetInt32(5);
							recurrence.EndDate = dataReader3.GetDateTime(6);
							recurrence.NumOccurrences = dataReader3.GetInt32(7);
							appointment.Recurrence = recurrence;

						}

						// read recurrence exceptions
						var readCommand4 = databaseConnection.CreateCommand();
						readCommand4.CommandText = "SELECT * FROM RecurrenceExceptions" +
							" WHERE AppointmentId = $Id";
						args = readCommand4.Parameters;
						args.AddWithValue("Id", dataReader1.GetInt32(1));

						var dataReader4 = readCommand4.ExecuteReader();
						while (dataReader4.Read())
						{
							var masterId = dataReader4.GetInt32(0);
							var masterItem = calendar.Schedule.Items.Where(item => (int)item.Tag == masterId).FirstOrDefault();
							if (masterItem != null)
							{
								appointment.SetOccurrence(masterItem.Recurrence, dataReader4.GetInt32(2));
								masterItem.Recurrence.MarkException(appointment, false);
							}
						}

						// read deleted exceptions
						if (appointment.RecurrenceState == RecurrenceState.Master)
						{
							var reccItems = appointment.Recurrence.GenerateItems(appointment.Recurrence.StartDate, endDate);

							var readCommand5 = databaseConnection.CreateCommand();
							readCommand5.CommandText = "SELECT * FROM RecurrenceExceptions" +
								" WHERE MasterId = $Id AND AppointmentId IS NULL";
							args = readCommand5.Parameters;
							args.AddWithValue("Id", appointmentId);
							var dataReader5 = readCommand5.ExecuteReader();

							while (dataReader5.Read())
							{
								var occIndex = dataReader5.GetInt32(2);
								appointment.Recurrence.MarkException(reccItems[occIndex], true);
							}
						}
					}
					// add contact to a loaded appointment
					else
					{
						var appointment = calendar.Schedule.Items.Where(item => (int)item.Tag == appointmentId).First();
						appointment.Contacts.Add(contact);
					}
				}
			}
		}

		calendar.GroupType = GroupType.GroupByContacts;
	}
	
	void CreateAppointment(Item appointment)
	{
		var insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText =
		@"
			INSERT INTO Appointments (StartTime, EndTime, HeaderText)
			VALUES ($StartTime, $EndTime, $HeaderText)
		";
		var args = insertCommand.Parameters;
		args.AddWithValue("$StartTime", appointment.StartTime);
		args.AddWithValue("$EndTime", appointment.EndTime);
		args.AddWithValue("$HeaderText", appointment.HeaderText);
		insertCommand.ExecuteNonQuery();

		// keep auto-incremented id for future queries
		var idCommand = databaseConnection.CreateCommand();
		idCommand.CommandText = "SELECT last_insert_rowid()";
		var appointmentId = Convert.ToInt32(idCommand.ExecuteScalar());
		appointment.Tag = appointmentId;

		// insert into ContactAppointments
		for (int i = 0; i < appointment.Contacts.Count; i++)
		{
			int contactId = (int)appointment.Contacts[i].Tag;

			insertCommand = databaseConnection.CreateCommand();
			insertCommand.CommandText =
			@"
			INSERT INTO ContactAppointments (ContactId, AppointmentId)
			VALUES ($ContactId, $AppointmentId)
		";
			args = insertCommand.Parameters;
			args.AddWithValue("$ContactId", contactId);
			args.AddWithValue("$AppointmentId", appointmentId);

			insertCommand.ExecuteNonQuery();
		}

	}
	
	void UpdateAppointment(Item appointment, List<Resource> oldContacts, 
		Recurrence oldRecurrence, int oldRecurrenceMaster)
	{
		SQLiteParameterCollection args;

		if (appointment.Tag == null && appointment.RecurrenceState == RecurrenceState.Exception)
		{
			// exception created
			CreateAppointment(appointment);
			oldContacts = new List<Resource>(appointment.Contacts);
			CreateException(appointment);
		}

		if (appointment.Tag != null)
		{
			var updateCommand = databaseConnection.CreateCommand();
			updateCommand.CommandText =
			@"
			UPDATE Appointments
			SET
				StartTime = $StartTime,
				EndTime = $EndTime,
				HeaderText = $HeaderText
			WHERE Id = $Id
		";
			args = updateCommand.Parameters;
			args.AddWithValue("Id", (int)appointment.Tag);
			args.AddWithValue("$StartTime", appointment.StartTime);
			args.AddWithValue("$EndTime", appointment.EndTime);
			args.AddWithValue("$HeaderText", appointment.HeaderText);
			updateCommand.ExecuteNonQuery();

			for (int i = 0; i < appointment.Contacts.Count; i++)
			{
				// contact added
				if (!oldContacts.Contains(appointment.Contacts[i]))
				{
					var insertCommand = databaseConnection.CreateCommand();
					insertCommand.CommandText = @"
				INSERT INTO ContactAppointments (ContactId, AppointmentId)
				VALUES ($ContactId, $AppointmentId)";
					args = insertCommand.Parameters;
					args.AddWithValue("$ContactId", (int)appointment.Contacts[i].Tag);
					args.AddWithValue("$AppointmentId", (int)appointment.Tag);
					insertCommand.ExecuteNonQuery();
				}
			}
			for (int i = 0; i < oldContacts.Count; i++)
			{
				// contact removed
				if (!appointment.Contacts.Contains(oldContacts[i]))
				{
					var deleteCommand = databaseConnection.CreateCommand();
					deleteCommand.CommandText = @"
				DELETE FROM ContactAppointments
				WHERE AppointmentId = $Id
				AND ContactId = $ContactId";
					deleteCommand.Parameters.AddWithValue(
						"Id", (int)appointment.Tag);
					deleteCommand.Parameters.AddWithValue(
						"ContactId", (int)oldContacts[i].Tag);
					deleteCommand.ExecuteNonQuery();
				}
			}

			if (appointment.Recurrence != null)
			{
				// recurrence added
				if (oldRecurrence == null)
				{
					var insertCommand = databaseConnection.CreateCommand();
					insertCommand.CommandText = @"
				INSERT INTO Recurrences (AppointmentId, Pattern, Weeks, DaysOfWeek,
				StartDate, RecurrenceEnd, EndDate, NumOccurrences)
				VALUES ($AppointmentId, $Pattern, $Weeks, $DaysOfWeek,
				$StartDate, $RecurrenceEnd, $EndDate, $NumOccurrences)";
					args = insertCommand.Parameters;
					args.AddWithValue("$AppointmentId", (int)appointment.Tag);
					args.AddWithValue("$Pattern", appointment.Recurrence.Pattern);
					args.AddWithValue("$Weeks", appointment.Recurrence.Weeks);
					args.AddWithValue("$DaysOfWeek", appointment.Recurrence.DaysOfWeek);
					args.AddWithValue("$StartDate", appointment.Recurrence.StartDate);
					args.AddWithValue("$RecurrenceEnd", appointment.Recurrence.RecurrenceEnd);
					args.AddWithValue("$EndDate", appointment.Recurrence.EndDate);
					args.AddWithValue("$NumOccurrences", appointment.Recurrence.NumOccurrences);
					insertCommand.ExecuteNonQuery();
				}
			}
		}

		if (appointment.Recurrence != null && oldRecurrence != null)
		{
			// recurrence deleted		
			if (appointment.Recurrence.Master == null)
			{
				var deleteCommand = databaseConnection.CreateCommand();
				deleteCommand.CommandText = @"
				DELETE FROM Recurrences
				WHERE AppointmentId = $Id";
				deleteCommand.Parameters.AddWithValue("Id", oldRecurrenceMaster);
				deleteCommand.ExecuteNonQuery();

				var deleteCommand1 = databaseConnection.CreateCommand();
				deleteCommand1.CommandText = @"
				DELETE FROM Appointments
				WHERE Id IN 
					(SELECT AppointmentId
					FROM RecurrenceExceptions 
					WHERE MasterId = $Id)";
				deleteCommand1.Parameters.AddWithValue("Id", oldRecurrenceMaster);
				deleteCommand1.ExecuteNonQuery();

				var deleteCommand2 = databaseConnection.CreateCommand();
				deleteCommand2.CommandText = @"
				DELETE FROM RecurrenceExceptions
				WHERE MasterId = $Id";
				deleteCommand2.Parameters.AddWithValue("Id", oldRecurrenceMaster);
				deleteCommand2.ExecuteNonQuery();

				return;
			}
			// recurrence modified
			if (!oldRecurrence.SamePatternAs(appointment.Recurrence))
			{
				var updateCommand = databaseConnection.CreateCommand();
				updateCommand.CommandText = @"
					UPDATE Recurrences
					SET
					Pattern = $Pattern,
					Weeks = $Weeks,
					DaysOfWeek = $DaysOfWeek,
					StartDate = $StartDate,
					RecurrenceEnd = $RecurrenceEnd,
					EndDate = $EndDate,
					NumOccurrences = $NumOccurrences 
					WHERE AppointmentId = $Id";
				args = updateCommand.Parameters;
				args.AddWithValue("Id", (int)appointment.Recurrence.Master.Tag);
				args.AddWithValue("$Pattern", appointment.Recurrence.Pattern);
				args.AddWithValue("$Weeks", appointment.Recurrence.Weeks);
				args.AddWithValue("$DaysOfWeek", appointment.Recurrence.DaysOfWeek);
				args.AddWithValue("$StartDate", appointment.Recurrence.StartDate);
				args.AddWithValue("$RecurrenceEnd", appointment.Recurrence.RecurrenceEnd);
				args.AddWithValue("$EndDate", appointment.Recurrence.EndDate);
				args.AddWithValue("$NumOccurrences", appointment.Recurrence.NumOccurrences);
				updateCommand.ExecuteNonQuery();
			}
			// start/end time changed in RecurrenceForm
			if (appointment.RecurrenceState == RecurrenceState.Occurrence)
			{
				if (appointment.StartTime != appointment.Recurrence.Master.StartTime ||
			appointment.EndTime != appointment.Recurrence.Master.EndTime)
				{
					var updateCommand = databaseConnection.CreateCommand();
					updateCommand.CommandText =
					@"
				UPDATE Appointments
				SET
					StartTime = $StartTime,
					EndTime = $EndTime
				WHERE Id = $Id
				";
					args = updateCommand.Parameters;
					args.AddWithValue("Id", (int)appointment.Recurrence.Master.Tag);
					args.AddWithValue("$StartTime", appointment.Recurrence.Master.StartTime);
					args.AddWithValue("$EndTime", appointment.Recurrence.Master.EndTime);
					updateCommand.ExecuteNonQuery();
				}
			}
		}

	}
	
	void DeleteAppointment(Item appointment)
	{

		if (appointment.RecurrenceState == RecurrenceState.Occurrence)
		{
			CreateException(appointment);
			return;
		}

		if (appointment.RecurrenceState == RecurrenceState.Exception)
			UpdateException(appointment);

		var deleteCommand = databaseConnection.CreateCommand();
		deleteCommand.CommandText =
		@"
			DELETE FROM Appointments
			WHERE Id = $Id
		";
		deleteCommand.Parameters.AddWithValue(
			"Id", (int)appointment.Tag);
		deleteCommand.ExecuteNonQuery();
	}

	void CreateException(Item appointment)
	{
		var insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText = @"
				INSERT INTO RecurrenceExceptions (MasterId, AppointmentId, OccIndex)
				VALUES ($MasterId, $AppointmentId, $OccIndex)";
		var args = insertCommand.Parameters;
		args.AddWithValue("$MasterId", (int)appointment.Recurrence.Master.Tag);
		args.AddWithValue("$AppointmentId", appointment.Tag != null ? (int)appointment.Tag : null);
		args.AddWithValue("$OccIndex", appointment.OccurrenceIndex);
		insertCommand.ExecuteNonQuery();
	}

	void UpdateException(Item appointment)
	{
		var updateCommand = databaseConnection.CreateCommand();
		updateCommand.CommandText =
		@"
			UPDATE RecurrenceExceptions
			SET
				AppointmentId = NULL
			WHERE MasterId = $MasterId
			AND AppointmentId = $AppointmentId
			AND OccIndex = $OccIndex
		";
		var args = updateCommand.Parameters;
		args.AddWithValue("$MasterId", (int)appointment.Recurrence.Master.Tag);
		args.AddWithValue("$AppointmentId", (int)appointment.Tag);
		args.AddWithValue("$OccIndex", appointment.OccurrenceIndex);
		updateCommand.ExecuteNonQuery();
	}

	void OnCalendarItemCreated(object sender, ItemEventArgs e)
	{
		// user created a new appointment in schedule;
		// create corresponding database record
		CreateAppointment(e.Item);
	}

	void OnCalendarItemModified(object sender, ItemModifiedEventArgs e)
	{
		UpdateAppointment(e.Item, 
			(e.ResizeEnd || e.ResizeStart) ? new List<Resource>(e.Item.Contacts) : new List<Resource>(e.OldResources), 
			e.Item.Recurrence, 
			e.Item.Recurrence != null ? (int)e.Item.Recurrence.Master.Tag : 0);
	}

	void OnCalendarItemDeleted(object sender, ItemEventArgs e)
	{
		DeleteAppointment(e.Item);
	}
	
	void InitDatabase()
	{
		CreateTables();
		InsertInitialData();
	}

	void CreateTables()
	{
		var createCommand = databaseConnection.CreateCommand();
		createCommand.CommandText =
			@"
			CREATE TABLE ""Contacts"" (
			""Id""	INTEGER,
			""FirstName""	TEXT,
			""LastName""	TEXT,
			PRIMARY KEY(""Id"" AUTOINCREMENT)
		)";
		createCommand.ExecuteNonQuery();

		createCommand.CommandText =
			@"
			CREATE TABLE ""Appointments"" (
			""Id""	INTEGER,
			""StartTime""	DATETIME,
			""EndTime""	DATETIME,
			""HeaderText""	TEXT,
			PRIMARY KEY(""Id"" AUTOINCREMENT)
		)";
		createCommand.ExecuteNonQuery();

		createCommand.CommandText =
			@"
			CREATE TABLE ""ContactAppointments"" (
			""ContactId""	INTEGER,
			""AppointmentId""	INTEGER,
			PRIMARY KEY(""ContactId"",""AppointmentId"")
		)";
		createCommand.ExecuteNonQuery();

		createCommand.CommandText =
			@"
			CREATE TABLE ""Recurrences"" (
			""AppointmentId""	INTEGER,
			""Pattern""	INTEGER,
			""Weeks""	INTEGER,
			""DaysOfWeek""	INTEGER,
			""StartDate""	DATETIME,
			""RecurrenceEnd""	INTEGER,
			""EndDate""	DATETIME,
			""NumOccurrences""	INTEGER,
			PRIMARY KEY(""AppointmentId"")
		)";
		createCommand.ExecuteNonQuery();

		createCommand.CommandText =
			@"
			CREATE TABLE ""RecurrenceExceptions"" (
			""MasterId""	INTEGER,
			""AppointmentId""	INTEGER,
			""OccIndex""	INTEGER,
			PRIMARY KEY(""AppointmentId"",""OccIndex"",""MasterId"")
		)";
		createCommand.ExecuteNonQuery();
		
	}

	void InsertInitialData()
	{
		// insert contacts
		var insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText =
		@"
			INSERT INTO Contacts (FirstName, LastName)
			VALUES ($FirstName, $LastName)
		";
		insertCommand.Parameters.AddWithValue("$FirstName", "Mickey");
		insertCommand.Parameters.AddWithValue("$LastName", "Mouse");
		insertCommand.ExecuteNonQuery();

		insertCommand.CommandText =
		@"
			INSERT INTO Contacts (FirstName, LastName)
			VALUES ($FirstName, $LastName)
		";
		insertCommand.Parameters.AddWithValue("$FirstName", "Donald");
		insertCommand.Parameters.AddWithValue("$LastName", "Duck");
		insertCommand.ExecuteNonQuery();

		// insert appointments
		var startDate = calendar.TimetableSettings.Dates[0];

		insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText =
		@"
			INSERT INTO Appointments (StartTime, EndTime, HeaderText)
			VALUES ($StartTime, $EndTime, $HeaderText)
		";
		insertCommand.Parameters.AddWithValue("$StartTime", startDate.AddHours(8));
		insertCommand.Parameters.AddWithValue("$EndTime", startDate.AddHours(13));
		insertCommand.Parameters.AddWithValue("$HeaderText", "Mousing");
		insertCommand.ExecuteNonQuery();

		insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText =
		@"
			INSERT INTO Appointments (StartTime, EndTime, HeaderText)
			VALUES ($StartTime, $EndTime, $HeaderText)
		";
		insertCommand.Parameters.AddWithValue("$StartTime", startDate.AddDays(2).AddHours(10));
		insertCommand.Parameters.AddWithValue("$EndTime", startDate.AddDays(2).AddHours(12));
		insertCommand.Parameters.AddWithValue("$HeaderText", "Ducking");
		insertCommand.ExecuteNonQuery();

		// insert contact appointments
		insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText =
		@"
			INSERT INTO ContactAppointments (ContactId, AppointmentId)
			VALUES (1,1)
		";
		insertCommand.ExecuteNonQuery();

		insertCommand = databaseConnection.CreateCommand();
		insertCommand.CommandText =
		@"
			INSERT INTO ContactAppointments (ContactId, AppointmentId)
			VALUES (2,2)
		";
		insertCommand.ExecuteNonQuery();
	}

	SQLiteConnection CreateConnection()
	{
		try
		{
			var connectionString =
				$"Data Source={databaseFile}; Version = 3; New = True; Compress = True;";

			var connection = new SQLiteConnection(connectionString);
			connection.Open();
			return connection;
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void calendar_ItemClick(object sender, ItemMouseEventArgs e)
	{
		if (e.Clicks == 2 && e.Button == MouseButtons.Left)
		{
			calendar.ResetDrag();

			// Get the clicked event
			Appointment app = e.Item as Appointment;
			List<Resource> oldContacts = new List<Resource>(app.Contacts);

			Recurrence oldRecurrence = null;
			int oldRecurrenceMaster = 0;
			if (app.RecurrenceState != RecurrenceState.None)
			{
				oldRecurrence = new Recurrence();
				oldRecurrence.ApplyPattern(app.Recurrence);
				oldRecurrenceMaster = (int)app.Recurrence.Master.Tag;
			}

			AppointmentForm form = new AppointmentForm(calendar.Schedule);
			form.Text = app.HeaderText + " - Event";
			form.SetAppointment(app);
			

			DialogResult result = form.ShowDialog(this);
			switch (result)
			{
				case DialogResult.OK:
					{
						UpdateAppointment(app, oldContacts, oldRecurrence, oldRecurrenceMaster);
						calendar.Invalidate();
					}
					break;

				case DialogResult.Abort:
					{
						DeleteAppointment(app);
						if (app.RecurrenceState == RecurrenceState.None)
							calendar.Schedule.Items.Remove(app);
						else
							app.Recurrence.MarkException(app, true);
						calendar.Invalidate();
					}
					break;
			}

		}
	}

}
