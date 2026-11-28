namespace PPIU_Enrollment_System;

partial class ReportsView
{
    private System.ComponentModel.IContainer components = null!;

    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private TabControl tabReports = null!;
    private TabPage tabActivity = null!;
    private TabPage tabEnrollments = null!;
    private TabPage tabRoster = null!;
    private Button btnRefreshActivity = null!;
    private Button btnExportActivity = null!;
    private DataGridView dgvReportActivity = null!;
    private Button btnRefreshEnrollments = null!;
    private Button btnExportEnrollments = null!;
    private DataGridView dgvReportEnrollments = null!;
    private Label lblRosterTerm = null!;
    private ComboBox cboRosterTerm = null!;
    private Label lblRosterSection = null!;
    private ComboBox cboRosterSection = null!;
    private Button btnRefreshRoster = null!;
    private Button btnExportRoster = null!;
    private DataGridView dgvRoster = null!;
    private Label lblReportStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        lblSubtitle = new Label();
        tabReports = new TabControl();
        tabActivity = new TabPage();
        tabEnrollments = new TabPage();
        tabRoster = new TabPage();
        btnRefreshActivity = new Button();
        btnExportActivity = new Button();
        dgvReportActivity = new DataGridView();
        btnRefreshEnrollments = new Button();
        btnExportEnrollments = new Button();
        dgvReportEnrollments = new DataGridView();
        lblRosterTerm = new Label();
        cboRosterTerm = new ComboBox();
        lblRosterSection = new Label();
        cboRosterSection = new ComboBox();
        btnRefreshRoster = new Button();
        btnExportRoster = new Button();
        dgvRoster = new DataGridView();
        lblReportStatus = new Label();
        tabReports.SuspendLayout();
        tabActivity.SuspendLayout();
        tabEnrollments.SuspendLayout();
        tabRoster.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReportActivity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvReportEnrollments).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvRoster).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
        lblTitle.Location = new Point(32, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(130, 54);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Reports";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(34, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(330, 23);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Activity, enrollment, and class roster reports.";
        // 
        // tabReports
        // 
        tabReports.Controls.Add(tabActivity);
        tabReports.Controls.Add(tabEnrollments);
        tabReports.Controls.Add(tabRoster);
        tabReports.Font = new Font("Segoe UI", 9F);
        tabReports.Location = new Point(32, 100);
        tabReports.Name = "tabReports";
        tabReports.SelectedIndex = 0;
        tabReports.Size = new Size(996, 470);
        tabReports.TabIndex = 2;
        // 
        // tabActivity
        // 
        tabActivity.BackColor = Color.FromArgb(245, 247, 250);
        tabActivity.Controls.Add(dgvReportActivity);
        tabActivity.Controls.Add(btnExportActivity);
        tabActivity.Controls.Add(btnRefreshActivity);
        tabActivity.Location = new Point(4, 29);
        tabActivity.Name = "tabActivity";
        tabActivity.Padding = new Padding(3);
        tabActivity.Size = new Size(988, 437);
        tabActivity.TabIndex = 0;
        tabActivity.Text = "Activity Log";
        // 
        // tabEnrollments
        // 
        tabEnrollments.BackColor = Color.FromArgb(245, 247, 250);
        tabEnrollments.Controls.Add(dgvReportEnrollments);
        tabEnrollments.Controls.Add(btnExportEnrollments);
        tabEnrollments.Controls.Add(btnRefreshEnrollments);
        tabEnrollments.Location = new Point(4, 29);
        tabEnrollments.Name = "tabEnrollments";
        tabEnrollments.Padding = new Padding(3);
        tabEnrollments.Size = new Size(988, 437);
        tabEnrollments.TabIndex = 1;
        tabEnrollments.Text = "Enrollment Summary";
        // 
        // tabRoster
        // 
        tabRoster.BackColor = Color.FromArgb(245, 247, 250);
        tabRoster.Controls.Add(dgvRoster);
        tabRoster.Controls.Add(btnExportRoster);
        tabRoster.Controls.Add(btnRefreshRoster);
        tabRoster.Controls.Add(lblRosterSection);
        tabRoster.Controls.Add(cboRosterSection);
        tabRoster.Controls.Add(lblRosterTerm);
        tabRoster.Controls.Add(cboRosterTerm);
        tabRoster.Location = new Point(4, 29);
        tabRoster.Name = "tabRoster";
        tabRoster.Padding = new Padding(3);
        tabRoster.Size = new Size(988, 437);
        tabRoster.TabIndex = 2;
        tabRoster.Text = "Class Roster";
        // 
        // btnRefreshActivity
        // 
        btnRefreshActivity.BackColor = Color.FromArgb(128, 0, 0);
        btnRefreshActivity.Cursor = Cursors.Hand;
        btnRefreshActivity.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnRefreshActivity.FlatStyle = FlatStyle.Flat;
        btnRefreshActivity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefreshActivity.ForeColor = Color.White;
        btnRefreshActivity.Location = new Point(10, 10);
        btnRefreshActivity.Name = "btnRefreshActivity";
        btnRefreshActivity.Size = new Size(110, 32);
        btnRefreshActivity.TabIndex = 0;
        btnRefreshActivity.Text = "Refresh";
        btnRefreshActivity.UseVisualStyleBackColor = false;
        // 
        // btnExportActivity
        // 
        btnExportActivity.BackColor = Color.White;
        btnExportActivity.Cursor = Cursors.Hand;
        btnExportActivity.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnExportActivity.FlatStyle = FlatStyle.Flat;
        btnExportActivity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExportActivity.ForeColor = Color.FromArgb(128, 0, 0);
        btnExportActivity.Location = new Point(128, 10);
        btnExportActivity.Name = "btnExportActivity";
        btnExportActivity.Size = new Size(120, 32);
        btnExportActivity.TabIndex = 1;
        btnExportActivity.Text = "Export CSV";
        btnExportActivity.UseVisualStyleBackColor = false;
        // 
        // dgvReportActivity
        // 
        dgvReportActivity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReportActivity.BackgroundColor = Color.White;
        dgvReportActivity.BorderStyle = BorderStyle.None;
        dgvReportActivity.ColumnHeadersHeight = 32;
        dgvReportActivity.Location = new Point(10, 52);
        dgvReportActivity.Name = "dgvReportActivity";
        dgvReportActivity.ReadOnly = true;
        dgvReportActivity.RowHeadersVisible = false;
        dgvReportActivity.RowTemplate.Height = 28;
        dgvReportActivity.Size = new Size(968, 372);
        dgvReportActivity.TabIndex = 2;
        // 
        // btnRefreshEnrollments
        // 
        btnRefreshEnrollments.BackColor = Color.FromArgb(128, 0, 0);
        btnRefreshEnrollments.Cursor = Cursors.Hand;
        btnRefreshEnrollments.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnRefreshEnrollments.FlatStyle = FlatStyle.Flat;
        btnRefreshEnrollments.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefreshEnrollments.ForeColor = Color.White;
        btnRefreshEnrollments.Location = new Point(10, 10);
        btnRefreshEnrollments.Name = "btnRefreshEnrollments";
        btnRefreshEnrollments.Size = new Size(110, 32);
        btnRefreshEnrollments.TabIndex = 0;
        btnRefreshEnrollments.Text = "Refresh";
        btnRefreshEnrollments.UseVisualStyleBackColor = false;
        // 
        // btnExportEnrollments
        // 
        btnExportEnrollments.BackColor = Color.White;
        btnExportEnrollments.Cursor = Cursors.Hand;
        btnExportEnrollments.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnExportEnrollments.FlatStyle = FlatStyle.Flat;
        btnExportEnrollments.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExportEnrollments.ForeColor = Color.FromArgb(128, 0, 0);
        btnExportEnrollments.Location = new Point(128, 10);
        btnExportEnrollments.Name = "btnExportEnrollments";
        btnExportEnrollments.Size = new Size(120, 32);
        btnExportEnrollments.TabIndex = 1;
        btnExportEnrollments.Text = "Export CSV";
        btnExportEnrollments.UseVisualStyleBackColor = false;
        // 
        // dgvReportEnrollments
        // 
        dgvReportEnrollments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReportEnrollments.BackgroundColor = Color.White;
        dgvReportEnrollments.BorderStyle = BorderStyle.None;
        dgvReportEnrollments.ColumnHeadersHeight = 32;
        dgvReportEnrollments.Location = new Point(10, 52);
        dgvReportEnrollments.Name = "dgvReportEnrollments";
        dgvReportEnrollments.ReadOnly = true;
        dgvReportEnrollments.RowHeadersVisible = false;
        dgvReportEnrollments.RowTemplate.Height = 28;
        dgvReportEnrollments.Size = new Size(968, 372);
        dgvReportEnrollments.TabIndex = 2;
        // 
        // lblRosterTerm
        // 
        lblRosterTerm.AutoSize = true;
        lblRosterTerm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblRosterTerm.ForeColor = Color.Gray;
        lblRosterTerm.Location = new Point(10, 8);
        lblRosterTerm.Name = "lblRosterTerm";
        lblRosterTerm.Size = new Size(40, 20);
        lblRosterTerm.TabIndex = 0;
        lblRosterTerm.Text = "TERM";
        // 
        // cboRosterTerm
        // 
        cboRosterTerm.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRosterTerm.Font = new Font("Segoe UI", 9F);
        cboRosterTerm.FormattingEnabled = true;
        cboRosterTerm.Location = new Point(10, 28);
        cboRosterTerm.Name = "cboRosterTerm";
        cboRosterTerm.Size = new Size(260, 28);
        cboRosterTerm.TabIndex = 1;
        // 
        // lblRosterSection
        // 
        lblRosterSection.AutoSize = true;
        lblRosterSection.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblRosterSection.ForeColor = Color.Gray;
        lblRosterSection.Location = new Point(286, 8);
        lblRosterSection.Name = "lblRosterSection";
        lblRosterSection.Size = new Size(60, 20);
        lblRosterSection.TabIndex = 2;
        lblRosterSection.Text = "SECTION";
        // 
        // cboRosterSection
        // 
        cboRosterSection.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRosterSection.Font = new Font("Segoe UI", 9F);
        cboRosterSection.FormattingEnabled = true;
        cboRosterSection.Location = new Point(286, 28);
        cboRosterSection.Name = "cboRosterSection";
        cboRosterSection.Size = new Size(300, 28);
        cboRosterSection.TabIndex = 3;
        // 
        // btnRefreshRoster
        // 
        btnRefreshRoster.BackColor = Color.FromArgb(128, 0, 0);
        btnRefreshRoster.Cursor = Cursors.Hand;
        btnRefreshRoster.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnRefreshRoster.FlatStyle = FlatStyle.Flat;
        btnRefreshRoster.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefreshRoster.ForeColor = Color.White;
        btnRefreshRoster.Location = new Point(602, 26);
        btnRefreshRoster.Name = "btnRefreshRoster";
        btnRefreshRoster.Size = new Size(100, 32);
        btnRefreshRoster.TabIndex = 4;
        btnRefreshRoster.Text = "Refresh";
        btnRefreshRoster.UseVisualStyleBackColor = false;
        // 
        // btnExportRoster
        // 
        btnExportRoster.BackColor = Color.White;
        btnExportRoster.Cursor = Cursors.Hand;
        btnExportRoster.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnExportRoster.FlatStyle = FlatStyle.Flat;
        btnExportRoster.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnExportRoster.ForeColor = Color.FromArgb(128, 0, 0);
        btnExportRoster.Location = new Point(710, 26);
        btnExportRoster.Name = "btnExportRoster";
        btnExportRoster.Size = new Size(110, 32);
        btnExportRoster.TabIndex = 5;
        btnExportRoster.Text = "Export CSV";
        btnExportRoster.UseVisualStyleBackColor = false;
        // 
        // dgvRoster
        // 
        dgvRoster.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvRoster.BackgroundColor = Color.White;
        dgvRoster.BorderStyle = BorderStyle.None;
        dgvRoster.ColumnHeadersHeight = 32;
        dgvRoster.Location = new Point(10, 72);
        dgvRoster.Name = "dgvRoster";
        dgvRoster.ReadOnly = true;
        dgvRoster.RowHeadersVisible = false;
        dgvRoster.RowTemplate.Height = 28;
        dgvRoster.Size = new Size(968, 352);
        dgvRoster.TabIndex = 6;
        // 
        // lblReportStatus
        // 
        lblReportStatus.AutoEllipsis = true;
        lblReportStatus.Font = new Font("Segoe UI", 9F);
        lblReportStatus.ForeColor = Color.Gray;
        lblReportStatus.Location = new Point(32, 582);
        lblReportStatus.Name = "lblReportStatus";
        lblReportStatus.Size = new Size(996, 22);
        lblReportStatus.TabIndex = 3;
        lblReportStatus.Visible = false;
        // 
        // ReportsView
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(245, 247, 250);
        Controls.Add(lblReportStatus);
        Controls.Add(tabReports);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        Name = "ReportsView";
        Size = new Size(1060, 628);
        tabReports.ResumeLayout(false);
        tabActivity.ResumeLayout(false);
        tabEnrollments.ResumeLayout(false);
        tabRoster.ResumeLayout(false);
        tabRoster.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReportActivity).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvReportEnrollments).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvRoster).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
