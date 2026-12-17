<p align="center"><img src="images/demo.png" width="600" height="400" alt="MindFusion Scheduling WinForms Banner"></p>

<h1 align="center">MindFusion.Scheduling for Windows Forms (.NET 8)</h1>

<p align="center">
  A professional-grade, highly customizable calendar and scheduling component built entirely in C# to power interactive planning boards, medical schedulers, CRM agendas, and project management applications in Windows Forms.
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/MindFusion.Scheduling"><img src="https://img.shields.io/nuget/v/MindFusion.Scheduling.svg" alt="NuGet version"></a>
  <a href="https://www.nuget.org/packages/MindFusion.Scheduling"><img src="https://img.shields.io/nuget/dt/MindFusion.Scheduling.svg" alt="NuGet downloads"></a>
  <img alt=".NET Version" src="https://img.shields.io/badge/.NET-8.0--windows-blue?logo=dotnet&logoColor=white">
  <a href="https://mindfusion.dev/eula.html"><img alt="License" src="https://img.shields.io/badge/license-Commercial-blue"></a>
</p>

<p align="center">
  <a href="https://mindfusion.dev/components/winforms/scheduler">Official Product Page</a> ·
  <a href="https://mindfusion.dev/onlinehelp/plannerwinforms/index.htm">API Reference</a> ·
  <a href="https://mindfusion.dev/Forum/YaBB.pl?board=planner">Technical Forum</a>
</p>

<br />

<div align="center">
  <h3>Interactive Sample Gallery</h3>
  <table style="border-collapse: collapse; border: none; width: 100%; max-width: 900px;">
    <tr style="border: none;">
      <td style="border: none; padding: 10px; width: 33.33%; text-align: center; vertical-align: top;">
        <img src="images/demo.png" alt="Feature Showcase Demo" style="border-radius: 8px; border: 1px solid #1a1e36; width: 100%; max-width: 280px; display: block; margin: 0 auto 5px auto;" />
        <strong style="font-size: 11px; color: #546e7a; display: block; text-transform: uppercase;">Full Feature Showcase Demo</strong>
      </td>
      <td style="border: none; padding: 10px; width: 33.33%; text-align: center; vertical-align: top;">
        <img src="images/advanced_item_drawing.png" alt="Advanced Custom Painting" style="border-radius: 8px; border: 1px solid #1a1e36; width: 100%; max-width: 280px; display: block; margin: 0 auto 5px auto;" />
        <strong style="font-size: 11px; color: #546e7a; display: block; text-transform: uppercase;">Advanced Custom Painting</strong>
      </td>
      <td style="border: none; padding: 10px; width: 33.33%; text-align: center; vertical-align: top;">
        <img src="images/resource_timeline.png" alt="Resource Timeline & RangeSelector" style="border-radius: 8px; border: 1px solid #1a1e36; width: 100%; max-width: 280px; display: block; margin: 0 auto 5px auto;" />
        <strong style="font-size: 11px; color: #546e7a; display: block; text-transform: uppercase;">Resource Timeline & Selector</strong>
      </td>
    </tr>
    <tr style="border: none;">
      <td style="border: none; padding: 10px; width: 33.33%; text-align: center; vertical-align: top;">
        <img src="images/effects.png" alt="Aero & Glass Effects" style="border-radius: 8px; border: 1px solid #1a1e36; width: 100%; max-width: 280px; display: block; margin: 0 auto 5px auto;" />
        <strong style="font-size: 11px; color: #546e7a; display: block; text-transform: uppercase;">Aero & Glass Visual Effects</strong>
      </td>
      <td style="border: none; padding: 10px; width: 33.33%; text-align: center; vertical-align: top;">
        <img src="images/zones.png" alt="Interactive Restrictive Zones" style="border-radius: 8px; border: 1px solid #1a1e36; width: 100%; max-width: 280px; display: block; margin: 0 auto 5px auto;" />
        <strong style="font-size: 11px; color: #546e7a; display: block; text-transform: uppercase;">Interactive Restrictive Zones</strong>
      </td>
      <td style="border: none; padding: 10px; width: 33.33%; text-align: center; vertical-align: top;">
        <img src="images/custom_viewers.png" alt="Custom Appointment Viewers" style="border-radius: 8px; border: 1px solid #1a1e36; width: 100%; max-width: 280px; display: block; margin: 0 auto 5px auto;" />
        <strong style="font-size: 11px; color: #546e7a; display: block; text-transform: uppercase;">Bespoke Item Viewers</strong>
      </td>
    </tr>
  </table>
