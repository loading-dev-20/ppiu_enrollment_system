#nullable enable

namespace PPIU_Enrollment_System
{
    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            headerPanel = new Panel();
            btnLogout = new Button();
            lblBrandSub = new Label();
            lblBrand = new Label();
            contentPanel = new Panel();
            sidebarPanel = new Panel();
            lblStatus = new Label();
            activityPanel = new Panel();
            lblActivitySubtitle = new Label();
            lblActivityTitle = new Label();
            statsPanel = new TableLayoutPanel();
            btnRefresh = new Button();
            lblTerm = new Label();
            lblTermCaption = new Label();
            lblEmail = new Label();
            lblRole = new Label();
            lblWelcome = new Label();
            headerPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            activityPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerPanel.BackColor = Color.FromArgb(128, 0, 0);
            headerPanel.Controls.Add(btnLogout);
            headerPanel.Controls.Add(lblBrandSub);
            headerPanel.Controls.Add(lblBrand);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1280, 72);
            headerPanel.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(128, 0, 0);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.White;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1156, 19);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 34);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblBrandSub.ForeColor = Color.FromArgb(255, 220, 220);
            lblBrandSub.Location = new Point(26, 43);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(244, 19);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Phnom Penh International University";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(24, 16);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(240, 32);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "PPIU Enrollment System";
            // 
            // contentPanel
            // 
            contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            contentPanel.BackColor = Color.FromArgb(245, 247, 250);
            contentPanel.Controls.Add(lblStatus);
            contentPanel.Controls.Add(activityPanel);
            contentPanel.Controls.Add(statsPanel);
            contentPanel.Controls.Add(btnRefresh);
            contentPanel.Controls.Add(lblTerm);
            contentPanel.Controls.Add(lblTermCaption);
            contentPanel.Controls.Add(lblEmail);
            contentPanel.Controls.Add(lblRole);
            contentPanel.Controls.Add(lblWelcome);
            contentPanel.Location = new Point(220, 72);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1060, 628);
            contentPanel.TabIndex = 1;
            // 
            // sidebarPanel
            // 
            sidebarPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebarPanel.BackColor = Color.FromArgb(32, 32, 36);
            sidebarPanel.Location = new Point(0, 72);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(220, 628);
            sidebarPanel.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Location = new Point(32, 598);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(996, 24);
            lblStatus.TabIndex = 8;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Visible = false;
            // 
            // activityPanel
            // 
            activityPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            activityPanel.BackColor = Color.White;
            activityPanel.Controls.Add(lblActivitySubtitle);
            activityPanel.Controls.Add(lblActivityTitle);
            activityPanel.Location = new Point(32, 326);
            activityPanel.Name = "activityPanel";
            activityPanel.Size = new Size(996, 266);
            activityPanel.TabIndex = 7;
            // 
            // lblActivitySubtitle
            // 
            lblActivitySubtitle.AutoSize = true;
            lblActivitySubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblActivitySubtitle.ForeColor = Color.Gray;
            lblActivitySubtitle.Location = new Point(24, 46);
            lblActivitySubtitle.Name = "lblActivitySubtitle";
            lblActivitySubtitle.Size = new Size(76, 20);
            lblActivitySubtitle.TabIndex = 1;
            lblActivitySubtitle.Text = "Loading...";
            // 
            // lblActivityTitle
            // 
            lblActivityTitle.AutoSize = true;
            lblActivityTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblActivityTitle.ForeColor = Color.FromArgb(30, 30, 30);
            lblActivityTitle.Location = new Point(24, 16);
            lblActivityTitle.Name = "lblActivityTitle";
            lblActivityTitle.Size = new Size(170, 32);
            lblActivityTitle.TabIndex = 0;
            lblActivityTitle.Text = "Recent Activity";
            // 
            // statsPanel
            // 
            statsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statsPanel.BackColor = Color.FromArgb(245, 247, 250);
            statsPanel.ColumnCount = 4;
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsPanel.Location = new Point(26, 126);
            statsPanel.Name = "statsPanel";
            statsPanel.RowCount = 2;
            statsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statsPanel.Size = new Size(1008, 180);
            statsPanel.TabIndex = 6;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(128, 0, 0);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnRefresh.ForeColor = Color.FromArgb(128, 0, 0);
            btnRefresh.Location = new Point(864, 76);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(164, 36);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblTerm
            // 
            lblTerm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTerm.AutoEllipsis = true;
            lblTerm.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTerm.ForeColor = Color.FromArgb(128, 0, 0);
            lblTerm.Location = new Point(728, 40);
            lblTerm.Name = "lblTerm";
            lblTerm.Size = new Size(300, 28);
            lblTerm.TabIndex = 4;
            lblTerm.Text = "—";
            lblTerm.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTermCaption
            // 
            lblTermCaption.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTermCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblTermCaption.ForeColor = Color.Gray;
            lblTermCaption.Location = new Point(728, 18);
            lblTermCaption.Name = "lblTermCaption";
            lblTermCaption.Size = new Size(300, 20);
            lblTermCaption.TabIndex = 3;
            lblTermCaption.Text = "ACTIVE TERM";
            lblTermCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblEmail.ForeColor = Color.Gray;
            lblEmail.Location = new Point(34, 94);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(60, 23);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblRole.ForeColor = Color.Gray;
            lblRole.Location = new Point(34, 70);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(46, 23);
            lblRole.TabIndex = 1;
            lblRole.Text = "Role";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            lblWelcome.ForeColor = Color.FromArgb(30, 30, 30);
            lblWelcome.Location = new Point(32, 14);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(200, 54);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1280, 700);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(1280, 700);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PPIU Enrollment System - Dashboard";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            activityPanel.ResumeLayout(false);
            activityPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel = null!;
        private Button btnLogout = null!;
        private Label lblBrandSub = null!;
        private Label lblBrand = null!;
        private Panel contentPanel = null!;
        private Panel sidebarPanel = null!;
        private Label lblStatus = null!;
        private Panel activityPanel = null!;
        private Label lblActivitySubtitle = null!;
        private Label lblActivityTitle = null!;
        private TableLayoutPanel statsPanel = null!;
        private Button btnRefresh = null!;
        private Label lblTerm = null!;
        private Label lblTermCaption = null!;
        private Label lblEmail = null!;
        private Label lblRole = null!;
        private Label lblWelcome = null!;
    }
}
