using System.Diagnostics;
using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class ManageEnrollmentForm : Form
{
    private readonly UserAccount currentUser;
    private EnrollmentDetails details;
    private bool isBusy;
    private bool hasChanges;

    public bool HasChanges => hasChanges;

    private Label lblSubtitle = null!;
    private Label lblStudentNoValue = null!;
    private Label lblStudentNameValue = null!;
    private Label lblProgramValue = null!;
    private Label lblEnrollmentDateValue = null!;
    private Label lblTermValue = null!;
    private Label lblStatusValue = null!;
    private Label lblUnitsValue = null!;
    private Label lblRemarksValue = null!;
    private Label lblEnrollmentMessage = null!;
    private DataGridView dgvSubjects = null!;
    private Label lblNoSubjects = null!;
    private Button btnAddSubject = null!;
    private Button btnDropSubject = null!;
    private Button btnSubmitEnrollment = null!;
    private Button btnDropEnrollment = null!;
    private Button btnCompleteEnrollment = null!;
    private Button btnDeleteSubject = null!;
    private Button btnCloseEnrollment = null!;

    public ManageEnrollmentForm(UserAccount actor, EnrollmentDetails initialDetails)
    {
        currentUser = actor;
        details = initialDetails;

        Name = "dlgManageEnrollment";
        Text = "PPIU Enrollment System - Manage Enrollment";
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(820, 640);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        BuildUi();
        PopulateHeader();
        PopulateSubjects();

        CancelButton = btnCloseEnrollment;
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            RowCount = 5
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

        var header = new Panel
        {
            BackColor = Color.FromArgb(128, 0, 0),
            Dock = DockStyle.Fill
        };

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 10),
            Text = "Manage Enrollment"
        };

        lblSubtitle = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(255, 220, 220),
            Location = new Point(22, 38),
            Size = new Size(776, 18),
            Text = string.Empty
        };

        header.Controls.Add(lblSubtitle);
        header.Controls.Add(title);

        var profile = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 12, 20, 8)
        };

        var profileTable = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            RowCount = 5
        };

        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        for (var i = 0; i < 5; i++)
            profileTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 5F));

        AddProfileField(profileTable, 0,
            "Student No", lblStudentNoValue = CreateProfileValue(),
            "Student Name", lblStudentNameValue = CreateProfileValue());
        AddProfileField(profileTable, 1,
            "Program", lblProgramValue = CreateProfileValue(),
            "Enrollment Date", lblEnrollmentDateValue = CreateProfileValue());
        AddProfileRow(profileTable, 2, "Term", lblTermValue = CreateProfileValue());
        AddProfileField(profileTable, 3,
            "Status", lblStatusValue = CreateProfileValue(),
            "Total Units", lblUnitsValue = CreateProfileValue());
        AddProfileRow(profileTable, 4, "Remarks", lblRemarksValue = CreateProfileValue());

        profile.Controls.Add(profileTable);

        var subjectHeader = new Panel
        {
            BackColor = Color.FromArgb(245, 247, 250),
            Dock = DockStyle.Fill
        };

        var subjectTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(20, 5),
            Text = "Subjects"
        };

        lblEnrollmentMessage = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(400, 7),
            Name = "lblEnrollmentMessage",
            Size = new Size(396, 20),
            Text = string.Empty,
            TextAlign = ContentAlignment.MiddleRight,
            Visible = false
        };

        subjectHeader.Controls.Add(lblEnrollmentMessage);
        subjectHeader.Controls.Add(subjectTitle);

        var gridPanel = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 0, 20, 8)
        };

        dgvSubjects = CreateSubjectsGrid();
        dgvSubjects.SelectionChanged += (_, _) => UpdateActionButtons();

        lblNoSubjects = new Label
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Name = "lblNoSubjects",
            Text = "No subjects added yet.",
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        gridPanel.Controls.Add(dgvSubjects);
        gridPanel.Controls.Add(lblNoSubjects);

        var footer = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill
        };

        btnAddSubject = CreateFormButton(
            "Add Subject", "btnAddSubject", 20, 14, 110, 34, primary: false);
        btnAddSubject.Click += btnAddSubject_Click;

        btnDropSubject = CreateFormButton(
            "Drop Subject", "btnDropSubject", 138, 14, 110, 34, primary: false);
        btnDropSubject.Click += btnDropSubject_Click;

        btnSubmitEnrollment = CreateFormButton(
            "Submit", "btnSubmitEnrollment", 256, 14, 90, 34, primary: false);
        btnSubmitEnrollment.Click += btnSubmitEnrollment_Click;

        btnDropEnrollment = CreateFormButton(
            "Drop Enrollment", "btnDropEnrollment", 354, 14, 140, 34, primary: false);
        btnDropEnrollment.Click += btnDropEnrollment_Click;

        btnCompleteEnrollment = CreateFormButton(
            "Complete", "btnCompleteEnrollment", 502, 14, 95, 34, primary: false);
        btnCompleteEnrollment.Click += btnCompleteEnrollment_Click;

        btnDeleteSubject = CreateFormButton(
            "Delete Subject", "btnDeleteSubject", 602, 14, 105, 34, primary: false);
        btnDeleteSubject.ForeColor = Color.Firebrick;
        btnDeleteSubject.Visible =
            currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        btnDeleteSubject.Click += btnDeleteSubject_Click;

        btnCloseEnrollment = CreateFormButton(
            "Close", "btnCloseEnrollment", 712, 14, 88, 34, primary: true);
        btnCloseEnrollment.Click += (_, _) => Close();

        footer.Controls.Add(btnAddSubject);
        footer.Controls.Add(btnDropSubject);
        footer.Controls.Add(btnSubmitEnrollment);
        footer.Controls.Add(btnDropEnrollment);
        footer.Controls.Add(btnCompleteEnrollment);
        footer.Controls.Add(btnDeleteSubject);
        footer.Controls.Add(btnCloseEnrollment);

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(profile, 0, 1);
        root.Controls.Add(subjectHeader, 0, 2);
        root.Controls.Add(gridPanel, 0, 3);
        root.Controls.Add(footer, 0, 4);

        Controls.Add(root);
    }

    private void PopulateHeader()
    {
        Text = $"PPIU Enrollment System - Enrollment #{details.Header.EnrollmentId}";
        lblSubtitle.Text = $"{details.Header.StudentNo}  •  {details.Header.StudentName}";
        lblStudentNoValue.Text = details.Header.StudentNo;
        lblStudentNameValue.Text = details.Header.StudentName;
        lblProgramValue.Text = $"{details.Header.ProgramCode} - {details.Header.ProgramName}";
        lblEnrollmentDateValue.Text = details.Header.EnrollmentDate.ToString("dd MMM yyyy");
        lblTermValue.Text = details.Header.TermName;
        lblStatusValue.Text = details.Header.StatusName;
        lblStatusValue.ForeColor = StatusColor(details.Header.StatusName);
        lblUnitsValue.Text = details.Header.TotalUnits.ToString("0.##");
        lblRemarksValue.Text = string.IsNullOrWhiteSpace(details.Header.Remarks)
            ? "—"
            : details.Header.Remarks;
    }

    private void PopulateSubjects()
    {
        dgvSubjects.Rows.Clear();

        foreach (var subject in details.Subjects)
        {
            var rowIndex = dgvSubjects.Rows.Add(
                subject.SectionCode,
                subject.SubjectCode,
                subject.SubjectTitle,
                subject.Units.ToString("0.##"),
                subject.InstructorName ?? "—",
                subject.Status,
                subject.Grade?.ToString("0.##") ?? string.Empty);

            var row = dgvSubjects.Rows[rowIndex];
            row.Tag = subject;
            row.Cells["colSubjectStatus"].Style.ForeColor = StatusColor(subject.Status);
        }

        dgvSubjects.ClearSelection();
        dgvSubjects.CurrentCell = null;

        var hasSubjects = details.Subjects.Count > 0;
        dgvSubjects.Visible = hasSubjects;
        lblNoSubjects.Visible = !hasSubjects;

        if (lblNoSubjects.Visible)
            lblNoSubjects.BringToFront();

        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        var status = details.Header.StatusName;
        var canModify = status is "Pending" or "Enrolled";
        var selectedSubject = dgvSubjects.CurrentRow?.Tag as EnrollmentSubjectItem;

        btnAddSubject.Enabled = !isBusy && canModify;
        btnDropSubject.Enabled = !isBusy &&
                                  canModify &&
                                  selectedSubject?.Status == "Enrolled";
        btnSubmitEnrollment.Enabled = !isBusy &&
                                      status == "Pending" &&
                                      details.Subjects.Any(subject => subject.Status == "Enrolled");
        btnDropEnrollment.Enabled = !isBusy && canModify;
        btnCompleteEnrollment.Enabled = !isBusy && status == "Enrolled";
        btnDeleteSubject.Enabled = !isBusy &&
                                    btnDeleteSubject.Visible &&
                                    selectedSubject is not null;
    }

    private bool IsAdmin =>
        currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

    private void SetBusy(bool busy)
    {
        isBusy = busy;
        UseWaitCursor = busy;
        dgvSubjects.Enabled = !busy;
        UpdateActionButtons();
    }

    private async Task<bool> LoadDetailsAsync()
    {
        var refreshed = await Database.GetEnrollmentByIdAsync(details.Header.EnrollmentId);

        if (refreshed is null)
        {
            ShowMessage("Enrollment not found.", isError: true);
            return false;
        }

        details = refreshed;
        PopulateHeader();
        PopulateSubjects();
        ThemeManager.Apply(this);
        return true;
    }

    private async Task RunActionAsync(Func<Task> action, string successMessage)
    {
        SetBusy(true);

        try
        {
            await action();
            hasChanges = true;
            await LoadDetailsAsync();
            ShowMessage(successMessage, isError: false);
        }
        catch (SqlException ex)
        {
            ShowMessage(ex.Message, isError: true);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowMessage("Unable to update the enrollment. Please try again.", isError: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void btnAddSubject_Click(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        var status = details.Header.StatusName;
        if (status is not ("Pending" or "Enrolled"))
        {
            ShowMessage("Only pending or enrolled enrollments can be modified.", isError: true);
            return;
        }

        SetBusy(true);

        IReadOnlyList<SectionOption> available;

        try
        {
            var sections = await Database.GetSectionsAsync(details.Header.TermId);
            var usedSectionIds = details.Subjects.Select(subject => subject.SectionId).ToHashSet();
            var usedSubjectIds = details.Subjects
                .Where(subject => subject.Status != "Dropped")
                .Select(subject => subject.SubjectId)
                .ToHashSet();

            available = sections
                .Where(section => section.IsActive)
                .Where(section => section.EnrolledCount < section.Capacity)
                .Where(section => !usedSectionIds.Contains(section.SectionId))
                .Where(section => !usedSubjectIds.Contains(section.SubjectId))
                .ToList();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowMessage("Unable to load available sections. Please try again.", isError: true);
            return;
        }
        finally
        {
            SetBusy(false);
        }

        if (available.Count == 0)
        {
            ShowMessage("No available sections for this term.", isError: true);
            return;
        }

        using var form = new AddEnrollmentSubjectForm(available);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        var sectionId = form.SelectedSectionId;
        await RunActionAsync(
            async () => await Database.AddEnrollmentSubjectAsync(
                details.Header.EnrollmentId, sectionId, currentUser.UserId),
            "Subject added.");
    }

    private async void btnDropSubject_Click(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        if (dgvSubjects.CurrentRow?.Tag is not EnrollmentSubjectItem subject)
            return;

        var result = MessageBox.Show(
            this,
            $"Drop {subject.SubjectCode} - {subject.SubjectTitle}?",
            "Drop Subject",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        await RunActionAsync(
            async () => await Database.RemoveEnrollmentSubjectAsync(
                subject.EnrollmentSubjectId, currentUser.UserId),
            "Subject dropped.");
    }

    private async void btnSubmitEnrollment_Click(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        var result = MessageBox.Show(
            this,
            "Submit this enrollment? The student will be marked as Enrolled.",
            "Submit Enrollment",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        await RunActionAsync(
            async () => await Database.SubmitEnrollmentAsync(
                details.Header.EnrollmentId, currentUser.UserId),
            "Enrollment submitted.");
    }

    private async void btnDropEnrollment_Click(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        var result = MessageBox.Show(
            this,
            "Drop this enrollment? All enrolled subjects will be marked Dropped.",
            "Drop Enrollment",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        await RunActionAsync(
            async () => await Database.DropEnrollmentAsync(
                details.Header.EnrollmentId, currentUser.UserId),
            "Enrollment dropped.");
    }

    private async void btnCompleteEnrollment_Click(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        var result = MessageBox.Show(
            this,
            "Complete this enrollment? All enrolled subjects will be marked Completed.",
            "Complete Enrollment",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        await RunActionAsync(
            async () => await Database.CompleteEnrollmentAsync(
                details.Header.EnrollmentId, currentUser.UserId),
            "Enrollment completed.");
    }

    private async void btnDeleteSubject_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin || isBusy)
            return;

        if (dgvSubjects.CurrentRow?.Tag is not EnrollmentSubjectItem subject)
            return;

        var result = MessageBox.Show(
            this,
            $"Permanently delete {subject.SubjectCode} - {subject.SubjectTitle} from this enrollment?",
            "Delete Subject",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        await RunActionAsync(
            async () => await Database.DeleteEnrollmentSubjectAsync(
                subject.EnrollmentSubjectId, currentUser.UserId),
            "Subject deleted.");
    }

    private void ShowMessage(string message, bool isError)
    {
        lblEnrollmentMessage.Text = message;
        lblEnrollmentMessage.ForeColor = isError
            ? ThemeManager.ErrorColor
            : ThemeManager.SuccessColor;
        lblEnrollmentMessage.Visible = true;
    }

    private static void AddProfileField(
        TableLayoutPanel table,
        int row,
        string leftLabel,
        Label leftValue,
        string rightLabel,
        Label rightValue)
    {
        table.Controls.Add(CreateProfileLabel(leftLabel), 0, row);
        table.Controls.Add(leftValue, 1, row);
        table.Controls.Add(CreateProfileLabel(rightLabel), 2, row);
        table.Controls.Add(rightValue, 3, row);
    }

    private static void AddProfileRow(
        TableLayoutPanel table,
        int row,
        string label,
        Label value)
    {
        table.Controls.Add(CreateProfileLabel(label), 0, row);
        table.Controls.Add(value, 1, row);
        table.SetColumnSpan(value, 3);
    }

    private static Label CreateProfileLabel(string text) => new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 8F, FontStyle.Bold),
        ForeColor = Color.Gray,
        Margin = new Padding(3, 0, 10, 0),
        Text = text,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static Label CreateProfileValue() => new()
    {
        AutoEllipsis = true,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 9F),
        ForeColor = Color.FromArgb(60, 60, 60),
        Margin = new Padding(3, 0, 10, 0),
        Text = "—",
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static DataGridView CreateSubjectsGrid()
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

        var alternatingStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 250, 252)
        };

        var grid = new DataGridView
        {
            AccessibleName = "Enrollment subjects",
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToOrderColumns = false,
            AllowUserToResizeColumns = false,
            AllowUserToResizeRows = false,
            AlternatingRowsDefaultCellStyle = alternatingStyle,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersDefaultCellStyle = headerStyle,
            ColumnHeadersHeight = 32,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            DefaultCellStyle = cellStyle,
            Dock = DockStyle.Fill,
            EnableHeadersVisualStyles = false,
            Font = new Font("Segoe UI", 9F),
            GridColor = Color.FromArgb(235, 235, 235),
            MultiSelect = false,
            Name = "dgvEnrollmentSubjects",
            ReadOnly = true,
            RowHeadersVisible = false,
            RowTemplate = { Height = 30 },
            ScrollBars = ScrollBars.Vertical,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ShowCellToolTips = true,
            TabIndex = 0
        };

        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Section",
                Name = "colSection",
                FillWeight = 12F,
                MinimumWidth = 85,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Subject Code",
                Name = "colSubjectCode",
                FillWeight = 14F,
                MinimumWidth = 100,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Subject Title",
                Name = "colSubjectTitle",
                FillWeight = 28F,
                MinimumWidth = 200,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Units",
                Name = "colUnits",
                FillWeight = 8F,
                MinimumWidth = 65,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Instructor",
                Name = "colInstructor",
                FillWeight = 20F,
                MinimumWidth = 145,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                Name = "colSubjectStatus",
                FillWeight = 9F,
                MinimumWidth = 80,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Grade",
                Name = "colGrade",
                FillWeight = 7F,
                MinimumWidth = 70,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

        if (grid.Columns["colSubjectStatus"] is DataGridViewColumn statusColumn)
            statusColumn.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        return grid;
    }

    private static Color StatusColor(string status) => status switch
    {
        "Pending" => ThemeManager.WarningColor,
        "Enrolled" => ThemeManager.SuccessColor,
        "Dropped" => ThemeManager.ErrorColor,
        "Completed" => ThemeManager.InfoColor,
        _ => ThemeManager.TextPrimary
    };

    private static Button CreateFormButton(
        string text,
        string name,
        int x,
        int y,
        int width,
        int height,
        bool primary)
    {
        var button = new Button
        {
            BackColor = primary ? Color.FromArgb(128, 0, 0) : Color.White,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = primary ? Color.White : Color.FromArgb(128, 0, 0),
            Location = new Point(x, y),
            Name = name,
            Size = new Size(width, height),
            Text = text,
            UseVisualStyleBackColor = false
        };

        button.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        button.FlatAppearance.BorderSize = 1;
        return button;
    }
}
