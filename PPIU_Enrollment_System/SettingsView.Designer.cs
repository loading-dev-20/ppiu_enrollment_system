namespace PPIU_Enrollment_System;

partial class SettingsView
{
    private System.ComponentModel.IContainer components = null!;

    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel panelCard = null!;
    private Label lblInstitutionName = null!;
    private TextBox txtInstitutionName = null!;
    private Label lblAddress = null!;
    private TextBox txtAddress = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblPageSize = null!;
    private NumericUpDown numPageSize = null!;
    private CheckBox chkDarkTheme = null!;
    private Button btnSaveSettings = null!;
    private Label lblSettingsStatus = null!;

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
        panelCard = new Panel();
        lblInstitutionName = new Label();
        txtInstitutionName = new TextBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblPageSize = new Label();
        numPageSize = new NumericUpDown();
        chkDarkTheme = new CheckBox();
        btnSaveSettings = new Button();
        lblSettingsStatus = new Label();
        panelCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPageSize).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
        lblTitle.Location = new Point(32, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(150, 54);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Settings";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(34, 64);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(260, 23);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Institution and application preferences.";
        // 
        // panelCard
        // 
        panelCard.BackColor = Color.White;
        panelCard.Controls.Add(lblInstitutionName);
        panelCard.Controls.Add(txtInstitutionName);
        panelCard.Controls.Add(lblAddress);
        panelCard.Controls.Add(txtAddress);
        panelCard.Controls.Add(lblEmail);
        panelCard.Controls.Add(txtEmail);
        panelCard.Controls.Add(lblPhone);
        panelCard.Controls.Add(txtPhone);
        panelCard.Controls.Add(lblPageSize);
        panelCard.Controls.Add(numPageSize);
        panelCard.Controls.Add(chkDarkTheme);
        panelCard.Controls.Add(btnSaveSettings);
        panelCard.Controls.Add(lblSettingsStatus);
        panelCard.Location = new Point(32, 110);
        panelCard.Name = "panelCard";
        panelCard.Size = new Size(640, 440);
        panelCard.TabIndex = 2;
        // 
        // lblInstitutionName
        // 
        lblInstitutionName.AutoSize = true;
        lblInstitutionName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblInstitutionName.ForeColor = Color.Gray;
        lblInstitutionName.Location = new Point(24, 24);
        lblInstitutionName.Name = "lblInstitutionName";
        lblInstitutionName.Size = new Size(120, 20);
        lblInstitutionName.TabIndex = 0;
        lblInstitutionName.Text = "INSTITUTION NAME";
        // 
        // txtInstitutionName
        // 
        txtInstitutionName.Font = new Font("Segoe UI", 9F);
        txtInstitutionName.Location = new Point(24, 46);
        txtInstitutionName.MaxLength = 150;
        txtInstitutionName.Name = "txtInstitutionName";
        txtInstitutionName.Size = new Size(580, 27);
        txtInstitutionName.TabIndex = 1;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblAddress.ForeColor = Color.Gray;
        lblAddress.Location = new Point(24, 90);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(70, 20);
        lblAddress.TabIndex = 2;
        lblAddress.Text = "ADDRESS";
        // 
        // txtAddress
        // 
        txtAddress.Font = new Font("Segoe UI", 9F);
        txtAddress.Location = new Point(24, 112);
        txtAddress.MaxLength = 255;
        txtAddress.Multiline = true;
        txtAddress.Name = "txtAddress";
        txtAddress.ScrollBars = ScrollBars.Vertical;
        txtAddress.Size = new Size(580, 60);
        txtAddress.TabIndex = 3;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblEmail.ForeColor = Color.Gray;
        lblEmail.Location = new Point(24, 190);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(100, 20);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "CONTACT EMAIL";
        // 
        // txtEmail
        // 
        txtEmail.Font = new Font("Segoe UI", 9F);
        txtEmail.Location = new Point(24, 212);
        txtEmail.MaxLength = 100;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(580, 27);
        txtEmail.TabIndex = 5;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPhone.ForeColor = Color.Gray;
        lblPhone.Location = new Point(24, 256);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(105, 20);
        lblPhone.TabIndex = 6;
        lblPhone.Text = "CONTACT PHONE";
        // 
        // txtPhone
        // 
        txtPhone.Font = new Font("Segoe UI", 9F);
        txtPhone.Location = new Point(24, 278);
        txtPhone.MaxLength = 20;
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(280, 27);
        txtPhone.TabIndex = 7;
        // 
        // lblPageSize
        // 
        lblPageSize.AutoSize = true;
        lblPageSize.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPageSize.ForeColor = Color.Gray;
        lblPageSize.Location = new Point(330, 256);
        lblPageSize.Name = "lblPageSize";
        lblPageSize.Size = new Size(125, 20);
        lblPageSize.TabIndex = 8;
        lblPageSize.Text = "DEFAULT PAGE SIZE";
        // 
        // numPageSize
        // 
        numPageSize.Font = new Font("Segoe UI", 9F);
        numPageSize.Location = new Point(330, 278);
        numPageSize.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numPageSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
        numPageSize.Name = "numPageSize";
        numPageSize.Size = new Size(120, 27);
        numPageSize.TabIndex = 9;
        numPageSize.Value = new decimal(new int[] { 20, 0, 0, 0 });
        // 
        // chkDarkTheme
        // 
        chkDarkTheme.AutoSize = true;
        chkDarkTheme.Font = new Font("Segoe UI", 9F);
        chkDarkTheme.ForeColor = Color.FromArgb(70, 70, 70);
        chkDarkTheme.Location = new Point(470, 278);
        chkDarkTheme.Name = "chkDarkTheme";
        chkDarkTheme.Size = new Size(130, 25);
        chkDarkTheme.TabIndex = 11;
        chkDarkTheme.Text = "Dark theme";
        chkDarkTheme.UseVisualStyleBackColor = true;
        // 
        // btnSaveSettings
        // 
        btnSaveSettings.BackColor = Color.FromArgb(128, 0, 0);
        btnSaveSettings.Cursor = Cursors.Hand;
        btnSaveSettings.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
        btnSaveSettings.FlatStyle = FlatStyle.Flat;
        btnSaveSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSaveSettings.ForeColor = Color.White;
        btnSaveSettings.Location = new Point(24, 340);
        btnSaveSettings.Name = "btnSaveSettings";
        btnSaveSettings.Size = new Size(140, 38);
        btnSaveSettings.TabIndex = 12;
        btnSaveSettings.Text = "Save Settings";
        btnSaveSettings.UseVisualStyleBackColor = false;
        // 
        // lblSettingsStatus
        // 
        lblSettingsStatus.AutoEllipsis = true;
        lblSettingsStatus.Font = new Font("Segoe UI", 9F);
        lblSettingsStatus.ForeColor = Color.Gray;
        lblSettingsStatus.Location = new Point(24, 390);
        lblSettingsStatus.Name = "lblSettingsStatus";
        lblSettingsStatus.Size = new Size(580, 22);
        lblSettingsStatus.TabIndex = 13;
        lblSettingsStatus.Visible = false;
        // 
        // SettingsView
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(245, 247, 250);
        Controls.Add(panelCard);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        Name = "SettingsView";
        Size = new Size(1060, 628);
        panelCard.ResumeLayout(false);
        panelCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPageSize).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
