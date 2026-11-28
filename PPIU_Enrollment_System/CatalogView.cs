namespace PPIU_Enrollment_System;

internal sealed record CatalogRow(string[] Values, object? Tag);

internal partial class CatalogView : UserControl, ILoadablePage
{
    private bool isBusy;

    public event EventHandler? AddRequested;
    public event EventHandler? Action1Requested;
    public event EventHandler? Action2Requested;
    public event EventHandler? DeleteRequested;

    public CatalogView()
    {
        InitializeComponent();

        ApplyGridTheme();

        btnAdd.Click += (_, _) => AddRequested?.Invoke(this, EventArgs.Empty);
        btnAction1.Click += (_, _) => Action1Requested?.Invoke(this, EventArgs.Empty);
        btnAction2.Click += (_, _) => Action2Requested?.Invoke(this, EventArgs.Empty);
        btnAction3.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        btnRefresh.Click += async (_, _) => await ReloadAsync();
        btnRetry.Click += async (_, _) => await ReloadAsync();
        btnSearch.Click += async (_, _) => await ReloadAsync();
        btnReset.Click += async (_, _) =>
        {
            txtSearch.Clear();
            await ReloadAsync();
        };
        txtSearch.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            await ReloadAsync();
        };
        dgvItems.SelectionChanged += (_, _) => UpdateActionButtons();
    }

    public DataGridView Grid => dgvItems;

    public string SearchText => txtSearch.Text.Trim();

    public object? SelectedItem => dgvItems.CurrentRow?.Tag;

    public static DataGridViewTextBoxColumn CreateColumn(
        string header,
        string name,
        int fillWeight,
        int minimumWidth) => new()
    {
        HeaderText = header,
        Name = name,
        FillWeight = fillWeight,
        MinimumWidth = minimumWidth,
        ReadOnly = true,
        SortMode = DataGridViewColumnSortMode.NotSortable
    };

    public void Configure(
        string title,
        string subtitle,
        string addText,
        string? action1Text,
        string? action2Text,
        string searchPlaceholder)
    {
        lblTitle.Text = title;
        lblSubtitle.Text = subtitle;
        btnAdd.Text = addText;
        txtSearch.PlaceholderText = searchPlaceholder;

        btnAction1.Text = action1Text ?? "Open";
        btnAction1.Visible = !string.IsNullOrWhiteSpace(action1Text);

        btnAction2.Text = action2Text ?? "Action";
        btnAction2.Visible = !string.IsNullOrWhiteSpace(action2Text);

        UpdateActionButtons();
    }

    public void EnableDeleteAction(string text = "Delete")
    {
        btnAction3.Text = text;
        btnAction3.Visible = true;
        UpdateActionButtons();
    }

    public void SetRows(IEnumerable<CatalogRow> rows, string countText)
    {
        dgvItems.Rows.Clear();

        foreach (var row in rows)
        {
            var rowIndex = dgvItems.Rows.Add(row.Values);
            dgvItems.Rows[rowIndex].Tag = row.Tag;
        }

        dgvItems.ClearSelection();
        dgvItems.CurrentCell = null;

        var hasRows = dgvItems.Rows.Count > 0;
        dgvItems.Visible = hasRows;
        lblEmpty.Visible = !hasRows;

        if (lblEmpty.Visible)
            lblEmpty.BringToFront();

        lblCount.Text = countText;
        UpdateActionButtons();
    }

    public void SetEmptyText(string text)
    {
        lblEmpty.Text = text;
    }

    public void SetStatus(string message, bool isError)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError ? ThemeManager.ErrorColor : ThemeManager.TextSecondary;
        lblStatus.Visible = !string.IsNullOrWhiteSpace(message);
        btnRetry.Visible = isError;
    }

    public void SetBusy(bool busy)
    {
        isBusy = busy;
        UseWaitCursor = busy;

        btnAdd.Enabled = !busy;
        btnRefresh.Enabled = !busy;
        btnSearch.Enabled = !busy;
        btnReset.Enabled = !busy;
        txtSearch.Enabled = !busy;
        dgvItems.Enabled = !busy;

        UpdateActionButtons();
    }

    public async Task EnsureLoadedAsync()
    {
        if (isBusy)
            return;

        await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        if (isBusy)
            return;

        SetBusy(true);
        SetStatus("Loading...", isError: false);

        try
        {
            await LoadDataAsync();
            ThemeManager.Apply(this);
            SetStatus(string.Empty, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to load records. Please try again.", isError: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    protected virtual Task LoadDataAsync() => Task.CompletedTask;

    private void UpdateActionButtons()
    {
        var hasSelection = dgvItems.CurrentRow is not null;

        btnAction1.Enabled = !isBusy && btnAction1.Visible && hasSelection;
        btnAction2.Enabled = !isBusy && btnAction2.Visible && hasSelection;
        btnAction3.Enabled = !isBusy && btnAction3.Visible && hasSelection;
    }

    private void ApplyGridTheme()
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

        dgvItems.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvItems.DefaultCellStyle = cellStyle;
        dgvItems.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 250, 252)
        };
    }
}
