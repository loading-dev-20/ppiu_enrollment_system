using System.Diagnostics;
using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class StudentsView : UserControl, ILoadablePage
{
    private const int DefaultPageSize = 20;

    private readonly UserAccount currentUser;
    private readonly List<StudentListItem> currentStudents = new();
    private int pageSize = DefaultPageSize;

    private IReadOnlyList<ProgramLookup> programs = Array.Empty<ProgramLookup>();
    private IReadOnlyList<LookupOption> yearLevels = Array.Empty<LookupOption>();
    private IReadOnlyList<LookupOption> statuses = Array.Empty<LookupOption>();

    private int pageNumber = 1;
    private int totalCount;
    private bool isLoading;
    private bool lookupsLoaded;

    private TextBox txtStudentSearch = null!;
    private ComboBox cboProgramFilter = null!;
    private ComboBox cboYearLevelFilter = null!;
    private ComboBox cboStatusFilter = null!;
    private Button btnAddStudent = null!;
    private Button btnRefreshStudents = null!;
    private Button btnStudentSearch = null!;
    private Button btnStudentReset = null!;
    private Button btnStudentsRetry = null!;
    private Label lblStudentsStatus = null!;
    private Panel studentsGridPanel = null!;
    private DataGridView dgvStudents = null!;
    private Label lblStudentsEmpty = null!;
    private Button btnViewStudent = null!;
    private Button btnEditStudent = null!;
    private Button btnChangeStatus = null!;
    private Button btnDeleteStudent = null!;
    private Label lblStudentCount = null!;
    private Label lblStudentPageInfo = null!;
    private Button btnPrevStudentPage = null!;
    private Button btnNextStudentPage = null!;

    public StudentsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "studentsPage";
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        Size = new Size(1060, 628);

        BuildUi();
    }

    public async Task EnsureLoadedAsync()
    {
        if (isLoading)
            return;

        try
        {
            var settings = await Database.GetAppSettingsAsync();
            pageSize = settings.DefaultPageSize;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            pageSize = DefaultPageSize;
        }

        if (!lookupsLoaded)
        {
            SetBusy(true);

            try
            {
                var programsTask = Database.GetProgramsAsync(includeInactive: true);
                var lookupsTask = Database.GetStudentLookupsAsync();
                await Task.WhenAll(new Task[] { programsTask, lookupsTask });

                programs = await programsTask;
                var lookups = await lookupsTask;
                yearLevels = lookups.YearLevels;
                statuses = lookups.Statuses;

                PopulateFilterOptions();
                lookupsLoaded = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowError("Unable to load student options. Please try again.");
                return;
            }
            finally
            {
                SetBusy(false);
            }
        }

        await LoadStudentsAsync();
    }

    private async Task<bool> LoadStudentsAsync()
    {
        if (isLoading)
            return false;

        SetBusy(true);
        lblStudentsStatus.Text = "Loading students...";
        lblStudentsStatus.ForeColor = Color.Gray;
        lblStudentsStatus.Visible = true;
        btnStudentsRetry.Visible = false;

        try
        {
            var result = await Database.GetStudentsAsync(
                txtStudentSearch.Text.Trim(),
                (cboProgramFilter.SelectedItem as FilterOption)?.Id,
                (cboYearLevelFilter.SelectedItem as FilterOption)?.Id,
                (cboStatusFilter.SelectedItem as FilterOption)?.Id,
                pageNumber,
                pageSize);

            currentStudents.Clear();
            currentStudents.AddRange(result.Students);
            totalCount = result.TotalCount;

            PopulateGrid();
            UpdatePaging();
            lblStudentsStatus.Visible = false;
            ThemeManager.Apply(this);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to load students. Please try again.");
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void PopulateGrid()
    {
        dgvStudents.Rows.Clear();

        foreach (var student in currentStudents)
        {
            var rowIndex = dgvStudents.Rows.Add(
                student.StudentNo,
                student.StudentIdNumber ?? string.Empty,
                student.FullName,
                student.Email ?? string.Empty,
                student.ProgramCode,
                student.YearLevelName,
                student.StatusName,
                student.DateAdmitted.ToString("dd MMM yyyy"));

            var row = dgvStudents.Rows[rowIndex];
            row.Tag = student;
            row.Cells["colStatus"].Style.ForeColor = StatusColor(student.StatusName);
        }

        dgvStudents.ClearSelection();
        dgvStudents.CurrentCell = null;

        var hasStudents = currentStudents.Count > 0;
        dgvStudents.Visible = hasStudents;
        lblStudentsEmpty.Visible = !hasStudents;

        if (lblStudentsEmpty.Visible)
            lblStudentsEmpty.BringToFront();

        UpdateActionButtons();
    }

    private void UpdatePaging()
    {
        var totalPages = totalCount <= 0
            ? 1
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        if (pageNumber < 1)
            pageNumber = 1;
        if (pageNumber > totalPages)
            pageNumber = totalPages;

        if (totalCount == 0)
        {
            lblStudentCount.Text = "No students";
        }
        else
        {
            var firstRow = (pageNumber - 1) * pageSize + 1;
            var lastRow = firstRow + currentStudents.Count - 1;
            lblStudentCount.Text = $"Showing {firstRow}–{lastRow} of {totalCount:N0} students";
        }

        lblStudentPageInfo.Text = $"Page {pageNumber} of {totalPages}";
        btnPrevStudentPage.Enabled = !isLoading && pageNumber > 1;
        btnNextStudentPage.Enabled = !isLoading && pageNumber < totalPages;
    }

    private void SetBusy(bool busy)
    {
        isLoading = busy;
        UseWaitCursor = busy;

        btnAddStudent.Enabled = !busy && lookupsLoaded;
        btnRefreshStudents.Enabled = !busy;
        btnStudentSearch.Enabled = !busy;
        btnStudentReset.Enabled = !busy;
        btnStudentsRetry.Enabled = !busy;
        txtStudentSearch.Enabled = !busy;
        cboProgramFilter.Enabled = !busy;
        cboYearLevelFilter.Enabled = !busy;
        cboStatusFilter.Enabled = !busy;

        UpdateActionButtons();
        UpdatePaging();
    }

    private void UpdateActionButtons()
    {
        var hasSelection = dgvStudents.SelectedRows.Count > 0 &&
                           dgvStudents.CurrentRow?.Tag is StudentListItem;

        btnViewStudent.Enabled = !isLoading && hasSelection;
        btnEditStudent.Enabled = !isLoading && hasSelection;
        btnChangeStatus.Enabled = !isLoading && hasSelection;
        btnDeleteStudent.Enabled = !isLoading && hasSelection && btnDeleteStudent.Visible;
    }

    private bool IsAdmin =>
        currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

    private void PopulateFilterOptions()
    {
        cboProgramFilter.Items.Clear();
        cboProgramFilter.Items.Add(new FilterOption(null, "All Programs"));
        foreach (var program in programs)
            cboProgramFilter.Items.Add(new FilterOption(program.ProgramId, program.ProgramCode));
        cboProgramFilter.SelectedIndex = 0;

        cboYearLevelFilter.Items.Clear();
        cboYearLevelFilter.Items.Add(new FilterOption(null, "All Year Levels"));
        foreach (var yearLevel in yearLevels)
            cboYearLevelFilter.Items.Add(new FilterOption(yearLevel.Id, yearLevel.Name));
        cboYearLevelFilter.SelectedIndex = 0;

        cboStatusFilter.Items.Clear();
        cboStatusFilter.Items.Add(new FilterOption(null, "All Statuses"));
        foreach (var status in statuses)
            cboStatusFilter.Items.Add(new FilterOption(status.Id, status.Name));
        cboStatusFilter.SelectedIndex = 0;
    }

    private async Task SearchAsync()
    {
        pageNumber = 1;
        await LoadStudentsAsync();
    }

    private async void btnStudentSearch_Click(object? sender, EventArgs e)
    {
        await SearchAsync();
    }

    private async void txtStudentSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;

        e.SuppressKeyPress = true;
        await SearchAsync();
    }

    private async void btnStudentReset_Click(object? sender, EventArgs e)
    {
        txtStudentSearch.Clear();

        if (cboProgramFilter.Items.Count > 0)
            cboProgramFilter.SelectedIndex = 0;
        if (cboYearLevelFilter.Items.Count > 0)
            cboYearLevelFilter.SelectedIndex = 0;
        if (cboStatusFilter.Items.Count > 0)
            cboStatusFilter.SelectedIndex = 0;

        pageNumber = 1;
        await LoadStudentsAsync();
    }

    private async void btnRefreshStudents_Click(object? sender, EventArgs e)
    {
        await EnsureLoadedAsync();
    }

    private async void btnStudentsRetry_Click(object? sender, EventArgs e)
    {
        lookupsLoaded = false;
        await EnsureLoadedAsync();
    }

    private async void btnPrevStudentPage_Click(object? sender, EventArgs e)
    {
        if (pageNumber <= 1)
            return;

        pageNumber--;
        await LoadStudentsAsync();
    }

    private async void btnNextStudentPage_Click(object? sender, EventArgs e)
    {
        var totalPages = totalCount <= 0
            ? 1
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        if (pageNumber >= totalPages)
            return;

        pageNumber++;
        await LoadStudentsAsync();
    }

    private async void btnAddStudent_Click(object? sender, EventArgs e)
    {
        if (!lookupsLoaded)
            return;

        using var form = new StudentEditForm(currentUser, programs, yearLevels, statuses, null);
        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        pageNumber = 1;
        if (await LoadStudentsAsync())
        {
            ShowSuccess(string.IsNullOrWhiteSpace(form.SavedStudentNo)
                ? "Student created."
                : $"Student {form.SavedStudentNo} created.");
        }
    }

    private async void btnEditStudent_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedStudent();
        if (selected is null)
            return;

        var details = await LoadStudentDetailsAsync(selected.StudentId);
        if (details is null)
            return;

        await EditStudentAsync(details);
    }

    private async void btnViewStudent_Click(object? sender, EventArgs e)
    {
        await ShowDetailsAsync();
    }

    private async void dgvStudents_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        await ShowDetailsAsync();
    }

    private async void btnChangeStatus_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedStudent();
        if (selected is null)
            return;

        await ChangeStatusAsync(selected.StudentId, selected.FullName, selected.StudentStatusId);
    }

    private async void btnDeleteStudent_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin)
            return;

        var selected = GetSelectedStudent();
        if (selected is null)
            return;

        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete student {selected.StudentNo} - {selected.FullName}?",
                "Delete Student",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteStudentAsync(selected.StudentId, currentUser.UserId);
            if (await LoadStudentsAsync())
                ShowSuccess($"Student {selected.StudentNo} deleted.");
        }
        catch (SqlException ex)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to delete the student. Please try again.");
        }
    }

    private async Task ShowDetailsAsync()
    {
        var selected = GetSelectedStudent();
        if (selected is null)
            return;

        SetBusy(true);

        try
        {
            var detailsTask = Database.GetStudentByIdAsync(selected.StudentId);
            var enrollmentsTask = Database.GetStudentEnrollmentsAsync(selected.StudentId);
            await Task.WhenAll(new Task[] { detailsTask, enrollmentsTask });

            var details = await detailsTask;
            var enrollments = await enrollmentsTask;

            SetBusy(false);

            if (details is null)
            {
                ShowError("Student not found.");
                return;
            }

            using var form = new StudentDetailsForm(details, enrollments);
            var result = form.ShowDialog(FindForm());
            if (result != DialogResult.OK)
                return;

            if (form.RequestedAction == StudentDetailsAction.Edit)
                await EditStudentAsync(details);
            else if (form.RequestedAction == StudentDetailsAction.ChangeStatus)
                await ChangeStatusAsync(details.StudentId, details.FullName, details.StudentStatusId);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to load student details. Please try again.");
        }
        finally
        {
            if (isLoading)
                SetBusy(false);
        }
    }

    private async Task<StudentDetails?> LoadStudentDetailsAsync(int studentId)
    {
        SetBusy(true);

        try
        {
            var details = await Database.GetStudentByIdAsync(studentId);
            if (details is null)
            {
                ShowError("Student not found.");
                return null;
            }

            return details;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to load student details. Please try again.");
            return null;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task EditStudentAsync(StudentDetails details)
    {
        using var form = new StudentEditForm(currentUser, programs, yearLevels, statuses, details);
        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        if (await LoadStudentsAsync())
            ShowSuccess($"Student {details.StudentNo} updated.");
    }

    private async Task ChangeStatusAsync(int studentId, string studentName, int currentStatusId)
    {
        using var form = new ChangeStudentStatusForm(
            currentUser, studentId, studentName, currentStatusId, statuses);

        if (form.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        if (await LoadStudentsAsync())
            ShowSuccess($"Status updated for {studentName}.");
    }

    private StudentListItem? GetSelectedStudent() =>
        dgvStudents.CurrentRow?.Tag as StudentListItem;

    private void ShowSuccess(string message)
    {
        lblStudentsStatus.Text = message;
        lblStudentsStatus.ForeColor = ThemeManager.SuccessColor;
        lblStudentsStatus.Visible = true;
        btnStudentsRetry.Visible = false;
    }

    private void ShowError(string message)
    {
        lblStudentsStatus.Text = message;
        lblStudentsStatus.ForeColor = ThemeManager.ErrorColor;
        lblStudentsStatus.Visible = true;
        btnStudentsRetry.Visible = true;
        btnStudentsRetry.BringToFront();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(32, 18),
            Name = "lblStudentsTitle",
            Text = "Students"
        };

        var subtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Location = new Point(34, 64),
            Name = "lblStudentsSubtitle",
            Text = "Manage student records."
        };

        btnAddStudent = CreateButton("Add Student", "btnAddStudent", 704, 20, 150, 36, primary: true);
        btnAddStudent.Enabled = false;
        btnAddStudent.Click += btnAddStudent_Click;

        btnRefreshStudents = CreateButton("Refresh", "btnRefreshStudents", 864, 20, 164, 36, primary: false);
        btnRefreshStudents.Click += btnRefreshStudents_Click;

        var lblSearch = CreateFilterLabel("SEARCH", 32, 84);
        var lblProgram = CreateFilterLabel("PROGRAM", 292, 84);
        var lblYearLevel = CreateFilterLabel("YEAR LEVEL", 482, 84);
        var lblStatus = CreateFilterLabel("STATUS", 642, 84);

        txtStudentSearch = new TextBox
        {
            AccessibleName = "Search students",
            Font = new Font("Segoe UI", 9F),
            Location = new Point(32, 104),
            Name = "txtStudentSearch",
            PlaceholderText = "Student no, ID, name, or email",
            Size = new Size(250, 30)
        };
        txtStudentSearch.KeyDown += txtStudentSearch_KeyDown;

        cboProgramFilter = CreateFilterCombo("cboProgramFilter", 292, 104, 180);
        cboProgramFilter.AccessibleName = "Program filter";
        cboYearLevelFilter = CreateFilterCombo("cboYearLevelFilter", 482, 104, 150);
        cboYearLevelFilter.AccessibleName = "Year level filter";
        cboStatusFilter = CreateFilterCombo("cboStatusFilter", 642, 104, 160);
        cboStatusFilter.AccessibleName = "Status filter";

        btnStudentSearch = CreateButton("Search", "btnStudentSearch", 812, 104, 90, 30, primary: true);
        btnStudentSearch.Click += btnStudentSearch_Click;

        btnStudentReset = CreateButton("Reset", "btnStudentReset", 912, 104, 80, 30, primary: false);
        btnStudentReset.Click += btnStudentReset_Click;

        lblStudentsStatus = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(32, 138),
            Name = "lblStudentsStatus",
            Size = new Size(880, 20),
            Text = "Loading students...",
            TextAlign = ContentAlignment.MiddleLeft,
            Visible = true
        };

        btnStudentsRetry = CreateButton("Retry", "btnStudentsRetry", 920, 134, 108, 26, primary: false);
        btnStudentsRetry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnStudentsRetry.Visible = false;
        btnStudentsRetry.Click += btnStudentsRetry_Click;

        studentsGridPanel = new Panel
        {
            AccessibleName = "Students list panel",
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.White,
            Location = new Point(32, 164),
            Name = "studentsGridPanel",
            Size = new Size(996, 344)
        };

        dgvStudents = CreateStudentsGrid();
        dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
        dgvStudents.CellDoubleClick += dgvStudents_CellDoubleClick;

        lblStudentsEmpty = new Label
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Name = "lblStudentsEmpty",
            Text = "No students found.\r\nAdjust your search or filters, or add a new student.",
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        studentsGridPanel.Controls.Add(dgvStudents);
        studentsGridPanel.Controls.Add(lblStudentsEmpty);

        btnViewStudent = CreateButton("View", "btnViewStudent", 32, 518, 76, 32, primary: false);
        btnViewStudent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnViewStudent.Click += btnViewStudent_Click;

        btnEditStudent = CreateButton("Edit", "btnEditStudent", 116, 518, 76, 32, primary: false);
        btnEditStudent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEditStudent.Click += btnEditStudent_Click;

        btnChangeStatus = CreateButton("Change Status", "btnChangeStatus", 200, 518, 126, 32, primary: false);
        btnChangeStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnChangeStatus.Click += btnChangeStatus_Click;

        btnDeleteStudent = CreateButton("Delete", "btnDeleteStudent", 334, 518, 100, 32, primary: false);
        btnDeleteStudent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDeleteStudent.ForeColor = Color.Firebrick;
        btnDeleteStudent.Visible = IsAdmin;
        btnDeleteStudent.Click += btnDeleteStudent_Click;

        btnViewStudent.Enabled = false;
        btnEditStudent.Enabled = false;
        btnChangeStatus.Enabled = false;
        btnDeleteStudent.Enabled = false;

        lblStudentCount = new Label
        {
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(32, 566),
            Name = "lblStudentCount",
            Text = "0 students"
        };

        btnPrevStudentPage = CreateButton("Previous", "btnPrevStudentPage", 760, 562, 80, 30, primary: false);
        btnPrevStudentPage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnPrevStudentPage.Enabled = false;
        btnPrevStudentPage.Click += btnPrevStudentPage_Click;

        lblStudentPageInfo = new Label
        {
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(848, 566),
            Name = "lblStudentPageInfo",
            Size = new Size(90, 22),
            Text = "Page 1 of 1",
            TextAlign = ContentAlignment.MiddleCenter
        };

        btnNextStudentPage = CreateButton("Next", "btnNextStudentPage", 946, 562, 82, 30, primary: false);
        btnNextStudentPage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnNextStudentPage.Enabled = false;
        btnNextStudentPage.Click += btnNextStudentPage_Click;

        Controls.Add(title);
        Controls.Add(subtitle);
        Controls.Add(btnAddStudent);
        Controls.Add(btnRefreshStudents);
        Controls.Add(lblSearch);
        Controls.Add(lblProgram);
        Controls.Add(lblYearLevel);
        Controls.Add(lblStatus);
        Controls.Add(txtStudentSearch);
        Controls.Add(cboProgramFilter);
        Controls.Add(cboYearLevelFilter);
        Controls.Add(cboStatusFilter);
        Controls.Add(btnStudentSearch);
        Controls.Add(btnStudentReset);
        Controls.Add(lblStudentsStatus);
        Controls.Add(btnStudentsRetry);
        Controls.Add(studentsGridPanel);
        Controls.Add(btnViewStudent);
        Controls.Add(btnEditStudent);
        Controls.Add(btnChangeStatus);
        Controls.Add(btnDeleteStudent);
        Controls.Add(lblStudentCount);
        Controls.Add(btnPrevStudentPage);
        Controls.Add(lblStudentPageInfo);
        Controls.Add(btnNextStudentPage);
    }

    private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateActionButtons();
    }

    private static DataGridView CreateStudentsGrid()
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
            AccessibleName = "Students list",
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
            Name = "dgvStudents",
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
                HeaderText = "Student No",
                Name = "colStudentNo",
                FillWeight = 12F,
                MinimumWidth = 120,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Student ID",
                Name = "colStudentIdNumber",
                FillWeight = 14F,
                MinimumWidth = 130,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Full Name",
                Name = "colFullName",
                FillWeight = 20F,
                MinimumWidth = 170,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Email",
                Name = "colEmail",
                FillWeight = 18F,
                MinimumWidth = 160,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Program",
                Name = "colProgram",
                FillWeight = 9F,
                MinimumWidth = 80,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Year Level",
                Name = "colYearLevel",
                FillWeight = 11F,
                MinimumWidth = 100,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                Name = "colStatus",
                FillWeight = 7F,
                MinimumWidth = 60,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Date Admitted",
                Name = "colDateAdmitted",
                FillWeight = 14F,
                MinimumWidth = 130,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

        if (grid.Columns["colStatus"] is DataGridViewColumn statusColumn)
            statusColumn.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        return grid;
    }

    private static Button CreateButton(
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

    private static Label CreateFilterLabel(string text, int x, int y) => new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
        ForeColor = Color.Gray,
        Location = new Point(x, y),
        Text = text
    };

    private static ComboBox CreateFilterCombo(string name, int x, int y, int width) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = new Font("Segoe UI", 9F),
        FormattingEnabled = true,
        Location = new Point(x, y),
        Name = name,
        Size = new Size(width, 30)
    };

    private static Color StatusColor(string status) => status switch
    {
        "Active" => ThemeManager.SuccessColor,
        "Inactive" => ThemeManager.TextSecondary,
        "Graduated" => ThemeManager.InfoColor,
        "Dropped" => ThemeManager.ErrorColor,
        _ => ThemeManager.TextPrimary
    };

    private sealed record FilterOption(int? Id, string Name)
    {
        public override string ToString() => Name;
    }
}
