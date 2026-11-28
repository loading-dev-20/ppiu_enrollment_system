using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed partial class SectionSchedulesForm : Form
{
    private readonly UserAccount currentUser;
    private readonly SectionOption section;

    public SectionSchedulesForm(UserAccount currentUser, SectionOption section)
    {
        this.currentUser = currentUser;
        this.section = section;

        InitializeComponent();

        Text = $"PPIU Enrollment System - Schedules - {section.SectionCode}";
        lblSubtitle.Text = $"{section.SectionCode}  •  {section.SubjectCode} - {section.SubjectTitle}  •  {section.SchoolYear} - {section.SemesterName}";

        ApplyGridTheme();
        dgvSchedules.Columns.AddRange(
            CatalogView.CreateColumn("Day", "colDay", 22, 120),
            CatalogView.CreateColumn("Start Time", "colStart", 20, 120),
            CatalogView.CreateColumn("End Time", "colEnd", 20, 120),
            CatalogView.CreateColumn("Room", "colRoom", 38, 200));

        btnAddSchedule.Click += async (_, _) => await AddScheduleAsync();
        btnDeleteSchedule.Click += async (_, _) => await DeleteScheduleAsync();
        btnDeleteSchedule.Visible =
            currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        dgvSchedules.SelectionChanged += (_, _) => UpdateActions();

        Shown += async (_, _) => await LoadSchedulesAsync();
        CancelButton = btnCloseSchedules;
    }

    private async Task LoadSchedulesAsync()
    {
        try
        {
            UseWaitCursor = true;
            var schedules = await Database.GetSectionSchedulesAsync(section.SectionId);

            dgvSchedules.Rows.Clear();
            foreach (var schedule in schedules)
            {
                var rowIndex = dgvSchedules.Rows.Add(
                    schedule.DayName,
                    FormatTime(schedule.StartTime),
                    FormatTime(schedule.EndTime),
                    schedule.Room ?? "—");

                dgvSchedules.Rows[rowIndex].Tag = schedule;
            }

            dgvSchedules.ClearSelection();
            dgvSchedules.CurrentCell = null;

            var hasSchedules = schedules.Count > 0;
            dgvSchedules.Visible = hasSchedules;
            lblNoSchedules.Visible = !hasSchedules;
            if (lblNoSchedules.Visible)
                lblNoSchedules.BringToFront();

            UpdateActions();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(
                this,
                "Unable to load section schedules. Please try again.",
                "Schedules",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private async Task AddScheduleAsync()
    {
        var fields = new[]
        {
            new FormField("day", "Day", FormFieldType.Combo, true,
                Choices: new[]
                {
                    new FormChoice(1, "Monday"),
                    new FormChoice(2, "Tuesday"),
                    new FormChoice(3, "Wednesday"),
                    new FormChoice(4, "Thursday"),
                    new FormChoice(5, "Friday"),
                    new FormChoice(6, "Saturday"),
                    new FormChoice(7, "Sunday")
                }),
            new FormField("startTime", "Start Time", FormFieldType.Time),
            new FormField("endTime", "End Time", FormFieldType.Time),
            new FormField("room", "Room", FormFieldType.Text, false, 30)
        };

        var values = new Dictionary<string, object?>
        {
            ["day"] = 1,
            ["startTime"] = DateTime.Today.AddHours(8),
            ["endTime"] = DateTime.Today.AddHours(9),
            ["room"] = string.Empty
        };

        using var form = new RecordEditForm(
            "Add Schedule",
            "Add a weekly schedule slot",
            fields,
            values,
            async result =>
            {
                var start = ((DateTime)(result["startTime"] ?? DateTime.Today)).TimeOfDay;
                var end = ((DateTime)(result["endTime"] ?? DateTime.Today)).TimeOfDay;

                if (end <= start)
                    return "End time must be after the start time.";

                try
                {
                    await Database.AddSectionScheduleAsync(
                        section.SectionId,
                        Convert.ToInt32(result["day"]),
                        start,
                        end,
                        result["room"]?.ToString(),
                        currentUser.UserId);

                    return null;
                }
                catch (SqlException ex)
                {
                    return ex.Message;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    return "Unable to add the schedule. Please try again.";
                }
            },
            "Add");

        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadSchedulesAsync();
    }

    private async Task DeleteScheduleAsync()
    {
        if (dgvSchedules.CurrentRow?.Tag is not SectionScheduleRecord schedule)
            return;

        if (MessageBox.Show(
                this,
                $"Delete the {schedule.DayName} {FormatTime(schedule.StartTime)} schedule?",
                "Delete Schedule",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            UseWaitCursor = true;
            await Database.DeleteSectionScheduleAsync(schedule.ScheduleId, currentUser.UserId);
            await LoadSchedulesAsync();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(
                this,
                "Unable to delete the schedule. Please try again.",
                "Delete Schedule",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void UpdateActions()
    {
        btnDeleteSchedule.Enabled =
            !UseWaitCursor &&
            btnDeleteSchedule.Visible &&
            dgvSchedules.CurrentRow?.Tag is SectionScheduleRecord;
    }

    private static string FormatTime(TimeSpan time) =>
        DateTime.Today.Add(time).ToString("h:mm tt");

    private void ApplyGridTheme()
    {
        var headerStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            BackColor = Color.FromArgb(245, 247, 250),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(90, 90, 90),
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = Color.FromArgb(245, 247, 250),
            SelectionForeColor = Color.FromArgb(90, 90, 90),
            WrapMode = DataGridViewTriState.False
        };

        var cellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(60, 60, 60),
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = Color.FromArgb(255, 235, 235),
            SelectionForeColor = Color.FromArgb(30, 30, 30),
            WrapMode = DataGridViewTriState.False
        };

        dgvSchedules.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvSchedules.DefaultCellStyle = cellStyle;
        dgvSchedules.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 250, 252)
        };
    }
}