</div>

<br />

***

## Why MindFusion.Scheduling

- **6 Versatile Calendar Views**: Instantly switch between Monthly, Month Range, Week Range, List (weeks/months/years), Timetable (day/hour columns), and Resource views.
- **Advanced Resource Management**: Schedule multi-dimensional resource groups (people, locations, tasks, and equipment) side-by-side or grouped hierarchically.
- **Ready-to-Use Dialogue Forms**: Includes pre-built, customizable Microsoft Outlook-style modal forms for creating and editing Appointments, Tasks, and Recurrences out of the box.
- **Comprehensive Styling & Visual Effects**: Enhance UI presentation with built-in themes (Silver, Light, Dark, Vista, Lila), professional glass & aero effects, custom drawing hooks, or an external Theme Editor.
- **Enterprise Integrations**: Seamlessly exchange schedule data via Microsoft Outlook, iCalendar formats, PDF reports, or persist events to an SQLite database.
- **Targeted for .NET 8.0**: Modernized sample set compiled for modern desktop applications utilizing .NET 8.0-windows Windows Forms.

***

## Key Capabilities

### Comprehensive Visual Scheduling
MindFusion.Scheduling provides applications targeting the .NET platform with the ability to manage and display schedule information in several different types of calendar layouts. Different styles, colors, fonts, and pictures can be applied to the schedule items and the calendar time cells. The control's programming model comprises hundreds of methods, properties, and events.

### Flexible Interactive Events
Configure recurrent appointments, recurring patterns (daily, weekly, monthly, yearly rules), interactive drag-and-drop operations, item selection boundaries, custom text formatting, tooltips, and interactive item cloning.

### Professional Reporting Engine
Leverage the built-in reporting framework to easily compile calendars, list schedules, and group resource items into highly-polished printouts or export them directly to PDF.

### Deep C# Customization & Source Code Availability
Written entirely in pure, highly-optimized C# with zero runtime dependencies. The control can be purchased with full C# source code for maximum integration confidence.

***

## Getting Started with the Samples

These samples are compiled for **.NET 8.0 Windows Forms** (`net8.0-windows`). To run them locally:

1. **Open** any of the sample directories (e.g., `Demo` or `MinApp`).
2. Double-click the `.sln` file to open it in **Visual Studio 2022**.
3. **Restore Packages** if prompted, and click **Start / F5** to build and run.
4. Alternatively, build and run them via the .NET CLI:
   ```bash
   cd Demo
   dotnet run
   ```

***

## Install (Using NuGet)

Add the Scheduling library directly to your own WinForms application:

```shell
# Package Manager Console
Install-Package MindFusion.Scheduling

# .NET CLI
dotnet add package MindFusion.Scheduling
```

*Note: The standard forms for editing appointments are available under `MindFusion.Scheduling.WinForms.StandardForms.dll`.*

***

## Quick Start (C# WinForms API)

Drag the `Calendar` control from your Visual Studio toolbox onto your form, or initialize it programmatically:

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using MindFusion.Scheduling;
using MindFusion.Scheduling.WinForms;

namespace MyCalendarApp
{
    public partial class MainForm : Form
    {
        private Calendar calendar;

        public MainForm()
        {
            InitializeComponent();
            InitializeCalendar();
        }

