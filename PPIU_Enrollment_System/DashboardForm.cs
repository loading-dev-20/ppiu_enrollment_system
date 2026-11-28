using System.Drawing.Drawing2D;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

public partial class DashboardForm : Form
{
    private readonly UserAccount currentUser;
    private readonly Dictionary<string, Label> statValues = new();
    private readonly Dictionary<string, Button> sidebarButtons = new();
    private readonly Dictionary<string, UserControl> featureViews = new();
    private DataGridView dgvActivity = null!;
    private Panel pageTemplatePanel = null!;
    private Label lblPageTitle = null!;
    private Label lblDesignAreaTitle = null!;
    private UserControl? activeFeatureView;

    private static readonly Font SidebarFont = new("Segoe UI", 10F, FontStyle.Regular);
    private static readonly Font SidebarActiveFont = new("Segoe UI", 10F, FontStyle.Bold);

    public DashboardForm(UserAccount user)
    {
        currentUser = user;
        InitializeComponent();

        lblWelcome.Text = $"Welcome, {user.FullName}";
        lblRole.Text = $"Role: {user.Role}    •    Username: {user.Username}";
        lblEmail.Text = string.IsNullOrWhiteSpace(user.Email) ? string.Empty : $"Email: {user.Email}";
        lblEmail.Visible = !string.IsNullOrWhiteSpace(user.Email);

        BuildSidebar();
        BuildStatCards();
        BuildActivityGrid();
        BuildPageTemplate();
        SetActiveSidebar("Dashboard");
        Shown += async (_, _) => await LoadDashboardAsync();
    }

    private void BuildStatCards()
    {
        var cards = new (string Key, string Title)[]
        {
            ("TotalStudents", "Total Students"),
            ("ActiveStudents", "Active Students"),
            ("ActivePrograms", "Active Programs"),
            ("ActiveSubjects", "Active Subjects"),
            ("ActiveSections", "Active Sections"),
            ("TotalEnrollments", "Total Enrollments"),
            ("EnrolledCount", "Enrolled"),
            ("PendingCount", "Pending"),
        };

        statsPanel.SuspendLayout();

        foreach (var (key, title) in cards)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(6)
            };

            var accent = new Panel
            {
                BackColor = Color.FromArgb(128, 0, 0),
                Dock = DockStyle.Left,
                Width = 4
            };

