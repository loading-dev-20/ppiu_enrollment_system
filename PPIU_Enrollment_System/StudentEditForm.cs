using System.Diagnostics;
using System.Net.Mail;
using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class StudentEditForm : Form
{
    private readonly UserAccount currentUser;
    private readonly bool canEditStudentId;
    private readonly IReadOnlyList<ProgramLookup> programs;
    private readonly IReadOnlyList<LookupOption> yearLevels;
    private readonly IReadOnlyList<LookupOption> statuses;
    private readonly StudentDetails? existing;

    private TextBox txtStudentNo = null!;
    private TextBox txtStudentIdNumber = null!;
    private TextBox txtFirstName = null!;
    private TextBox txtMiddleName = null!;
    private TextBox txtLastName = null!;
    private ComboBox cboSex = null!;
    private DateTimePicker dtpBirthDate = null!;
    private DateTimePicker dtpDateAdmitted = null!;
    private TextBox txtEmail = null!;
    private TextBox txtContactNo = null!;
    private TextBox txtAddress = null!;
    private ComboBox cboProgram = null!;
    private ComboBox cboYearLevel = null!;
    private ComboBox cboStudentStatus = null!;
    private Label lblStudentFormError = null!;
    private Button btnSaveStudent = null!;
    private Button btnCancelStudent = null!;

    public int? SavedStudentId { get; private set; }
    public string? SavedStudentNo { get; private set; }

    public StudentEditForm(
        UserAccount actor,
        IReadOnlyList<ProgramLookup> programs,
        IReadOnlyList<LookupOption> yearLevels,
        IReadOnlyList<LookupOption> statuses,
        StudentDetails? existing)
    {
        currentUser = actor;
        canEditStudentId = actor.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        this.programs = programs;
        this.yearLevels = yearLevels;
        this.statuses = statuses;
        this.existing = existing;

        Name = "dlgStudent";
        Text = existing is null
            ? "PPIU Enrollment System - Add Student"
            : "PPIU Enrollment System - Edit Student";
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(680, 620);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        BuildUi();
        PopulateLookups();

        if (existing is null)
            SetAddDefaults();
        else
            PopulateExisting(existing);

        AcceptButton = btnSaveStudent;
        CancelButton = btnCancelStudent;
    }

    private void BuildUi()
    {
        var header = new Panel
        {
            BackColor = Color.FromArgb(128, 0, 0),
            Dock = DockStyle.Top,
            Height = 64
        };

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 10),
            Text = existing is null ? "Add Student" : "Edit Student"
        };

        var subtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(255, 220, 220),
            Location = new Point(22, 38),
            Text = existing is null ? "Create a new student record" : "Update the student record"
        };

        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        var footer = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Bottom,
            Height = 60
        };

        lblStudentFormError = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Firebrick,
            Location = new Point(20, 20),
            Name = "lblStudentFormError",
            Size = new Size(430, 22),
            Text = string.Empty,
            Visible = false
        };

        btnSaveStudent = CreateFormButton("Save", "btnSaveStudent", 456, 14, 100, 34, primary: true);
        btnSaveStudent.Click += btnSaveStudent_Click;

        btnCancelStudent = CreateFormButton("Cancel", "btnCancelStudent", 564, 14, 100, 34, primary: false);
        btnCancelStudent.DialogResult = DialogResult.Cancel;

        footer.Controls.Add(lblStudentFormError);
        footer.Controls.Add(btnSaveStudent);
        footer.Controls.Add(btnCancelStudent);

        var content = new TableLayoutPanel
        {
            BackColor = Color.White,
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 12, 20, 8),
            RowCount = 8
        };

        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

        for (var i = 0; i < 8; i++)
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 8F));

        txtFirstName = CreateTextBox("txtFirstName", 50);
        txtMiddleName = CreateTextBox("txtMiddleName", 50);
        txtLastName = CreateTextBox("txtLastName", 50);

        cboSex = CreateCombo("cboSex");
        cboSex.Items.Add(new SexOption("M", "Male"));
        cboSex.Items.Add(new SexOption("F", "Female"));

        dtpBirthDate = new DateTimePicker
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Format = DateTimePickerFormat.Short,
            Margin = new Padding(3, 18, 10, 6),
            Name = "dtpBirthDate",
            ShowCheckBox = true,
            Size = new Size(200, 28)
        };

        dtpDateAdmitted = new DateTimePicker
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Format = DateTimePickerFormat.Short,
            Margin = new Padding(3, 18, 10, 6),
            MaxDate = DateTime.Today,
            Name = "dtpDateAdmitted",
            Size = new Size(200, 28)
        };

        txtEmail = CreateTextBox("txtEmail", 100);
        txtContactNo = CreateTextBox("txtContactNo", 20);

        txtAddress = new TextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(3, 6, 10, 6),
            MaxLength = 255,
            Multiline = true,
            Name = "txtAddress",
            ScrollBars = ScrollBars.Vertical
        };

        cboProgram = CreateCombo("cboProgram");
        cboProgram.DropDownWidth = 400;

        cboYearLevel = CreateCombo("cboYearLevel");
        cboStudentStatus = CreateCombo("cboStudentStatus");

        txtStudentNo = CreateTextBox("txtStudentNo", 20);
        txtStudentNo.BackColor = Color.FromArgb(245, 247, 250);
        txtStudentNo.ReadOnly = true;
        txtStudentNo.TabStop = false;

        txtStudentIdNumber = CreateTextBox("txtStudentIdNumber", 30);
        txtStudentIdNumber.AccessibleName = "Student ID";
        if (!canEditStudentId)
        {
            txtStudentIdNumber.BackColor = Color.FromArgb(245, 247, 250);
            txtStudentIdNumber.ReadOnly = true;
            txtStudentIdNumber.TabStop = false;
        }

        AddField(content, 0, "Student No", txtStudentNo, "Student ID", txtStudentIdNumber);
        AddField(content, 1, "First Name", txtFirstName, "Last Name", txtLastName);
        AddField(content, 2, "Middle Name", txtMiddleName, "Sex", cboSex);
        AddField(content, 3, "Birth Date", dtpBirthDate, "Date Admitted", dtpDateAdmitted);
        AddField(content, 4, "Email", txtEmail, "Contact No", txtContactNo);
        AddField(content, 5, "Address", txtAddress, null, null);
        AddField(content, 6, "Program", cboProgram, "Year Level", cboYearLevel);
        AddSingleField(content, 7, "Status", cboStudentStatus);

        Controls.Add(content);
        Controls.Add(footer);
        Controls.Add(header);
    }

    private void PopulateLookups()
    {
        cboProgram.Items.Clear();
        foreach (var program in programs)
            cboProgram.Items.Add(program);

        cboYearLevel.Items.Clear();
        foreach (var yearLevel in yearLevels)
            cboYearLevel.Items.Add(yearLevel);

        cboStudentStatus.Items.Clear();
        foreach (var status in statuses)
            cboStudentStatus.Items.Add(status);
    }

    private void SetAddDefaults()
    {
        txtStudentNo.Text = "Auto-generated";
        txtStudentIdNumber.Text = string.Empty;
        txtFirstName.Text = string.Empty;
        txtMiddleName.Text = string.Empty;
        txtLastName.Text = string.Empty;
        cboSex.SelectedIndex = -1;
        cboProgram.SelectedIndex = -1;
        cboYearLevel.SelectedIndex = -1;

        dtpBirthDate.Checked = false;
        dtpBirthDate.Value = DateTime.Today.AddYears(-16);
        dtpDateAdmitted.Value = DateTime.Today;

        var active = statuses.FirstOrDefault(s =>
            s.Name.Equals("Active", StringComparison.OrdinalIgnoreCase));
        cboStudentStatus.SelectedItem = active ?? (statuses.Count > 0 ? statuses[0] : null);
    }

    private void PopulateExisting(StudentDetails student)
    {
        txtStudentNo.Text = student.StudentNo;
        txtStudentIdNumber.Text = student.StudentIdNumber ?? string.Empty;
        txtFirstName.Text = student.FirstName;
        txtMiddleName.Text = student.MiddleName ?? string.Empty;
        txtLastName.Text = student.LastName;

        cboSex.SelectedItem = cboSex.Items
            .Cast<SexOption>()
            .FirstOrDefault(option => option.Value == student.Sex);

        if (student.BirthDate is DateTime birthDate)
        {
            dtpBirthDate.Value = birthDate;
            dtpBirthDate.Checked = true;
        }
        else
        {
            dtpBirthDate.Checked = false;
            dtpBirthDate.Value = DateTime.Today.AddYears(-16);
        }

        txtEmail.Text = student.Email ?? string.Empty;
        txtContactNo.Text = student.ContactNo ?? string.Empty;
        txtAddress.Text = student.Address ?? string.Empty;

        cboProgram.SelectedItem = programs.FirstOrDefault(p => p.ProgramId == student.ProgramId);
        cboYearLevel.SelectedItem = yearLevels.FirstOrDefault(y => y.Id == student.YearLevelId);
        cboStudentStatus.SelectedItem = statuses.FirstOrDefault(s => s.Id == student.StudentStatusId);

        dtpDateAdmitted.Value = student.DateAdmitted;
    }

    private bool ValidateForm()
    {
        lblStudentFormError.Visible = false;

        if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            return Fail("First name is required.", txtFirstName);

        if (string.IsNullOrWhiteSpace(txtLastName.Text))
            return Fail("Last name is required.", txtLastName);

        if (cboSex.SelectedItem is not SexOption)
            return Fail("Select a sex.", cboSex);

        if (cboProgram.SelectedItem is not ProgramLookup)
            return Fail("Select a program.", cboProgram);

        if (cboYearLevel.SelectedItem is not LookupOption)
            return Fail("Select a year level.", cboYearLevel);

        if (cboStudentStatus.SelectedItem is not LookupOption)
            return Fail("Select a student status.", cboStudentStatus);

        if (dtpBirthDate.Checked && dtpBirthDate.Value.Date > DateTime.Today)
            return Fail("Birth date cannot be in the future.", dtpBirthDate);

        if (dtpDateAdmitted.Value.Date > DateTime.Today)
            return Fail("Date admitted cannot be in the future.", dtpDateAdmitted);

        var studentIdNumber = txtStudentIdNumber.Text.Trim();
        if (studentIdNumber.Length > 30)
            return Fail("Student ID must be 30 characters or fewer.", txtStudentIdNumber);

        var email = txtEmail.Text.Trim();
        if (email.Length > 0 && !MailAddress.TryCreate(email, out _))
            return Fail("Enter a valid email address.", txtEmail);

        return true;
    }

    private bool Fail(string message, Control control)
    {
        lblStudentFormError.Text = message;
        lblStudentFormError.Visible = true;
        control.Focus();
        return false;
    }

    private async void btnSaveStudent_Click(object? sender, EventArgs e)
    {
        if (!ValidateForm())
            return;

        var firstName = txtFirstName.Text.Trim();
        var middleName = txtMiddleName.Text.Trim();
        var lastName = txtLastName.Text.Trim();
        var studentIdNumber = txtStudentIdNumber.Text.Trim();
        var sex = ((SexOption)cboSex.SelectedItem!).Value;
        var program = (ProgramLookup)cboProgram.SelectedItem!;
        var yearLevel = (LookupOption)cboYearLevel.SelectedItem!;
        var status = (LookupOption)cboStudentStatus.SelectedItem!;
        var birthDate = dtpBirthDate.Checked ? dtpBirthDate.Value.Date : (DateTime?)null;
        var dateAdmitted = dtpDateAdmitted.Value.Date;
        var email = txtEmail.Text.Trim();
        var contactNo = txtContactNo.Text.Trim();
        var address = txtAddress.Text.Trim();

        SetBusy(true);

        try
        {
            if (existing is null)
            {
                var result = await Database.CreateStudentAsync(
                    firstName,
                    middleName,
                    lastName,
                    studentIdNumber,
                    sex,
                    birthDate,
                    address,
                    contactNo,
                    email,
                    program.ProgramId,
                    yearLevel.Id,
                    status.Id,
                    dateAdmitted,
                    currentUser.UserId);

                SavedStudentId = result.StudentId;
                SavedStudentNo = result.StudentNo;
            }
            else
            {
                await Database.UpdateStudentAsync(
                    existing.StudentId,
                    firstName,
                    middleName,
                    lastName,
                    studentIdNumber,
                    sex,
                    birthDate,
                    address,
                    contactNo,
                    email,
                    program.ProgramId,
                    yearLevel.Id,
                    status.Id,
                    dateAdmitted,
                    currentUser.UserId);

                SavedStudentId = existing.StudentId;
                SavedStudentNo = existing.StudentNo;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SqlException ex)
        {
            lblStudentFormError.Text = ex.Message;
            lblStudentFormError.Visible = true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            lblStudentFormError.Text = "Unable to save the student. Please try again.";
            lblStudentFormError.Visible = true;
        }
        finally
        {
            if (!IsDisposed)
                SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnSaveStudent.Enabled = !busy;
        btnCancelStudent.Enabled = !busy;
        btnSaveStudent.Text = busy ? "Saving..." : "Save";
        UseWaitCursor = busy;
    }

    private static void AddField(
        TableLayoutPanel table,
        int row,
        string leftLabel,
        Control leftControl,
        string? rightLabel,
        Control? rightControl)
    {
        table.Controls.Add(CreateFieldLabel(leftLabel), 0, row);
        table.Controls.Add(leftControl, 1, row);

        if (rightLabel is null || rightControl is null)
        {
            table.SetColumnSpan(leftControl, 3);
            return;
        }

        table.Controls.Add(CreateFieldLabel(rightLabel), 2, row);
        table.Controls.Add(rightControl, 3, row);
    }

    private static void AddSingleField(
        TableLayoutPanel table,
        int row,
        string label,
        Control control)
    {
        table.Controls.Add(CreateFieldLabel(label), 0, row);
        table.Controls.Add(control, 1, row);
    }

    private static Label CreateFieldLabel(string text) => new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 8F, FontStyle.Bold),
        ForeColor = Color.Gray,
        Margin = new Padding(3, 0, 10, 0),
        Text = text,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static TextBox CreateTextBox(string name, int maxLength) => new()
    {
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
        Font = new Font("Segoe UI", 9F),
        Margin = new Padding(3, 18, 10, 6),
        MaxLength = maxLength,
        Name = name,
        Size = new Size(200, 28)
    };

    private static ComboBox CreateCombo(string name) => new()
    {
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = new Font("Segoe UI", 9F),
        FormattingEnabled = true,
        Margin = new Padding(3, 18, 10, 6),
        Name = name,
        Size = new Size(200, 28)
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

    private sealed record SexOption(string Value, string Text)
    {
        public override string ToString() => Text;
    }
}
