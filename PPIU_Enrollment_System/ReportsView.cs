using System.Diagnostics;
using System.IO;
using System.Text;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed partial class ReportsView : UserControl, ILoadablePage
{
    private bool isBusy;
    private bool isUpdatingRoster;
    private bool loaded;

    private readonly List<Button> reportTabButtons = new();
    private readonly List<Panel> reportPages = new();
    private Panel reportContent = null!;

    public ReportsView()
    {
        InitializeComponent();
        Name = "reportsPage";

        ConfigureGrids();
        BuildReportTabs();

        btnRefreshActivity.Click += async (_, _) => await LoadActivityAsync();
        btnRefreshEnrollments.Click += async (_, _) => await LoadEnrollmentSummaryAsync();
        btnRefreshRoster.Click += async (_, _) => await LoadRosterAsync();

        btnExportActivity.Click += (_, _) => ExportGrid(dgvReportActivity, "activity-log.csv");
        btnExportEnrollments.Click += (_, _) => ExportGrid(dgvReportEnrollments, "enrollment-summary.csv");
        btnExportRoster.Click += (_, _) => ExportGrid(dgvRoster, "class-roster.csv");

        cboRosterTerm.SelectedIndexChanged += async (_, _) =>
        {
            if (isUpdatingRoster)
                return;

            await LoadRosterSectionsAsync();
        };

        cboRosterSection.SelectedIndexChanged += async (_, _) =>
        {
            if (isUpdatingRoster)
                return;

            await LoadRosterAsync();
        };
    }

    public async Task EnsureLoadedAsync()
    {
        if (isBusy)
            return;

        if (!loaded)
        {
            await LoadAllAsync();
            loaded = true;
            return;
        }

        await LoadActivityAsync();
        await LoadEnrollmentSummaryAsync();
        await LoadRosterAsync();
    }

    private async Task LoadAllAsync()
    {
        SetBusy(true);
        ShowStatus("Loading reports...", false);

        try
        {
            await LoadActivityAsync();
            await LoadEnrollmentSummaryAsync();
            await LoadTermsAsync();
            ThemeManager.Apply(this);
            ShowStatus(string.Empty, false);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowStatus("Unable to load reports. Please try again.", true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task LoadActivityAsync()
    {
        try
        {
            var activity = await Database.GetRecentActivityAsync(500);

            dgvReportActivity.Rows.Clear();
            foreach (var entry in activity)
            {
                var entity = string.IsNullOrWhiteSpace(entry.EntityType)
                    ? "—"
                    : entry.EntityId is int entityId
                        ? $"{entry.EntityType} #{entityId}"
                        : entry.EntityType;

                dgvReportActivity.Rows.Add(
                    entry.ActionDate.ToString("dd MMM yyyy HH:mm"),
                    FormatUser(entry),
                    entry.ActionType.Replace('_', ' '),
                    entity,
                    entry.Description ?? string.Empty);
            }

            dgvReportActivity.ClearSelection();
            dgvReportActivity.CurrentCell = null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowStatus("Unable to load the activity log.", true);
        }
    }

    private async Task LoadEnrollmentSummaryAsync()
    {
        try
        {
            var page = await Database.GetEnrollmentsAsync(
                search: null,
                termId: null,
                enrollmentStatusId: null,
                pageNumber: 1,
                pageSize: 200);

            var rows = page.Enrollments
                .GroupBy(enrollment => new
                {
                    enrollment.TermName,
                    enrollment.StatusName
                })
                .Select(group => new
                {
                    group.Key.TermName,
                    group.Key.StatusName,
                    Count = group.Count(),
                    Units = group.Sum(enrollment => enrollment.TotalUnits)
                })
                .OrderBy(row => row.TermName)
                .ThenBy(row => row.StatusName)
                .ToList();

            dgvReportEnrollments.Rows.Clear();
            foreach (var row in rows)
            {
                dgvReportEnrollments.Rows.Add(
                    row.TermName,
                    row.StatusName,
                    row.Count.ToString("N0"),
                    row.Units.ToString("0.##"));
            }

            dgvReportEnrollments.ClearSelection();
            dgvReportEnrollments.CurrentCell = null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowStatus("Unable to load the enrollment summary.", true);
        }
    }

    private async Task LoadTermsAsync()
    {
        try
        {
            var terms = await Database.GetAcademicTermsAsync(includeInactive: true);

            isUpdatingRoster = true;
            cboRosterTerm.Items.Clear();
            foreach (var term in terms)
                cboRosterTerm.Items.Add(term);

            var activeTerm = terms.FirstOrDefault(term => term.IsActive);
            cboRosterTerm.SelectedItem = activeTerm ?? (terms.Count > 0 ? terms[0] : null);
            isUpdatingRoster = false;

            await LoadRosterSectionsAsync();
        }
        catch (Exception ex)
        {
            isUpdatingRoster = false;
            Debug.WriteLine(ex);
            ShowStatus("Unable to load academic terms for the roster.", true);
        }
    }

    private async Task LoadRosterSectionsAsync()
    {
        if (cboRosterTerm.SelectedItem is not AcademicTermOption term)
        {
            cboRosterSection.Items.Clear();
            dgvRoster.Rows.Clear();
            return;
        }

        try
        {
            var sections = await Database.GetSectionsAsync(term.TermId);

            isUpdatingRoster = true;
            cboRosterSection.Items.Clear();
            foreach (var section in sections)
                cboRosterSection.Items.Add(section);

            cboRosterSection.SelectedItem = sections.Count > 0 ? sections[0] : null;
            isUpdatingRoster = false;

            await LoadRosterAsync();
        }
        catch (Exception ex)
        {
            isUpdatingRoster = false;
            Debug.WriteLine(ex);
            ShowStatus("Unable to load sections for the roster.", true);
        }
    }

    private async Task LoadRosterAsync()
    {
        if (cboRosterSection.SelectedItem is not SectionOption section)
        {
            dgvRoster.Rows.Clear();
            return;
        }

        try
        {
            var roster = await Database.GetClassRosterAsync(section.SectionId);

            dgvRoster.Rows.Clear();
            foreach (var item in roster)
            {
                dgvRoster.Rows.Add(
                    item.StudentNo,
                    item.StudentName,
                    item.ProgramCode,
                    item.YearLevelName,
                    item.Status,
                    item.Grade?.ToString("0.##") ?? string.Empty);
            }

            dgvRoster.ClearSelection();
            dgvRoster.CurrentCell = null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowStatus("Unable to load the class roster.", true);
        }
    }

    private void BuildReportTabs()
    {
        tabReports.Visible = false;

        var host = new Panel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = ThemeManager.Surface,
            Location = tabReports.Location,
            Name = "reportHost",
            Size = tabReports.Size
        };

        reportContent = new Panel
        {
            BackColor = ThemeManager.Surface,
            Dock = DockStyle.Fill,
            Name = "reportContent"
        };

        var nav = new Panel
        {
            BackColor = ThemeManager.Surface,
            Dock = DockStyle.Top,
            Height = 44,
            Name = "reportNav"
        };

        var tabs = new[]
        {
            ("Activity Log", tabActivity),
            ("Enrollment Summary", tabEnrollments),
            ("Class Roster", tabRoster)
        };

        var x = 0;

        for (var index = 0; index < tabs.Length; index++)
        {
            var (text, tabPage) = tabs[index];
            var page = new Panel
            {
                BackColor = ThemeManager.Surface,
                Dock = DockStyle.Fill,
                Name = $"reportPage{index}",
                Visible = false
            };

            var pageControls = tabPage.Controls.Cast<Control>().ToArray();
            foreach (var control in pageControls)
            {
                tabPage.Controls.Remove(control);
                page.Controls.Add(control);
            }

            reportContent.Controls.Add(page);
            reportPages.Add(page);

            var button = new Button
            {
                BackColor = ThemeManager.SurfaceAlt,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = ThemeManager.AccentColor,
                Location = new Point(x, 8),
                Name = $"btnReportTab{index}",
                Size = new Size(index == 1 ? 170 : 150, 32),
                Text = text,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderColor = ThemeManager.AccentColor;
            button.FlatAppearance.BorderSize = 1;
            button.Click += (_, _) => SelectReportPage(index);
            nav.Controls.Add(button);
            reportTabButtons.Add(button);

            x += button.Width + 8;
        }

        host.Controls.Add(reportContent);
        host.Controls.Add(nav);
        Controls.Add(host);
        host.BringToFront();

        SelectReportPage(0);
    }

    private void SelectReportPage(int index)
    {
        for (var i = 0; i < reportPages.Count; i++)
            reportPages[i].Visible = i == index;

        for (var i = 0; i < reportTabButtons.Count; i++)
        {
            var selected = i == index;
            var button = reportTabButtons[i];
            button.BackColor = selected ? Color.FromArgb(128, 0, 0) : ThemeManager.SurfaceAlt;
            button.ForeColor = selected ? Color.White : ThemeManager.AccentColor;
            button.FlatAppearance.BorderColor = selected
                ? Color.FromArgb(128, 0, 0)
                : ThemeManager.AccentColor;
        }

        if (index >= 0 && index < reportPages.Count)
            ThemeManager.Apply(reportPages[index]);
    }

    private void ConfigureGrids()
    {
        ApplyGridStyle(dgvReportActivity);
        ApplyGridStyle(dgvReportEnrollments);
        ApplyGridStyle(dgvRoster);

        dgvReportActivity.Columns.AddRange(
            CatalogView.CreateColumn("Time", "colTime", 16, 150),
            CatalogView.CreateColumn("User", "colUser", 18, 150),
            CatalogView.CreateColumn("Action", "colAction", 16, 130),
            CatalogView.CreateColumn("Entity", "colEntity", 16, 130),
            CatalogView.CreateColumn("Details", "colDetails", 34, 300));

        dgvReportEnrollments.Columns.AddRange(
            CatalogView.CreateColumn("Term", "colTerm", 48, 300),
            CatalogView.CreateColumn("Status", "colStatus", 20, 120),
            CatalogView.CreateColumn("Enrollments", "colCount", 16, 120),
            CatalogView.CreateColumn("Total Units", "colUnits", 16, 120));

        dgvRoster.Columns.AddRange(
            CatalogView.CreateColumn("Student No", "colStudentNo", 15, 120),
            CatalogView.CreateColumn("Student Name", "colStudentName", 27, 190),
            CatalogView.CreateColumn("Program", "colProgram", 13, 100),
            CatalogView.CreateColumn("Year Level", "colYearLevel", 13, 100),
            CatalogView.CreateColumn("Status", "colStatus", 13, 100),
            CatalogView.CreateColumn("Grade", "colGrade", 9, 80));
    }

    private static void ApplyGridStyle(DataGridView grid)
    {
        var headerStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            BackColor = Color.FromArgb(245, 247, 250),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(90, 90, 90),
            Padding = new Padding(4, 0, 4, 0),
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
            Padding = new Padding(4, 0, 4, 0),
            SelectionBackColor = Color.FromArgb(255, 235, 235),
            SelectionForeColor = Color.FromArgb(30, 30, 30),
            WrapMode = DataGridViewTriState.False
        };

        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToOrderColumns = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersDefaultCellStyle = headerStyle;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.DefaultCellStyle = cellStyle;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(235, 235, 235);
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.ShowCellToolTips = true;
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 250, 252)
        };
    }

    private void ExportGrid(DataGridView grid, string defaultFileName)
    {
        if (grid.Rows.Count == 0)
        {
            ShowStatus("There is nothing to export.", true);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            AddExtension = true,
            DefaultExt = "csv",
            FileName = defaultFileName,
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            Title = "Export Report"
        };

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            using var writer = new StreamWriter(dialog.FileName, false, Encoding.UTF8);

            var headers = grid.Columns
                .Cast<DataGridViewColumn>()
                .Select(column => EscapeCsv(column.HeaderText));
            writer.WriteLine(string.Join(",", headers));

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var values = grid.Columns
                    .Cast<DataGridViewColumn>()
                    .Select(column => EscapeCsv(row.Cells[column.Index].Value?.ToString() ?? string.Empty));
                writer.WriteLine(string.Join(",", values));
            }

            ShowStatus($"Exported to {dialog.FileName}", false);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowStatus("Unable to export the report.", true);
        }
    }

    private static string EscapeCsv(string value) =>
        $"\"{value.Replace("\"", "\"\"")}\"";

    private static string FormatUser(ActionLogEntry entry)
    {
        if (!string.IsNullOrWhiteSpace(entry.UserName))
            return entry.UserName;

        return string.IsNullOrWhiteSpace(entry.Username) ? "System" : entry.Username;
    }

    private void SetBusy(bool busy)
    {
        isBusy = busy;
        UseWaitCursor = busy;

        btnRefreshActivity.Enabled = !busy;
        btnRefreshEnrollments.Enabled = !busy;
        btnRefreshRoster.Enabled = !busy;
        btnExportActivity.Enabled = !busy;
        btnExportEnrollments.Enabled = !busy;
        btnExportRoster.Enabled = !busy;
    }

    private void ShowStatus(string message, bool isError)
    {
        lblReportStatus.Text = message;
        lblReportStatus.ForeColor = isError
            ? ThemeManager.ErrorColor
            : ThemeManager.SuccessColor;
        lblReportStatus.Visible = !string.IsNullOrWhiteSpace(message);
    }
}
