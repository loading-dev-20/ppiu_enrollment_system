namespace PPIU_Enrollment_System;

partial class SectionSchedulesForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel panelHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel panelGrid = null!;
    private DataGridView dgvSchedules = null!;
    private Label lblNoSchedules = null!;
    private Panel panelFooter = null!;
    private Button btnAddSchedule = null!;
    private Button btnDeleteSchedule = null!;
    private Button btnCloseSchedules = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        panelHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        panelGrid = new Panel();
        dgvSchedules = new DataGridView();
        lblNoSchedules = new Label();
        panelFooter = new Panel();
        btnAddSchedule = new Button();
        btnDeleteSchedule = new Button();
        btnCloseSchedules = new Button();
        panelHeader.SuspendLayout();
        panelGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
        panelFooter.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(128, 0, 0);
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(760, 64);
        panelHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(180, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Section Schedules";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoEllipsis = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(255, 220, 220);
        lblSubtitle.Location = new Point(22, 38);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(716, 18);
        lblSubtitle.TabIndex = 1;
        // 
        // panelGrid
        // 
        panelGrid.BackColor = Color.White;
        panelGrid.Controls.Add(dgvSchedules);
        panelGrid.Controls.Add(lblNoSchedules);
        panelGrid.Dock = DockStyle.Fill;
        panelGrid.Location = new Point(0, 64);
        panelGrid.Name = "panelGrid";
        panelGrid.Padding = new Padding(20, 16, 20, 8);
        panelGrid.Size = new Size(760, 356);
        panelGrid.TabIndex = 1;
        // 
        // dgvSchedules
        // 
        dgvSchedules.AllowUserToAddRows = false;
        dgvSchedules.AllowUserToDeleteRows = false;
        dgvSchedules.AllowUserToOrderColumns = false;
        dgvSchedules.AllowUserToResizeColumns = false;
        dgvSchedules.AllowUserToResizeRows = false;
        dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSchedules.BackgroundColor = Color.White;
        dgvSchedules.BorderStyle = BorderStyle.None;
        dgvSchedules.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvSchedules.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvSchedules.ColumnHeadersHeight = 32;
        dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvSchedules.Dock = DockStyle.Fill;
        dgvSchedules.EnableHeadersVisualStyles = false;
        dgvSchedules.Font = new Font("Segoe UI", 9F);
        dgvSchedules.GridColor = Color.FromArgb(235, 235, 235);
        dgvSchedules.Location = new Point(20, 16);
        dgvSchedules.MultiSelect = false;
        dgvSchedules.Name = "dgvSchedules";
        dgvSchedules.ReadOnly = true;
        dgvSchedules.RowHeadersVisible = false;
        dgvSchedules.RowTemplate.Height = 30;
        dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSchedules.ShowCellToolTips = true;
        dgvSchedules.Size = new Size(720, 332);
        dgvSchedules.TabIndex = 0;
        // 
        // lblNoSchedules
        // 
        lblNoSchedules.BackColor = Color.White;
        lblNoSchedules.Dock = DockStyle.Fill;
        lblNoSchedules.Font = new Font("Segoe UI", 10F);
        lblNoSchedules.ForeColor = Color.Gray;
        lblNoSchedules.Location = new Point(20, 16);
        lblNoSchedules.Name = "lblNoSchedules";
        lblNoSchedules.Size = new Size(720, 332);
        lblNoSchedules.TabIndex = 1;
        lblNoSchedules.Text = "No schedules yet.";
        lblNoSchedules.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSchedules.Visible = false;
        // 
        // panelFooter
        // 
        panelFooter.BackColor = Color.White;
        panelFooter.Controls.Add(btnAddSchedule);
        panelFooter.Controls.Add(btnDeleteSchedule);
        panelFooter.Controls.Add(btnCloseSchedules);
        panelFooter.Dock = DockStyle.Bottom;
        panelFooter.Location = new Point(0, 420);
        panelFooter.Name = "panelFooter";
        panelFooter.Size = new Size(760, 60);
        panelFooter.TabIndex = 2;
        // 
        // btnAddSchedule
        // 
        btnAddSchedule.BackColor = Color.FromArgb(128, 0, 0);
        btnAddSchedule.Cursor = Cursors.Hand;
        btnAddSchedule.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnAddSchedule.FlatStyle = FlatStyle.Flat;
        btnAddSchedule.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAddSchedule.ForeColor = Color.White;
        btnAddSchedule.Location = new Point(20, 14);
        btnAddSchedule.Name = "btnAddSchedule";
        btnAddSchedule.Size = new Size(120, 34);
        btnAddSchedule.TabIndex = 0;
        btnAddSchedule.Text = "Add Schedule";
        btnAddSchedule.UseVisualStyleBackColor = false;
        // 
        // btnDeleteSchedule
        // 
        btnDeleteSchedule.BackColor = Color.White;
        btnDeleteSchedule.Cursor = Cursors.Hand;
        btnDeleteSchedule.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnDeleteSchedule.FlatStyle = FlatStyle.Flat;
        btnDeleteSchedule.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDeleteSchedule.ForeColor = Color.FromArgb(128, 0, 0);
        btnDeleteSchedule.Location = new Point(148, 14);
        btnDeleteSchedule.Name = "btnDeleteSchedule";
        btnDeleteSchedule.Size = new Size(120, 34);
        btnDeleteSchedule.TabIndex = 1;
        btnDeleteSchedule.Text = "Delete";
        btnDeleteSchedule.UseVisualStyleBackColor = false;
        // 
        // btnCloseSchedules
        // 
        btnCloseSchedules.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCloseSchedules.BackColor = Color.White;
        btnCloseSchedules.Cursor = Cursors.Hand;
        btnCloseSchedules.DialogResult = DialogResult.Cancel;
        btnCloseSchedules.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnCloseSchedules.FlatStyle = FlatStyle.Flat;
        btnCloseSchedules.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCloseSchedules.ForeColor = Color.FromArgb(128, 0, 0);
        btnCloseSchedules.Location = new Point(652, 14);
        btnCloseSchedules.Name = "btnCloseSchedules";
        btnCloseSchedules.Size = new Size(88, 34);
        btnCloseSchedules.TabIndex = 2;
        btnCloseSchedules.Text = "Close";
        btnCloseSchedules.UseVisualStyleBackColor = false;
        // 
        // SectionSchedulesForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(760, 480);
        Controls.Add(panelGrid);
        Controls.Add(panelFooter);
        Controls.Add(panelHeader);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SectionSchedulesForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "PPIU Enrollment System - Section Schedules";
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
        panelFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
