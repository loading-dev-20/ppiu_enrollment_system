using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal enum StudentDetailsAction
{
    None,
    Edit,
    ChangeStatus
}

internal sealed class StudentDetailsForm : Form
{
    private readonly StudentDetails student;
    private readonly IReadOnlyList<StudentEnrollment> enrollments;

    private DataGridView dgvStudentEnrollments = null!;
    private Label lblNoEnrollments = null!;
    private Button btnEditStudentDetails = null!;
    private Button btnChangeStudentStatus = null!;
    private Button btnCloseStudentDetails = null!;

    public StudentDetailsAction RequestedAction { get; private set; }

    public StudentDetailsForm(
        StudentDetails student,
        IReadOnlyList<StudentEnrollment> enrollments)
    {
        this.student = student;
        this.enrollments = enrollments;

        Name = "dlgStudentDetails";
        Text = "PPIU Enrollment System - Student Details";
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
        PopulateEnrollments();

        CancelButton = btnCloseStudentDetails;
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
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 238F));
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
            Text = "Student Details"
        };

        var subtitle = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(255, 220, 220),
            Location = new Point(22, 38),
            Size = new Size(776, 18),
            Text = $"{student.StudentNo}  •  {student.FullName}"
        };

        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        var profile = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Name = "studentDetailsPanel",
            Padding = new Padding(20, 12, 20, 8)
        };

        var profileTable = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            RowCount = 7
        };

        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        profileTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        for (var i = 0; i < 7; i++)
            profileTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 7F));

        AddProfileField(profileTable, 0, "Student No", student.StudentNo, "Student ID", student.StudentIdNumber ?? "—");
        AddProfileRow(profileTable, 1, "Full Name", student.FullName);
        AddProfileField(profileTable, 2, "Sex", FormatSex(student.Sex), "Birth Date", FormatDate(student.BirthDate));
        AddProfileField(profileTable, 3, "Email", student.Email ?? "—", "Contact No", student.ContactNo ?? "—");
        AddProfileRow(profileTable, 4, "Program", $"{student.ProgramCode} - {student.ProgramName}");
        AddProfileRow(profileTable, 5, "Address", student.Address ?? "—");
        AddProfileField(profileTable, 6, "Status", student.StatusName, "Date Admitted", student.DateAdmitted.ToString("dd MMM yyyy"));

        profile.Controls.Add(profileTable);

        var enrollmentHeader = new Panel
        {
            BackColor = Color.FromArgb(245, 247, 250),
            Dock = DockStyle.Fill
        };

        var enrollmentTitle = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(20, 5),
            Size = new Size(400, 24),
            Text = "Enrollment History",
            TextAlign = ContentAlignment.MiddleLeft
        };

        enrollmentHeader.Controls.Add(enrollmentTitle);

        var gridPanel = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 0, 20, 8)
        };

        dgvStudentEnrollments = CreateEnrollmentGrid();
        lblNoEnrollments = new Label
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Name = "lblNoEnrollments",
            Text = "No enrollments yet.",
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        gridPanel.Controls.Add(dgvStudentEnrollments);
        gridPanel.Controls.Add(lblNoEnrollments);

        var footer = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill
        };

        btnEditStudentDetails = CreateFormButton(
            "Edit", "btnEditStudentDetails", 456, 14, 100, 34, primary: false);
        btnEditStudentDetails.Click += btnEditStudentDetails_Click;

        btnChangeStudentStatus = CreateFormButton(
            "Change Status", "btnChangeStudentStatus", 564, 14, 140, 34, primary: false);
        btnChangeStudentStatus.Click += btnChangeStudentStatus_Click;

        btnCloseStudentDetails = CreateFormButton(
            "Close", "btnCloseStudentDetails", 712, 14, 88, 34, primary: true);
        btnCloseStudentDetails.DialogResult = DialogResult.Cancel;

        footer.Controls.Add(btnEditStudentDetails);
        footer.Controls.Add(btnChangeStudentStatus);
        footer.Controls.Add(btnCloseStudentDetails);

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(profile, 0, 1);
        root.Controls.Add(enrollmentHeader, 0, 2);
        root.Controls.Add(gridPanel, 0, 3);
        root.Controls.Add(footer, 0, 4);

        Controls.Add(root);
    }

    private void PopulateEnrollments()
    {
        dgvStudentEnrollments.Rows.Clear();

        foreach (var enrollment in enrollments)
        {
            dgvStudentEnrollments.Rows.Add(
                enrollment.TermName,
                enrollment.EnrollmentDate.ToString("dd MMM yyyy"),
                enrollment.StatusName,
                enrollment.TotalUnits.ToString("0.##"),
                enrollment.Remarks ?? string.Empty);
        }

        dgvStudentEnrollments.ClearSelection();
        dgvStudentEnrollments.CurrentCell = null;

        var hasEnrollments = enrollments.Count > 0;
        dgvStudentEnrollments.Visible = hasEnrollments;
        lblNoEnrollments.Visible = !hasEnrollments;

        if (lblNoEnrollments.Visible)
            lblNoEnrollments.BringToFront();
    }

    private void btnEditStudentDetails_Click(object? sender, EventArgs e)
    {
        RequestedAction = StudentDetailsAction.Edit;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnChangeStudentStatus_Click(object? sender, EventArgs e)
    {
        RequestedAction = StudentDetailsAction.ChangeStatus;
        DialogResult = DialogResult.OK;
        Close();
    }

    private static DataGridView CreateEnrollmentGrid()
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
            ColumnHeadersHeight = 30,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            DefaultCellStyle = cellStyle,
            Dock = DockStyle.Fill,
            EnableHeadersVisualStyles = false,
            Font = new Font("Segoe UI", 9F),
            GridColor = Color.FromArgb(235, 235, 235),
            MultiSelect = false,
            Name = "dgvStudentEnrollments",
            ReadOnly = true,
            RowHeadersVisible = false,
            RowTemplate = { Height = 28 },
            ScrollBars = ScrollBars.Vertical,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ShowCellToolTips = true,
            TabIndex = 0
        };

        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Term",
                Name = "colTerm",
                FillWeight = 28F,
                MinimumWidth = 180,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Enrollment Date",
                Name = "colEnrollmentDate",
                FillWeight = 22F,
                MinimumWidth = 140,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                Name = "colEnrollmentStatus",
                FillWeight = 16F,
                MinimumWidth = 100,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Units",
                Name = "colUnits",
                FillWeight = 8F,
                MinimumWidth = 60,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Remarks",
                Name = "colRemarks",
                FillWeight = 26F,
                MinimumWidth = 180,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

        return grid;
    }

    private static void AddProfileField(
        TableLayoutPanel table,
        int row,
        string leftLabel,
        string leftValue,
        string rightLabel,
        string rightValue)
    {
        table.Controls.Add(CreateProfileLabel(leftLabel), 0, row);
        table.Controls.Add(CreateProfileValue(leftValue), 1, row);
        table.Controls.Add(CreateProfileLabel(rightLabel), 2, row);
        table.Controls.Add(CreateProfileValue(rightValue), 3, row);
    }

    private static void AddProfileRow(
        TableLayoutPanel table,
        int row,
        string label,
        string value)
    {
        table.Controls.Add(CreateProfileLabel(label), 0, row);
        var valueLabel = CreateProfileValue(value);
        table.Controls.Add(valueLabel, 1, row);
        table.SetColumnSpan(valueLabel, 3);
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

    private static Label CreateProfileValue(string text) => new()
    {
        AutoEllipsis = true,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 9F),
        ForeColor = Color.FromArgb(60, 60, 60),
        Margin = new Padding(3, 0, 10, 0),
        Text = text,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static string FormatSex(string sex) => sex switch
    {
        "M" => "Male",
        "F" => "Female",
        _ => sex
    };

    private static string FormatDate(DateTime? date) =>
        date?.ToString("dd MMM yyyy") ?? "—";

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