        private void InitializeCalendar()
        {
            // 1. Initialize and Dock the Calendar Control
            calendar = new Calendar();
            calendar.Dock = DockStyle.Fill;
            calendar.Theme = ThemeType.Silver;
            this.Controls.Add(calendar);

            // 2. Select default layout view (Timetable View)
            calendar.CurrentView = CalendarView.Timetable;
            calendar.TimetableSettings.ShowDayHeader = true;

            // Define dates to show (e.g., 5 days from today)
            calendar.TimetableSettings.Dates.Clear();
            for (int i = 0; i < 5; i++)
            {
                calendar.TimetableSettings.Dates.Add(DateTime.Today.AddDays(i));
            }

            // 3. Programmatically Add an Appointment
            Appointment appointment = new Appointment();
            appointment.StartTime = DateTime.Today.AddHours(9); // 9:00 AM
            appointment.EndTime = DateTime.Today.AddHours(11);   // 11:00 AM
            appointment.HeaderText = "Team Kickoff Meeting";
            appointment.DescriptionText = "Synchronize goals, milestones, and deliverables.";
            
            // Apply customized background brush
            appointment.Style.Brush = new MindFusion.Drawing.SolidBrush(Color.LightSkyBlue);

            // Add the appointment to the schedule
            calendar.Schedule.Items.Add(appointment);
        }
    }
}
```

***

## Complete Sample Directory

This repository hosts a rich ecosystem of samples illustrating every nuance of the scheduling control.

### Core Demonstrations & Views
*   [Demo](./Demo) — The primary, feature-rich MindFusion.Scheduling demonstration application showcasing almost all components, visual styles, resource views, and recurrences.
*   [MinApp](./MinApp) — A bare-bones, minimal application showing the easiest way to embed the `Calendar` control, switch views, and load/save schedule binaries.
*   [ListView](./ListView) — Demonstrates the scrollable List View, showcasing cells partitioned by weeks.
*   [LinearMonthView](./LinearMonthView) — Demonstrates the linear cell layouts in `SingleMonth` and `MonthRange` views.
*   [FullYear](./FullYear) — Demonstrates how to use a List view in order to display several months in a vertical scrollable layout.
*   [MilestoneItems](./MilestoneItems) — Showcases the milestone rendering mode in the List view.
*   [Resources](./Resources) — Illustrates the traditional multi-resource scheduling grid.
*   [ResourceSchedule](./ResourceSchedule) — Shows advanced drawing techniques inside a Resource view, such as rotated text and customized timeline labels.
*   [ResourceTable](./ResourceTable) — Showcases advanced custom rendering in the Resource View.
*   [ResourceTimeline](./ResourceTimeline) — Demonstrates linking the `RangeSelector` control with the Resource View to implement a scrollable zoomable timeline.
*   [UnlimitedScrolling](./UnlimitedScrolling) — Demonstrates Outlook-like infinite scrolling in the WeekRange view.
*   [MDI](./MDI) — Realizes a Multiple Document Interface (MDI) by binding one single `Schedule` instance to multiple `Calendar` views simultaneously.
*   [DualView](./DualView) — Synchronizes a Timetable view and a Month view, changing the calendar styles automatically when items are added.
*   [Sync](./Sync) — Syncs the contents of two separate, independent `Calendar` controls using event propagation.

### Advanced UI & Custom Drawing
*   [AdvancedItemDrawing](./AdvancedItemDrawing) — Implements full-featured item viewers rendering items with rounded corners, semitransparency, clock graphics, and custom header/description texts.
*   [AdvancedViewers](./AdvancedViewers) — Illustrates placing full tree views inside schedule items and handles drag-and-drop of tree nodes between appointments.
*   [CustomDrawElements](./CustomDrawElements) — Demonstrates the complete suite of CustomDraw elements (Timeline, Cell, Header, Item, Group headers) and lets you toggle them dynamically.
*   [CustomViewers](./CustomViewers) — Demonstrates building customized visual wrappers and item viewers for schedule appointments.
*   [Effects](./Effects) — Showcases built-in professional visual effects like Glass and Aero across various color contexts.
*   [Highlighting](./Highlighting) — Illustrates highlighting cells under mouse cursor, retrieving bounding rectangles, and displaying context menus.
*   [Zones](./Zones) — Demonstrates restriction of user interaction to achieve enabled and disabled hour ranges in the timetable view.

### Recurrence & Resource Grouping
*   [Recurrence](./Recurrence) — Configures recurring event patterns and utilizes recurrent items for various calendar scheduling requirements.
*   [CustomGrouping](./CustomGrouping) — Demonstrates specifying secondary resource associations individually for primary resources.
*   [MultipleGrouping](./MultipleGrouping) — Illustrates grouping schedule rows by multiple categories or resources simultaneously.
*   [MultipleResourceSelection](./MultipleResourceSelection) — Implements row header checkboxes to simultaneously select cells across multiple resources.
*   [CustomEvents](./CustomEvents) — Derives custom classes from `Appointment` to capture and render custom event fields.

### System Integrations & Formats
*   [ScheduleDB](./ScheduleDB) — Implements basic, production-ready storage of schedules in an SQLite database using System.Data.SQLite.
*   [GoogleCalendar](./GoogleCalendar) — Demonstrates how to import and sync schedule items with Google Calendar.
*   [StockForms](./StockForms) — Demonstrates how to use built-in standard forms to quickly implement MS Outlook-like event editing.
*   [Localization](./Localization) — Demonstrates localizing the built-in Appointment, Task, and Recurrence dialogs into various languages.
*   [Clipboard](./Clipboard) — Shows how to implement standard Cut, Copy, and Paste clipboard operations for calendar events.
*   [Holidays](./Holidays) — Automatically populates and highlights local holidays using the `MindFusion.HolidayProviders` library.

### Guided Step-by-Step Tutorials
Inside the [Tutorials](./Tutorials) directory, you will find 8 guided solutions representing a pedagogical track:
1.  [Tutorial 1 (Getting Started)](./Tutorials/Tutorial1) — Setting up the calendar control and displaying a Timetable view.
2.  [Tutorial 2 (Recurrent Items)](./Tutorials/Tutorial2) — Programmatically configuring recurring appointment instances.
3.  [Tutorial 3 (Standard Forms)](./Tutorials/Tutorial3) — Double-clicking appointments to edit/delete them via the built-in `AppointmentForm`.
4.  [Tutorial 4 (Custom Item Class)](./Tutorials/Tutorial4) — Implementing and registering a custom schedule item class.
5.  [Tutorial 5 (Custom Viewers & Editors)](./Tutorials/Tutorial5) — Binding a custom viewer and interactive editor to custom schedule items.
6.  [Tutorial 6 (Reporting)](./Tutorials/Tutorial6) — Generating and displaying print preview reports of calendar data.
7.  [Tutorial 7 (Outlook Exchange)](./Tutorials/Tutorial7) — Importing and exporting schedule events to and from MS Outlook.
8.  [Tutorial 8 (Custom Themes)](./Tutorials/Tutorial8) — Declaring, loading, and applying custom themes programmatically.

***

## Custom Theme Demonstrations

Visual elements are styled through customizable themes. MindFusion provides ready-to-use themes out of the box (`ThemeType`), and allows full stylesheet editing:

```csharp
// Load theme directly in code
calendar.Theme = ThemeType.Silver; // Classic Silver theme

