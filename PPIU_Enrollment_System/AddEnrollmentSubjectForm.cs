using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class AddEnrollmentSubjectForm : Form
{
    private readonly IReadOnlyList<SectionOption> sections;

    private DataGridView dgvAvailableSections = null!;
    private Label lblNoSections = null!;
    private Button btnAddSelectedSubject = null!;
    private Button btnCancelSubject = null!;

    public int SelectedSectionId { get; private set; }

    public AddEnrollmentSubjectForm(IReadOnlyList<SectionOption> sections)
    {
        this.sections = sections;

        Name = "dlgAddEnrollmentSubject";
        Text = "PPIU Enrollment System - Add Subject";
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(760, 480);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        BuildUi();
        PopulateSections();

        AcceptButton = btnAddSelectedSubject;
        CancelButton = btnCancelSubject;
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
            Text = "Add Subject"
        };

        var subtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(255, 220, 220),
            Location = new Point(22, 38),
            Text = "Select an available section for the enrollment term."
        };

        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        var gridPanel = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 16, 20, 8)
        };

        dgvAvailableSections = CreateSectionsGrid();
        dgvAvailableSections.SelectionChanged += (_, _) => UpdateAddButton();
        dgvAvailableSections.CellDoubleClick += dgvAvailableSections_CellDoubleClick;

        lblNoSections = new Label
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            Name = "lblNoSections",
            Text = "No available sections for this term.",
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        gridPanel.Controls.Add(dgvAvailableSections);
        gridPanel.Controls.Add(lblNoSections);

        var footer = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Bottom,
            Height = 60
        };

        btnAddSelectedSubject = CreateFormButton(
            "Add Subject", "btnAddSelectedSubject", 520, 14, 110, 34, primary: true);
        btnAddSelectedSubject.Click += btnAddSelectedSubject_Click;

        btnCancelSubject = CreateFormButton(
            "Cancel", "btnCancelSubject", 638, 14, 102, 34, primary: false);
        btnCancelSubject.DialogResult = DialogResult.Cancel;

        footer.Controls.Add(btnAddSelectedSubject);
        footer.Controls.Add(btnCancelSubject);

        Controls.Add(gridPanel);
        Controls.Add(footer);
        Controls.Add(header);
    }

    private void PopulateSections()
    {
        dgvAvailableSections.Rows.Clear();

        foreach (var section in sections)
        {
            var rowIndex = dgvAvailableSections.Rows.Add(
                section.SectionCode,
                section.SubjectCode,
                section.SubjectTitle,
                section.Units.ToString("0.##"),
                section.InstructorName ?? "—",
                $"{section.EnrolledCount}/{section.Capacity}");

            dgvAvailableSections.Rows[rowIndex].Tag = section;
        }

        dgvAvailableSections.ClearSelection();
        dgvAvailableSections.CurrentCell = null;

        var hasSections = sections.Count > 0;
        dgvAvailableSections.Visible = hasSections;
        lblNoSections.Visible = !hasSections;

        if (lblNoSections.Visible)
            lblNoSections.BringToFront();

        UpdateAddButton();
    }

    private void UpdateAddButton()
    {
        btnAddSelectedSubject.Enabled =
            dgvAvailableSections.SelectedRows.Count > 0 &&
            dgvAvailableSections.CurrentRow?.Tag is SectionOption;
    }

    private void btnAddSelectedSubject_Click(object? sender, EventArgs e)
    {
        SelectCurrentSection();
    }

    private void dgvAvailableSections_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            SelectCurrentSection();
    }

    private void SelectCurrentSection()
    {
        if (dgvAvailableSections.CurrentRow?.Tag is not SectionOption section)
            return;

        SelectedSectionId = section.SectionId;
        DialogResult = DialogResult.OK;
        Close();
    }

    private static DataGridView CreateSectionsGrid()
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
            AccessibleName = "Available sections",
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
            Name = "dgvAvailableSections",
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
                MinimumWidth = 210,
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
                HeaderText = "Instructor",
                Name = "colInstructor",
                FillWeight = 20F,
                MinimumWidth = 150,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Slots",
                Name = "colSlots",
                FillWeight = 8F,
                MinimumWidth = 60,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

        return grid;
    }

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
