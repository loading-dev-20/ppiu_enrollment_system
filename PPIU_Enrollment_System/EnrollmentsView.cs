using System.Diagnostics;
using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class EnrollmentsView : UserControl, ILoadablePage
{
    private const int DefaultPageSize = 20;

    private readonly UserAccount currentUser;
    private readonly List<EnrollmentListItem> currentEnrollments = new();
    private int pageSize = DefaultPageSize;

    private IReadOnlyList<AcademicTermOption> terms = Array.Empty<AcademicTermOption>();
    private IReadOnlyList<LookupOption> statuses = Array.Empty<LookupOption>();

    private int pageNumber = 1;
    private int totalCount;
    private bool isLoading;
    private bool lookupsLoaded;

    private TextBox txtEnrollmentSearch = null!;
    private ComboBox cboTermFilter = null!;
    private ComboBox cboEnrollmentStatusFilter = null!;
    private Button btnNewEnrollment = null!;
    private Button btnRefreshEnrollments = null!;
    private Button btnEnrollmentSearch = null!;
    private Button btnEnrollmentReset = null!;
    private Button btnEnrollmentsRetry = null!;
    private Label lblEnrollmentsStatus = null!;
    private Panel enrollmentsGridPanel = null!;
    private DataGridView dgvEnrollments = null!;
    private Label lblEnrollmentsEmpty = null!;
    private Button btnManageEnrollment = null!;
    private Button btnDeleteEnrollment = null!;
    private Label lblEnrollmentCount = null!;
    private Label lblEnrollmentPageInfo = null!;
    private Button btnPrevEnrollmentPage = null!;
    private Button btnNextEnrollmentPage = null!;

    public EnrollmentsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "enrollmentsPage";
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
                var termsTask = Database.GetAcademicTermsAsync(includeInactive: true);
                var statusesTask = Database.GetEnrollmentStatusesAsync();
                await Task.WhenAll(new Task[] { termsTask, statusesTask });

                terms = await termsTask;
                statuses = await statusesTask;

                PopulateFilterOptions();
                lookupsLoaded = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowError("Unable to load enrollment options. Please try again.");
                return;
            }
            finally
            {
                SetBusy(false);
            }
        }

        await LoadEnrollmentsAsync();
    }

    private async Task<bool> LoadEnrollmentsAsync()
    {
        if (isLoading)
            return false;

        SetBusy(true);
        lblEnrollmentsStatus.Text = "Loading enrollments...";
        lblEnrollmentsStatus.ForeColor = Color.Gray;
        lblEnrollmentsStatus.Visible = true;
        btnEnrollmentsRetry.Visible = false;

        try
        {
            var result = await Database.GetEnrollmentsAsync(
                txtEnrollmentSearch.Text.Trim(),
                (cboTermFilter.SelectedItem as FilterOption)?.Id,
                (cboEnrollmentStatusFilter.SelectedItem as FilterOption)?.Id,
                pageNumber,
                pageSize);

            currentEnrollments.Clear();
            currentEnrollments.AddRange(result.Enrollments);
            totalCount = result.TotalCount;

            PopulateGrid();
            UpdatePaging();
            lblEnrollmentsStatus.Visible = false;
            ThemeManager.Apply(this);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to load enrollments. Please try again.");
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void PopulateGrid()
    {
        dgvEnrollments.Rows.Clear();

        foreach (var enrollment in currentEnrollments)
        {
            var rowIndex = dgvEnrollments.Rows.Add(
                enrollment.StudentNo,
                enrollment.StudentName,
                enrollment.ProgramCode,
                enrollment.TermName,
                enrollment.EnrollmentDate.ToString("dd MMM yyyy"),
                enrollment.StatusName,
                enrollment.TotalUnits.ToString("0.##"));

            var row = dgvEnrollments.Rows[rowIndex];
            row.Tag = enrollment;
            row.Cells["colEnrollmentStatus"].Style.ForeColor =
                StatusColor(enrollment.StatusName);
        }

        dgvEnrollments.ClearSelection();
        dgvEnrollments.CurrentCell = null;

        var hasEnrollments = currentEnrollments.Count > 0;
        dgvEnrollments.Visible = hasEnrollments;
        lblEnrollmentsEmpty.Visible = !hasEnrollments;

        if (lblEnrollmentsEmpty.Visible)
            lblEnrollmentsEmpty.BringToFront();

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
            lblEnrollmentCount.Text = "No enrollments";
        }
        else
        {
            var firstRow = (pageNumber - 1) * pageSize + 1;
            var lastRow = firstRow + currentEnrollments.Count - 1;
            lblEnrollmentCount.Text = $"Showing {firstRow}–{lastRow} of {totalCount:N0} enrollments";
        }

        lblEnrollmentPageInfo.Text = $"Page {pageNumber} of {totalPages}";
        btnPrevEnrollmentPage.Enabled = !isLoading && pageNumber > 1;
        btnNextEnrollmentPage.Enabled = !isLoading && pageNumber < totalPages;
    }

    private void SetBusy(bool busy)
    {
        isLoading = busy;
        UseWaitCursor = busy;

        btnNewEnrollment.Enabled = !busy && lookupsLoaded;
        btnRefreshEnrollments.Enabled = !busy;
        btnEnrollmentSearch.Enabled = !busy;
        btnEnrollmentReset.Enabled = !busy;
        btnEnrollmentsRetry.Enabled = !busy;
        txtEnrollmentSearch.Enabled = !busy;
        cboTermFilter.Enabled = !busy;
        cboEnrollmentStatusFilter.Enabled = !busy;

        UpdateActionButtons();
        UpdatePaging();
    }

    private void UpdateActionButtons()
    {
        var hasSelection = dgvEnrollments.SelectedRows.Count > 0 &&
                           dgvEnrollments.CurrentRow?.Tag is EnrollmentListItem;

        btnManageEnrollment.Enabled = !isLoading && hasSelection;
        btnDeleteEnrollment.Enabled = !isLoading && hasSelection && btnDeleteEnrollment.Visible;
    }

    private bool IsAdmin =>
        currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

    private void PopulateFilterOptions()
    {
        cboTermFilter.Items.Clear();
        cboTermFilter.Items.Add(new FilterOption(null, "All Terms"));
        foreach (var term in terms)
            cboTermFilter.Items.Add(new FilterOption(term.TermId, term.TermName));
        cboTermFilter.SelectedIndex = 0;

        cboEnrollmentStatusFilter.Items.Clear();
        cboEnrollmentStatusFilter.Items.Add(new FilterOption(null, "All Statuses"));
        foreach (var status in statuses)
            cboEnrollmentStatusFilter.Items.Add(new FilterOption(status.Id, status.Name));
        cboEnrollmentStatusFilter.SelectedIndex = 0;
    }

    private EnrollmentListItem? GetSelectedEnrollment() =>
        dgvEnrollments.CurrentRow?.Tag as EnrollmentListItem;

    private async Task SearchAsync()
    {
        pageNumber = 1;
        await LoadEnrollmentsAsync();
    }

    private async void btnEnrollmentSearch_Click(object? sender, EventArgs e)
    {
        await SearchAsync();
    }

    private async void txtEnrollmentSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;

        e.SuppressKeyPress = true;
        await SearchAsync();
    }

    private async void btnEnrollmentReset_Click(object? sender, EventArgs e)
    {
        txtEnrollmentSearch.Clear();

        if (cboTermFilter.Items.Count > 0)
            cboTermFilter.SelectedIndex = 0;
        if (cboEnrollmentStatusFilter.Items.Count > 0)
            cboEnrollmentStatusFilter.SelectedIndex = 0;

        pageNumber = 1;
        await LoadEnrollmentsAsync();
    }

    private async void btnRefreshEnrollments_Click(object? sender, EventArgs e)
    {
        await EnsureLoadedAsync();
    }

    private async void btnEnrollmentsRetry_Click(object? sender, EventArgs e)
    {
        lookupsLoaded = false;
        await EnsureLoadedAsync();
    }

    private async void btnPrevEnrollmentPage_Click(object? sender, EventArgs e)
    {
        if (pageNumber <= 1)
            return;

        pageNumber--;
        await LoadEnrollmentsAsync();
    }

    private async void btnNextEnrollmentPage_Click(object? sender, EventArgs e)
    {
        var totalPages = totalCount <= 0
            ? 1
            : (int)Math.Ceiling(totalCount / (double)pageSize);

        if (pageNumber >= totalPages)
            return;

        pageNumber++;
        await LoadEnrollmentsAsync();
    }

    private async void btnNewEnrollment_Click(object? sender, EventArgs e)
    {
        if (!lookupsLoaded || isLoading)
            return;

        SetBusy(true);

        try
        {
            var studentPage = await Database.GetStudentsAsync(
                search: null,
                programId: null,
                yearLevelId: null,
                studentStatusId: null,
                pageNumber: 1,
                pageSize: 200);

            var activeStudents = studentPage.Students
                .Where(student => student.StatusName.Equals(
                    "Active", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (activeStudents.Count == 0)
            {
                ShowError("No active students are available for enrollment.");
                return;
            }

            SetBusy(false);

            using var form = new NewEnrollmentForm(currentUser, activeStudents, terms);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            txtEnrollmentSearch.Clear();
            if (cboTermFilter.Items.Count > 0)
                cboTermFilter.SelectedIndex = 0;
            if (cboEnrollmentStatusFilter.Items.Count > 0)
                cboEnrollmentStatusFilter.SelectedIndex = 0;
            pageNumber = 1;

            if (await LoadEnrollmentsAsync())
                ShowSuccess($"Enrollment #{form.CreatedEnrollmentId} created.");

            await ManageEnrollmentAsync(form.CreatedEnrollmentId);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to create the enrollment. Please try again.");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void btnManageEnrollment_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedEnrollment();
        if (selected is null)
            return;

        await ManageEnrollmentAsync(selected.EnrollmentId);
    }

    private async void btnDeleteEnrollment_Click(object? sender, EventArgs e)
    {
        if (!IsAdmin)
            return;

        var selected = GetSelectedEnrollment();
        if (selected is null)
            return;

        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete the {selected.TermName} enrollment for {selected.StudentName}?",
                "Delete Enrollment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteEnrollmentAsync(selected.EnrollmentId, currentUser.UserId);
            if (await LoadEnrollmentsAsync())
                ShowSuccess($"Enrollment for {selected.StudentName} deleted.");
        }
        catch (SqlException ex)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to delete the enrollment. Please try again.");
        }
    }

    private async void dgvEnrollments_CellDoubleClick(
        object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        await ManageEnrollmentAsync(GetSelectedEnrollment()?.EnrollmentId ?? 0);
    }

    private async Task ManageEnrollmentAsync(int enrollmentId)
    {
        if (enrollmentId <= 0)
            return;

        SetBusy(true);

        EnrollmentDetails? details;

        try
        {
            details = await Database.GetEnrollmentByIdAsync(enrollmentId);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to load the enrollment. Please try again.");
            SetBusy(false);
            return;
        }

        SetBusy(false);

        if (details is null)
        {
            ShowError("Enrollment not found.");
            return;
        }

        using var form = new ManageEnrollmentForm(currentUser, details);
        form.ShowDialog(FindForm());

        if (form.HasChanges && await LoadEnrollmentsAsync())
            ShowSuccess("Enrollment updated.");
    }

    private void ShowSuccess(string message)
    {
        lblEnrollmentsStatus.Text = message;
        lblEnrollmentsStatus.ForeColor = ThemeManager.SuccessColor;
        lblEnrollmentsStatus.Visible = true;
        btnEnrollmentsRetry.Visible = false;
    }

    private void ShowError(string message)
    {
        lblEnrollmentsStatus.Text = message;
        lblEnrollmentsStatus.ForeColor = ThemeManager.ErrorColor;
        lblEnrollmentsStatus.Visible = true;
        btnEnrollmentsRetry.Visible = true;
        btnEnrollmentsRetry.BringToFront();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(32, 18),
            Name = "lblEnrollmentsTitle",
            Text = "Enrollments"
        };

        var subtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Location = new Point(34, 64),
            Name = "lblEnrollmentsSubtitle",
            Text = "Manage student enrollments."
        };

        btnNewEnrollment = CreateButton(
            "New Enrollment", "btnNewEnrollment", 704, 20, 150, 36, primary: true);
        btnNewEnrollment.Enabled = false;
        btnNewEnrollment.Click += btnNewEnrollment_Click;

        btnRefreshEnrollments = CreateButton(
            "Refresh", "btnRefreshEnrollments", 864, 20, 164, 36, primary: false);
        btnRefreshEnrollments.Click += btnRefreshEnrollments_Click;

        var lblSearch = CreateFilterLabel("SEARCH", 32, 84);
        var lblTerm = CreateFilterLabel("TERM", 286, 84);
        var lblStatus = CreateFilterLabel("STATUS", 560, 84);

        txtEnrollmentSearch = new TextBox
        {
            AccessibleName = "Search enrollments",
            Font = new Font("Segoe UI", 9F),
            Location = new Point(32, 104),
            Name = "txtEnrollmentSearch",
            PlaceholderText = "Student no or name",
            Size = new Size(240, 30)
        };
        txtEnrollmentSearch.KeyDown += txtEnrollmentSearch_KeyDown;

        cboTermFilter = CreateFilterCombo("cboTermFilter", 286, 104, 260);
        cboTermFilter.AccessibleName = "Term filter";

        cboEnrollmentStatusFilter = CreateFilterCombo(
            "cboEnrollmentStatusFilter", 560, 104, 180);
        cboEnrollmentStatusFilter.AccessibleName = "Enrollment status filter";

        btnEnrollmentSearch = CreateButton(
            "Search", "btnEnrollmentSearch", 754, 104, 90, 30, primary: true);
        btnEnrollmentSearch.Click += btnEnrollmentSearch_Click;

        btnEnrollmentReset = CreateButton(
            "Reset", "btnEnrollmentReset", 854, 104, 80, 30, primary: false);
        btnEnrollmentReset.Click += btnEnrollmentReset_Click;

        lblEnrollmentsStatus = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(32, 138),
            Name = "lblEnrollmentsStatus",
            Size = new Size(880, 20),
            Text = "Loading enrollments...",
            TextAlign = ContentAlignment.MiddleLeft,
            Visible = true
        };

        btnEnrollmentsRetry = CreateButton(
            "Retry", "btnEnrollmentsRetry", 920, 134, 108, 26, primary: false);
        btnEnrollmentsRetry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEnrollmentsRetry.Visible = false;
        btnEnrollmentsRetry.Click += btnEnrollmentsRetry_Click;

        enrollmentsGridPanel = new Panel
        {
            AccessibleName = "Enrollments list panel",
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.White,
            Location = new Point(32, 164),
            Name = "enrollmentsGridPanel",
            Size = new Size(996, 344)
        };

        dgvEnrollments = CreateEnrollmentsGrid();
        dgvEnrollments.SelectionChanged += (_, _) => UpdateActionButtons();
        dgvEnrollments.CellDoubleClick += dgvEnrollments_CellDoubleClick;

        lblEnrollmentsEmpty = new Label
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Name = "lblEnrollmentsEmpty",
            Text = "No enrollments found.\r\nAdjust your search or filters, or create a new enrollment.",
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        enrollmentsGridPanel.Controls.Add(dgvEnrollments);
        enrollmentsGridPanel.Controls.Add(lblEnrollmentsEmpty);

        btnManageEnrollment = CreateButton(
            "Manage Enrollment", "btnManageEnrollment", 32, 518, 160, 32, primary: false);
        btnManageEnrollment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnManageEnrollment.Enabled = false;
        btnManageEnrollment.Click += btnManageEnrollment_Click;

        btnDeleteEnrollment = CreateButton(
            "Delete", "btnDeleteEnrollment", 200, 518, 100, 32, primary: false);
        btnDeleteEnrollment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDeleteEnrollment.ForeColor = Color.Firebrick;
        btnDeleteEnrollment.Enabled = false;
        btnDeleteEnrollment.Visible = IsAdmin;
        btnDeleteEnrollment.Click += btnDeleteEnrollment_Click;

        lblEnrollmentCount = new Label
        {
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(32, 566),
            Name = "lblEnrollmentCount",
            Text = "0 enrollments"
        };

        btnPrevEnrollmentPage = CreateButton(
            "Previous", "btnPrevEnrollmentPage", 760, 562, 80, 30, primary: false);
        btnPrevEnrollmentPage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnPrevEnrollmentPage.Enabled = false;
        btnPrevEnrollmentPage.Click += btnPrevEnrollmentPage_Click;

        lblEnrollmentPageInfo = new Label
        {
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(848, 566),
            Name = "lblEnrollmentPageInfo",
            Size = new Size(90, 22),
            Text = "Page 1 of 1",
            TextAlign = ContentAlignment.MiddleCenter
        };

        btnNextEnrollmentPage = CreateButton(
            "Next", "btnNextEnrollmentPage", 946, 562, 82, 30, primary: false);
        btnNextEnrollmentPage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnNextEnrollmentPage.Enabled = false;
        btnNextEnrollmentPage.Click += btnNextEnrollmentPage_Click;

        Controls.Add(title);
        Controls.Add(subtitle);
        Controls.Add(btnNewEnrollment);
        Controls.Add(btnRefreshEnrollments);
        Controls.Add(lblSearch);
        Controls.Add(lblTerm);
        Controls.Add(lblStatus);
        Controls.Add(txtEnrollmentSearch);
        Controls.Add(cboTermFilter);
        Controls.Add(cboEnrollmentStatusFilter);
        Controls.Add(btnEnrollmentSearch);
        Controls.Add(btnEnrollmentReset);
        Controls.Add(lblEnrollmentsStatus);
        Controls.Add(btnEnrollmentsRetry);
        Controls.Add(enrollmentsGridPanel);
        Controls.Add(btnManageEnrollment);
        Controls.Add(btnDeleteEnrollment);
        Controls.Add(lblEnrollmentCount);
        Controls.Add(btnPrevEnrollmentPage);
        Controls.Add(lblEnrollmentPageInfo);
        Controls.Add(btnNextEnrollmentPage);
    }

    private static DataGridView CreateEnrollmentsGrid()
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
            AccessibleName = "Enrollments list",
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
            Name = "dgvEnrollments",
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
                HeaderText = "Student Name",
                Name = "colStudentName",
                FillWeight = 19F,
                MinimumWidth = 170,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Program",
                Name = "colProgram",
                FillWeight = 10F,
                MinimumWidth = 95,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Term",
                Name = "colTerm",
                FillWeight = 24F,
                MinimumWidth = 210,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Enrollment Date",
                Name = "colEnrollmentDate",
                FillWeight = 15F,
                MinimumWidth = 150,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                Name = "colEnrollmentStatus",
                FillWeight = 10F,
                MinimumWidth = 95,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Units",
                Name = "colUnits",
                FillWeight = 8F,
                MinimumWidth = 75,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

        if (grid.Columns["colEnrollmentStatus"] is DataGridViewColumn statusColumn)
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
        "Pending" => ThemeManager.WarningColor,
        "Enrolled" => ThemeManager.SuccessColor,
        "Dropped" => ThemeManager.ErrorColor,
        "Completed" => ThemeManager.InfoColor,
        _ => ThemeManager.TextPrimary
    };

    private sealed record FilterOption(int? Id, string Name)
    {
        public override string ToString() => Name;
    }
}
