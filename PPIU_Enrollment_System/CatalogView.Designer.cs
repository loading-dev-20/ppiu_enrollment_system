namespace PPIU_Enrollment_System;

partial class CatalogView
{
    private System.ComponentModel.IContainer components = null!;

    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Button btnAdd = null!;
    private Button btnRefresh = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private Button btnReset = null!;
    private Label lblStatus = null!;
    private Button btnRetry = null!;
    private Panel panelGrid = null!;
    private DataGridView dgvItems = null!;
    private Label lblEmpty = null!;
    private Button btnAction1 = null!;
    private Button btnAction2 = null!;
    private Button btnAction3 = null!;
    private Label lblCount = null!;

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
        btnAdd = new Button();
        btnRefresh = new Button();
        lblSearch = new Label();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnReset = new Button();
        lblStatus = new Label();
        btnRetry = new Button();
        panelGrid = new Panel();
        dgvItems = new DataGridView();
        lblEmpty = new Label();
        btnAction1 = new Button();
        btnAction2 = new Button();
        btnAction3 = new Button();
        lblCount = new Label();
        panelGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
        lblTitle.Location = new Point(32, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(100, 54);
        lblTitle.Text = "Page";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(34, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(160, 23);
        lblSubtitle.Text = "Manage records.";
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.BackColor = Color.FromArgb(128, 0, 0);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(704, 20);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(150, 36);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = false;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = Color.White;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.FromArgb(128, 0, 0);
        btnRefresh.Location = new Point(864, 20);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(164, 36);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblSearch.ForeColor = Color.Gray;
        lblSearch.Location = new Point(32, 84);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(55, 20);
        lblSearch.Text = "SEARCH";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 9F);
        txtSearch.Location = new Point(32, 104);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search...";
        txtSearch.Size = new Size(300, 27);
        txtSearch.TabIndex = 2;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(128, 0, 0);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(342, 104);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(90, 30);
        btnSearch.TabIndex = 3;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;
        // 
        // btnReset
        // 
        btnReset.BackColor = Color.White;
        btnReset.Cursor = Cursors.Hand;
        btnReset.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReset.ForeColor = Color.FromArgb(128, 0, 0);
        btnReset.Location = new Point(442, 104);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(80, 30);
        btnReset.TabIndex = 4;
        btnReset.Text = "Reset";
        btnReset.UseVisualStyleBackColor = false;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.Gray;
        lblStatus.Location = new Point(32, 138);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(880, 20);
        lblStatus.TabIndex = 5;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Visible = false;
        // 
        // btnRetry
        // 
        btnRetry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRetry.BackColor = Color.White;
        btnRetry.Cursor = Cursors.Hand;
        btnRetry.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnRetry.FlatStyle = FlatStyle.Flat;
        btnRetry.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRetry.ForeColor = Color.FromArgb(128, 0, 0);
        btnRetry.Location = new Point(920, 134);
        btnRetry.Name = "btnRetry";
        btnRetry.Size = new Size(108, 26);
        btnRetry.TabIndex = 6;
        btnRetry.Text = "Retry";
        btnRetry.UseVisualStyleBackColor = false;
        btnRetry.Visible = false;
        // 
        // panelGrid
        // 
        panelGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        panelGrid.BackColor = Color.White;
        panelGrid.Controls.Add(dgvItems);
        panelGrid.Controls.Add(lblEmpty);
        panelGrid.Location = new Point(32, 164);
        panelGrid.Name = "panelGrid";
        panelGrid.Size = new Size(996, 344);
        panelGrid.TabIndex = 7;
        // 
        // dgvItems
        // 
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AllowUserToOrderColumns = false;
        dgvItems.AllowUserToResizeColumns = false;
        dgvItems.AllowUserToResizeRows = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.BackgroundColor = Color.White;
        dgvItems.BorderStyle = BorderStyle.None;
        dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvItems.ColumnHeadersHeight = 32;
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvItems.Dock = DockStyle.Fill;
        dgvItems.EnableHeadersVisualStyles = false;
        dgvItems.Font = new Font("Segoe UI", 9F);
        dgvItems.GridColor = Color.FromArgb(235, 235, 235);
        dgvItems.Location = new Point(0, 0);
        dgvItems.MultiSelect = false;
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.RowTemplate.Height = 30;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.ShowCellToolTips = true;
        dgvItems.Size = new Size(996, 344);
        dgvItems.TabIndex = 0;
        // 
        // lblEmpty
        // 
        lblEmpty.BackColor = Color.White;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = new Font("Segoe UI", 10F);
        lblEmpty.ForeColor = Color.Gray;
        lblEmpty.Location = new Point(0, 0);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(996, 344);
        lblEmpty.TabIndex = 1;
        lblEmpty.Text = "No records found.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        // 
        // btnAction1
        // 
        btnAction1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAction1.BackColor = Color.White;
        btnAction1.Cursor = Cursors.Hand;
        btnAction1.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnAction1.FlatStyle = FlatStyle.Flat;
        btnAction1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAction1.ForeColor = Color.FromArgb(128, 0, 0);
        btnAction1.Location = new Point(32, 518);
        btnAction1.Name = "btnAction1";
        btnAction1.Size = new Size(140, 32);
        btnAction1.TabIndex = 8;
        btnAction1.Text = "Open";
        btnAction1.UseVisualStyleBackColor = false;
        btnAction1.Visible = false;
        // 
        // btnAction2
        // 
        btnAction2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAction2.BackColor = Color.White;
        btnAction2.Cursor = Cursors.Hand;
        btnAction2.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnAction2.FlatStyle = FlatStyle.Flat;
        btnAction2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAction2.ForeColor = Color.FromArgb(128, 0, 0);
        btnAction2.Location = new Point(180, 518);
        btnAction2.Name = "btnAction2";
        btnAction2.Size = new Size(140, 32);
        btnAction2.TabIndex = 9;
        btnAction2.Text = "Action";
        btnAction2.UseVisualStyleBackColor = false;
        btnAction2.Visible = false;
        // 
        // btnAction3
        // 
        btnAction3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAction3.BackColor = Color.White;
        btnAction3.Cursor = Cursors.Hand;
        btnAction3.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnAction3.FlatStyle = FlatStyle.Flat;
        btnAction3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAction3.ForeColor = Color.Firebrick;
        btnAction3.Location = new Point(328, 518);
        btnAction3.Name = "btnAction3";
        btnAction3.Size = new Size(110, 32);
        btnAction3.TabIndex = 10;
        btnAction3.Text = "Delete";
        btnAction3.UseVisualStyleBackColor = false;
        btnAction3.Visible = false;
        // 
        // lblCount
        // 
        lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblCount.AutoSize = true;
        lblCount.Font = new Font("Segoe UI", 9F);
        lblCount.ForeColor = Color.Gray;
        lblCount.Location = new Point(32, 566);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(120, 20);
        lblCount.TabIndex = 11;
        lblCount.Text = "0 records";
        // 
        // CatalogView
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        Controls.Add(lblCount);
        Controls.Add(btnAction3);
        Controls.Add(btnAction2);
        Controls.Add(btnAction1);
        Controls.Add(panelGrid);
        Controls.Add(btnRetry);
        Controls.Add(lblStatus);
        Controls.Add(btnReset);
        Controls.Add(btnSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        Controls.Add(btnRefresh);
        Controls.Add(btnAdd);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        Name = "CatalogView";
        Size = new Size(1060, 628);
        panelGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