            var value = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                Location = new Point(18, 10),
                Name = $"lbl{key}",
                Text = "—"
            };

            var caption = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(110, 110, 110),
                Location = new Point(20, 50),
                Text = title
            };

            card.Controls.Add(caption);
            card.Controls.Add(value);
            card.Controls.Add(accent);
            statsPanel.Controls.Add(card);
            statValues[key] = value;
        }

        statsPanel.ResumeLayout();
    }

    private void BuildSidebar()
    {
        var menu = new[]
        {
            "Dashboard",
            "Students",
            "Enrollments",
            "Programs",
            "Subjects",
            "Sections",
            "Instructors",
            "Academic Terms",
            "Reports",
            "Users",
            "Settings",
        };

        var menuCaption = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(140, 140, 150),
            Location = new Point(20, 22),
            Text = "MENU"
        };
        sidebarPanel.Controls.Add(menuCaption);

        var y = 56;
        var isAdmin = currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        foreach (var text in menu)
        {
            if (!isAdmin && text is "Users" or "Settings")
                continue;

            var button = new Button
            {
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(12, y),
                Name = $"btnSidebar{text.Replace(" ", string.Empty)}",
                Padding = new Padding(16, 0, 0, 0),
                Size = new Size(196, 38),
                TabStop = false,
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.AccessibleName = text;
            button.Click += (_, _) => ShowPage(text);

            ApplySidebarButtonState(button, false);
            sidebarButtons[text] = button;
            sidebarPanel.Controls.Add(button);
            y += 42;
        }

        var footer = new Label
        {
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(120, 120, 130),
            Location = new Point(20, sidebarPanel.Height - 40),
            Text = "v1.0"
        };
        sidebarPanel.Controls.Add(footer);
    }

    private static void ApplySidebarButtonState(Button button, bool active)
    {
        button.BackColor = active ? Color.FromArgb(128, 0, 0) : Color.FromArgb(32, 32, 36);
        button.Font = active ? SidebarActiveFont : SidebarFont;
        button.ForeColor = active ? Color.White : Color.FromArgb(210, 210, 215);
        button.FlatAppearance.MouseDownBackColor = active
            ? Color.FromArgb(110, 0, 0)
            : Color.FromArgb(45, 45, 50);
        button.FlatAppearance.MouseOverBackColor = active
            ? Color.FromArgb(128, 0, 0)
            : Color.FromArgb(55, 55, 60);
    }

    private void SetActiveSidebar(string pageName)
    {
        foreach (var (name, button) in sidebarButtons)
            ApplySidebarButtonState(button, name == pageName);
    }

    private void BuildPageTemplate()
    {
        pageTemplatePanel = new Panel
        {
            BackColor = Color.FromArgb(245, 247, 250),
            Dock = DockStyle.Fill,
            Name = "pageTemplatePanel",
            Visible = false
        };

        lblPageTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(32, 18),
            Name = "lblPageTitle",
            Text = "Students"
        };

        var lblPageSubtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Location = new Point(34, 66),
            Name = "lblPageSubtitle",
            Text = "Blank page template — feature not built yet."
        };

        var designCanvas = new Panel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.White,
            Location = new Point(32, 100),
            Name = "pageDesignCanvas",
            Size = new Size(996, 496)
        };
        designCanvas.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(190, 190, 200))
            {
                DashStyle = DashStyle.Dash
            };
            e.Graphics.DrawRectangle(pen, 0, 0, designCanvas.Width - 1, designCanvas.Height - 1);
        };

        lblDesignAreaTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 60, 60),
            Location = new Point(20, 16),
            Name = "lblDesignAreaTitle",
            Text = "Design area for Students"
        };

        var lblDesignAreaHint = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(22, 46),
            MaximumSize = new Size(700, 0),
            Name = "lblDesignAreaHint",
            Text = "Use this blank canvas to design the page. The final build will follow your PNG."
        };

        designCanvas.Controls.Add(lblDesignAreaHint);
        designCanvas.Controls.Add(lblDesignAreaTitle);
        pageTemplatePanel.Controls.Add(designCanvas);
        pageTemplatePanel.Controls.Add(lblPageSubtitle);
        pageTemplatePanel.Controls.Add(lblPageTitle);

        contentPanel.Controls.Add(pageTemplatePanel);
        pageTemplatePanel.BringToFront();
    }

    private void ShowPage(string pageName)
    {
        if (pageName == "Dashboard")
        {
            HideActiveFeature();
            pageTemplatePanel.Visible = false;
            SetDashboardContentVisible(true);
            SetActiveSidebar("Dashboard");
            Text = "PPIU Enrollment System - Dashboard";
            return;
        }

        if (IsFeaturePage(pageName))
        {
            ShowFeaturePage(pageName);
            return;
        }

        HideActiveFeature();
        SetDashboardContentVisible(false);
        lblPageTitle.Text = pageName;
        lblDesignAreaTitle.Text = $"Design area for {pageName}";
        pageTemplatePanel.Visible = true;
        pageTemplatePanel.BringToFront();
        SetActiveSidebar(pageName);
        Text = $"PPIU Enrollment System - {pageName}";
    }

    private static bool IsFeaturePage(string pageName) => pageName is
        "Students" or
        "Enrollments" or
        "Programs" or
        "Subjects" or
        "Sections" or
        "Instructors" or
        "Academic Terms" or
        "Reports" or
        "Users" or
        "Settings";

    private UserControl CreateFeatureView(string pageName) => pageName switch
    {
        "Students" => new StudentsView(currentUser),
        "Enrollments" => new EnrollmentsView(currentUser),
        "Programs" => new ProgramsView(currentUser),
        "Subjects" => new SubjectsView(currentUser),
        "Sections" => new SectionsView(currentUser),
        "Instructors" => new InstructorsView(currentUser),
        "Academic Terms" => new AcademicTermsView(currentUser),
        "Reports" => new ReportsView(),
        "Users" => new UsersView(currentUser),
        "Settings" => new SettingsView(currentUser),
        _ => throw new InvalidOperationException($"Unknown feature page: {pageName}")
    };

    private void ShowFeaturePage(string pageName)
    {
        SetDashboardContentVisible(false);
        pageTemplatePanel.Visible = false;

        if (!featureViews.TryGetValue(pageName, out var view))
        {
            view = CreateFeatureView(pageName);
            view.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(view);
            featureViews[pageName] = view;
            ThemeManager.Apply(view);
        }

        if (activeFeatureView is not null)
            activeFeatureView.Visible = false;

        view.Visible = true;
        view.BringToFront();
        activeFeatureView = view;
        ThemeManager.Apply(view);

        SetActiveSidebar(pageName);
        Text = $"PPIU Enrollment System - {pageName}";

        if (view is ILoadablePage loadable)
            _ = loadable.EnsureLoadedAsync();
    }

    private void HideActiveFeature()
    {
        if (activeFeatureView is null)
            return;

        activeFeatureView.Visible = false;
        activeFeatureView = null;
    }

    private void SetDashboardContentVisible(bool visible)
    {
        lblWelcome.Visible = visible;
        lblRole.Visible = visible;
        lblEmail.Visible = visible && !string.IsNullOrWhiteSpace(lblEmail.Text);
        lblTerm.Visible = visible;
        lblTermCaption.Visible = visible;
        btnRefresh.Visible = visible;
        statsPanel.Visible = visible;
        activityPanel.Visible = visible;
    }

    private void BuildActivityGrid()
    {
        var timeColumn = new DataGridViewTextBoxColumn
        {
            HeaderText = "Time",
            FillWeight = 16F,
            MinimumWidth = 110,
            Name = "colTime",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

        var userColumn = new DataGridViewTextBoxColumn
        {
            HeaderText = "User",
            FillWeight = 22F,
            MinimumWidth = 150,
            Name = "colUser",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

        var actionColumn = new DataGridViewTextBoxColumn
        {
            HeaderText = "Action",
            FillWeight = 16F,
            MinimumWidth = 110,
            Name = "colAction",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

        var detailsColumn = new DataGridViewTextBoxColumn
        {
            HeaderText = "Details",
            FillWeight = 46F,
            MinimumWidth = 250,
            Name = "colDetails",
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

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

        dgvActivity = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToOrderColumns = false,
            AllowUserToResizeColumns = false,
            AllowUserToResizeRows = false,
            AlternatingRowsDefaultCellStyle = alternatingStyle,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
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
            EnableHeadersVisualStyles = false,
            Font = new Font("Segoe UI", 9F),
            GridColor = Color.FromArgb(235, 235, 235),
            Location = new Point(24, 74),
            MultiSelect = false,
            Name = "dgvActivity",
            ReadOnly = true,
            RowHeadersVisible = false,
            RowTemplate = { Height = 26 },
            ScrollBars = ScrollBars.Vertical,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ShowCellToolTips = true,
            Size = new Size(948, 168),
            TabIndex = 2
        };

        dgvActivity.Columns.AddRange(timeColumn, userColumn, actionColumn, detailsColumn);
        activityPanel.Controls.Add(dgvActivity);
    }

    private async Task LoadDashboardAsync()
    {
        if (!btnRefresh.Enabled)
            return;

        btnRefresh.Enabled = false;
        UseWaitCursor = true;
        lblStatus.Visible = false;
        lblActivitySubtitle.Text = "Loading...";

        try
        {
            try
            {
                var settings = await Database.GetAppSettingsAsync();
                if (!IsDisposed)
                    lblBrandSub.Text = settings.InstitutionName;
            }
            catch (Exception settingsEx)
            {
                System.Diagnostics.Debug.WriteLine(settingsEx);
            }

            var stats = await Database.GetDashboardStatsAsync();
            var activity = await Database.GetRecentActivityAsync(8);

            if (IsDisposed)
                return;

            ApplyStats(stats);
            ApplyActivity(activity);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            if (!IsDisposed)
            {
                lblStatus.ForeColor = ThemeManager.ErrorColor;
                lblStatus.Text = "Unable to load dashboard data. Please try again.";
                lblStatus.Visible = true;
                lblActivitySubtitle.Text = "Unable to load activity.";
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                UseWaitCursor = false;
                btnRefresh.Enabled = true;
            }
        }
    }

    private void ApplyStats(DashboardStats stats)
    {
        SetStat("TotalStudents", stats.TotalStudents);
        SetStat("ActiveStudents", stats.ActiveStudents);
        SetStat("ActivePrograms", stats.ActivePrograms);
        SetStat("ActiveSubjects", stats.ActiveSubjects);
        SetStat("ActiveSections", stats.ActiveSections);
        SetStat("TotalEnrollments", stats.TotalEnrollments);
        SetStat("EnrolledCount", stats.EnrolledCount);
        SetStat("PendingCount", stats.PendingCount);

        lblTerm.Text = string.IsNullOrWhiteSpace(stats.TermName)
            ? "No active term"
            : stats.TermName;
    }

    private void SetStat(string key, int value)
    {
        if (statValues.TryGetValue(key, out var label))
            label.Text = value.ToString("N0");
    }

    private void ApplyActivity(IReadOnlyList<ActionLogEntry> activity)
    {
        dgvActivity.Rows.Clear();

        foreach (var entry in activity)
        {
            dgvActivity.Rows.Add(
                entry.ActionDate.ToString("MMM d, HH:mm"),
                FormatUser(entry),
                FormatActionType(entry.ActionType),
                entry.Description ?? string.Empty);
        }

        dgvActivity.ClearSelection();
        dgvActivity.CurrentCell = null;

        lblActivitySubtitle.Text = activity.Count == 0
            ? "No recent activity yet."
            : $"Latest {activity.Count} actions";
    }

    private static string FormatUser(ActionLogEntry entry)
    {
        if (!string.IsNullOrWhiteSpace(entry.UserName))
            return entry.UserName;

        return string.IsNullOrWhiteSpace(entry.Username) ? "Unknown" : entry.Username;
    }

    private static string FormatActionType(string actionType) => actionType switch
    {
        "LOGIN" => "Login",
        "LOGIN_FAILED" => "Login failed",
        _ => actionType.Replace('_', ' ')
    };

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadDashboardAsync();
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
