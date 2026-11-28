#nullable enable
#pragma warning disable CS8600

namespace PPIU_Enrollment_System
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            leftPanel = new Panel();
            copyrightLabel = new Label();
            welcomeText = new Label();
            welcomeLabel = new Label();
            rightPanel = new Panel();
            pictureBox1 = new PictureBox();
            footerLabel = new Label();
            helpLabel = new Label();
            logoPictureBox = new PictureBox();
            btnLogin = new Button();
            statusLabel = new Label();
            chkShowPassword = new CheckBox();
            chkRemember = new CheckBox();
            passwordPanel = new Panel();
            txtPassword = new TextBox();
            passwordLabel = new Label();
            identifierPanel = new Panel();
            txtUsername = new TextBox();
            identifierLabel = new Label();
            subtitleLabel = new Label();
            btnClose = new Button();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
            passwordPanel.SuspendLayout();
            identifierPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(128, 0, 0);
            leftPanel.Controls.Add(copyrightLabel);
            leftPanel.Controls.Add(welcomeText);
            leftPanel.Controls.Add(welcomeLabel);
            leftPanel.Location = new Point(-13, -5);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(575, 749);
            leftPanel.TabIndex = 0;
            leftPanel.Paint += leftPanel_Paint;
            // 
            // copyrightLabel
            // 
            copyrightLabel.AutoSize = true;
            copyrightLabel.Font = new Font("Segoe UI", 8.5F);
            copyrightLabel.ForeColor = Color.FromArgb(230, 200, 200);
            copyrightLabel.Location = new Point(60, 685);
            copyrightLabel.Name = "copyrightLabel";
            copyrightLabel.Size = new Size(299, 20);
            copyrightLabel.TabIndex = 4;
            copyrightLabel.Text = "© 2026 Phnom Penh International University";
            // 
            // welcomeText
            // 
            welcomeText.Font = new Font("Segoe UI", 11F);
            welcomeText.ForeColor = Color.FromArgb(255, 235, 235);
            welcomeText.Location = new Point(34, 107);
            welcomeText.Name = "welcomeText";
            welcomeText.Size = new Size(440, 70);
            welcomeText.TabIndex = 3;
            welcomeText.Text = "Sign in to manage student enrollment,\r\nsubjects, grades, and academic records.";
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(25, 37);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(526, 60);
            welcomeLabel.TabIndex = 1;
            welcomeLabel.Text = "PPIU Enrollment System";
            welcomeLabel.Click += welcomeLabel_Click;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.White;
            rightPanel.Controls.Add(pictureBox1);
            rightPanel.Controls.Add(footerLabel);
            rightPanel.Controls.Add(helpLabel);
            rightPanel.Controls.Add(logoPictureBox);
            rightPanel.Controls.Add(btnLogin);
            rightPanel.Controls.Add(statusLabel);
            rightPanel.Controls.Add(chkShowPassword);
            rightPanel.Controls.Add(chkRemember);
            rightPanel.Controls.Add(passwordPanel);
            rightPanel.Controls.Add(passwordLabel);
            rightPanel.Controls.Add(identifierPanel);
            rightPanel.Controls.Add(identifierLabel);
            rightPanel.Controls.Add(subtitleLabel);
            rightPanel.Controls.Add(btnClose);
            rightPanel.Location = new Point(560, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(503, 733);
            rightPanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(206, 130);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(97, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // footerLabel
            // 
            footerLabel.Font = new Font("Segoe UI", 8.5F);
            footerLabel.ForeColor = Color.Gray;
            footerLabel.Location = new Point(0, 665);
            footerLabel.Name = "footerLabel";
            footerLabel.Size = new Size(503, 20);
            footerLabel.TabIndex = 13;
            footerLabel.Text = "© 2026 PPIU. All rights reserved.";
            footerLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // helpLabel
            // 
            helpLabel.Font = new Font("Segoe UI", 8.5F);
            helpLabel.ForeColor = Color.Gray;
            helpLabel.Location = new Point(0, 635);
            helpLabel.Name = "helpLabel";
            helpLabel.Size = new Size(503, 20);
            helpLabel.TabIndex = 12;
            helpLabel.Text = "Need help? Contact the Registrar's Office.";
            helpLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logoPictureBox
            // 
            logoPictureBox.Image = (Image)resources.GetObject("logoPictureBox.Image");
            logoPictureBox.Location = new Point(72, 32);
            logoPictureBox.Name = "logoPictureBox";
            logoPictureBox.Size = new Size(370, 82);
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.TabIndex = 0;
            logoPictureBox.TabStop = false;
            // 
            // btnLogin
            // 
            btnLogin.AccessibleName = "Login";
            btnLogin.AccessibleRole = AccessibleRole.TitleBar;
            btnLogin.BackColor = Color.FromArgb(200, 16, 46);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(150, 10, 30);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 14, 40);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(72, 530);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(359, 64);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // statusLabel
            // 
            statusLabel.Font = new Font("Segoe UI", 9F);
            statusLabel.ForeColor = Color.Firebrick;
            statusLabel.Location = new Point(72, 465);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(359, 50);
            statusLabel.TabIndex = 11;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Visible = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(70, 70, 70);
            chkShowPassword.Location = new Point(300, 438);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(134, 24);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Font = new Font("Segoe UI", 9F);
            chkRemember.ForeColor = Color.FromArgb(70, 70, 70);
            chkRemember.Location = new Point(72, 438);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(129, 24);
            chkRemember.TabIndex = 2;
            chkRemember.Text = "Remember me";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // passwordPanel
            // 
            passwordPanel.BackColor = Color.WhiteSmoke;
            passwordPanel.Controls.Add(txtPassword);
            passwordPanel.Location = new Point(72, 374);
            passwordPanel.Name = "passwordPanel";
            passwordPanel.Size = new Size(359, 48);
            passwordPanel.TabIndex = 10;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.WhiteSmoke;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Century Gothic", 12F);
            txtPassword.ForeColor = Color.FromArgb(40, 40, 40);
            txtPassword.Location = new Point(12, 9);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(335, 25);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            passwordLabel.ForeColor = Color.FromArgb(100, 100, 100);
            passwordLabel.Location = new Point(72, 352);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(91, 20);
            passwordLabel.TabIndex = 9;
            passwordLabel.Text = "PASSWORD";
            // 
            // identifierPanel
            // 
            identifierPanel.BackColor = Color.WhiteSmoke;
            identifierPanel.Controls.Add(txtUsername);
            identifierPanel.Location = new Point(72, 287);
            identifierPanel.Name = "identifierPanel";
            identifierPanel.Size = new Size(359, 48);
            identifierPanel.TabIndex = 8;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.WhiteSmoke;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Century Gothic", 12F);
            txtUsername.ForeColor = Color.FromArgb(40, 40, 40);
            txtUsername.Location = new Point(12, 9);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username or email";
            txtUsername.Size = new Size(335, 25);
            txtUsername.TabIndex = 0;
            // 
            // identifierLabel
            // 
            identifierLabel.AutoSize = true;
            identifierLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            identifierLabel.ForeColor = Color.FromArgb(100, 100, 100);
            identifierLabel.Location = new Point(72, 265);
            identifierLabel.Name = "identifierLabel";
            identifierLabel.Size = new Size(166, 20);
            identifierLabel.TabIndex = 7;
            identifierLabel.Text = "USERNAME OR EMAIL";
            // 
            // subtitleLabel
            // 
            subtitleLabel.Font = new Font("Segoe UI", 10F);
            subtitleLabel.ForeColor = Color.Gray;
            subtitleLabel.Location = new Point(8, 223);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(488, 24);
            subtitleLabel.TabIndex = 6;
            subtitleLabel.Text = "Sign in to your PPIU account";
            subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 14F);
            btnClose.ForeColor = Color.Gray;
            btnClose.Location = new Point(455, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(36, 36);
            btnClose.TabIndex = 10;
            btnClose.TabStop = false;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1063, 733);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PPIU Enrollment System - Login";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
            passwordPanel.ResumeLayout(false);
            passwordPanel.PerformLayout();
            identifierPanel.ResumeLayout(false);
            identifierPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel leftPanel = null!;
        private Label copyrightLabel = null!;
        private Label welcomeText = null!;
        private Label welcomeLabel = null!;
        private Panel rightPanel = null!;
        private Label footerLabel = null!;
        private Label helpLabel = null!;
        private Button btnLogin = null!;
        private Label statusLabel = null!;
        private CheckBox chkShowPassword = null!;
        private CheckBox chkRemember = null!;
        private Panel passwordPanel = null!;
        private TextBox txtPassword = null!;
        private Label passwordLabel = null!;
        private Panel identifierPanel = null!;
        private TextBox txtUsername = null!;
        private Label identifierLabel = null!;
        private Label subtitleLabel = null!;
        private Button btnClose = null!;
        private PictureBox logoPictureBox = null!;
        private PictureBox pictureBox1 = null!;
    }
}