// Or apply detailed property customizations
calendar.ItemSettings.Style.Brush = new MindFusion.Drawing.SolidBrush(Color.SlateGray);
calendar.ItemSettings.Style.HeaderFont = new Font("Verdana", 9, FontStyle.Bold);
calendar.ItemSettings.Style.LineColor = Color.DarkSlateGray;
```

***

## Version History & Changelog

### Version 5.8.5
* **Advanced Serialization:** Enhanced custom data properties serialization using `XmlSerializer` and `JsonSerializer` extensions.

### Version 5.8.4
* **Google Calendar:** Expanded integration and mapping helpers for Google Calendar import workflows.

### Version 5.8.3
* **Visual Styling:** Introduced `Style.Opacity` property to enable alpha-blended transparent items.
* **Repaint Optimizations:** Fixed rendering issues in `StartTime` and `EndTime` repaints.
* **Database Support:** Added full database-backed scheduling SQLite demonstration (`ScheduleDB` sample).

### Version 5.8.2
* **Modern .NET Platforms:** Full official support for .NET 6.0 and .NET 8.0 Windows Forms desktop projects.
* **Interactive Rearranging:** Enabled interactive row reordering for Resource columns in timetable view and resource view.
* **Custom Fonts & Strings:** Added programmatic hooks to custom-draw item headers and description texts.

### Version 5.8.1
* **High-DPI & Platforms:** Native support for .NET Core 3.1 and .NET 5.0.
* **Visual Styling:** Included two professional dark themes suited for modern dashboard UIs.

### Version 5.8.0
* **Data Serializers:** Full native support for JSON serialization.
* **Notifications:** Added brand new programmatic properties to the `Reminder` alarm system.

### Version 5.7.0
* **Timeline Controls:** Added the specialized `RangeSelector` control.
* **Row Ordering:** Enabled runtime reordering of Resource rows.

### Version 5.6.0
* **List View:** Significant performance enhancements and snapping updates to the List View.
* **Themes:** Included modern `Light` visual theme.
* **Interactive Recurrence:** Dynamic drag-and-drop rescheduling of recurrent patterns.

***

## Technical Support

Get professional, enterprise-grade assistance whenever you need it:
- **Developer Forum:** [MindFusion Scheduling Forum](https://mindfusion.dev/Forum/YaBB.pl?board=planner)
- **Product Help Desk:** [Help Desk Support](https://www.mindfusion.dev/HelpDesk/index.php)
- **Direct Support Email:** support@mindfusion.eu
- **Administrative Sales:** sales@mindfusion.eu
- **Telephone Support:** (+359) 888 951737

### Licensing
This repository's code samples demonstrate standard deployment for commercial licenses. Read the full End-User License Agreement [here](https://mindfusion.dev/eula.html).

<p align="center">Copyright (C) 2005-2026, MindFusion LLC. All rights reserved.</p>
<p align="center">Built with 💙 by MindFusion. Devise, design, deliver.</p>
