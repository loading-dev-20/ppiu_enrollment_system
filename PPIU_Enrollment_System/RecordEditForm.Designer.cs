namespace PPIU_Enrollment_System;

partial class RecordEditForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel panelHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel panelFields = null!;
    private Panel panelFooter = null!;
    private Label lblFormError = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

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
        panelFields = new Panel();
        panelFooter = new Panel();
        lblFormError = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        panelHeader.SuspendLayout();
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
        panelHeader.Size = new Size(560, 64);
        panelHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(82, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Record";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(255, 220, 220);
        lblSubtitle.Location = new Point(22, 38);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(120, 20);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Edit record";
        // 
        // panelFields
        // 
        panelFields.AutoScroll = true;
        panelFields.BackColor = Color.White;
        panelFields.Dock = DockStyle.Fill;
        panelFields.Location = new Point(0, 64);
        panelFields.Name = "panelFields";
        panelFields.Padding = new Padding(20, 12, 20, 8);
        panelFields.Size = new Size(560, 516);
        panelFields.TabIndex = 1;
        // 
        // panelFooter
        // 
        panelFooter.BackColor = Color.White;
        panelFooter.Controls.Add(lblFormError);
        panelFooter.Controls.Add(btnSave);
        panelFooter.Controls.Add(btnCancel);
        panelFooter.Dock = DockStyle.Bottom;
        panelFooter.Location = new Point(0, 580);
        panelFooter.Name = "panelFooter";
        panelFooter.Size = new Size(560, 60);
        panelFooter.TabIndex = 2;
        // 
        // lblFormError
        // 
        lblFormError.AutoEllipsis = true;
        lblFormError.Font = new Font("Segoe UI", 9F);
        lblFormError.ForeColor = Color.Firebrick;
        lblFormError.Location = new Point(20, 20);
        lblFormError.Name = "lblFormError";
        lblFormError.Size = new Size(300, 22);
        lblFormError.TabIndex = 0;
        lblFormError.Visible = false;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(128, 0, 0);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(336, 14);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(100, 34);
        btnSave.TabIndex = 1;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(128, 0, 0);
        btnCancel.Location = new Point(444, 14);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(96, 34);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // RecordEditForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(560, 640);
        Controls.Add(panelFields);
        Controls.Add(panelFooter);
        Controls.Add(panelHeader);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RecordEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "PPIU Enrollment System - Record";
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
