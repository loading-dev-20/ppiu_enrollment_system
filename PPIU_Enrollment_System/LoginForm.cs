using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

public partial class LoginForm : Form
{
    public UserAccount? AuthenticatedUser { get; private set; }

    public LoginForm()
    {
        InitializeComponent();

        AcceptButton = btnLogin;
        CancelButton = btnClose;

        LoadRememberedLogin();

        Shown += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
                txtUsername.Focus();
            else
                txtPassword.Focus();
        };
    }

    private void LoadRememberedLogin()
    {
        var remembered = LoginPreferences.Load();

        if (!string.IsNullOrWhiteSpace(remembered))
        {
            txtUsername.Text = remembered.Trim();
            chkRemember.Checked = true;
        }
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var identifier = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(identifier))
        {
            ShowStatus("Enter your username or email.");
            txtUsername.Focus();
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowStatus("Enter your password.");
            txtPassword.Focus();
            return;
        }

        SetBusy(true);

        try
        {
            var user = await Database.FindUserAsync(identifier);

            if (user is null)
            {
                await Database.RecordLoginAsync(null, identifier, false, "Unknown username or email.");
                ShowStatus("Invalid username/email or password.");
                return;
            }

            if (!user.IsActive)
            {
                await Database.RecordLoginAsync(user.UserId, identifier, false, "Account is inactive.");
                ShowStatus("This account is disabled. Please contact the registrar.");
                return;
            }

            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                await Database.RecordLoginAsync(user.UserId, identifier, false, "Incorrect password.");
                ShowStatus("Invalid username/email or password.");
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            await Database.RecordLoginAsync(user.UserId, identifier, true, "Login successful.");
            LoginPreferences.Save(chkRemember.Checked ? identifier : null);

            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            ShowStatus("Unable to sign in. Please try again.");
            MessageBox.Show(this, ex.Message, "Sign-in error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
                SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        if (IsDisposed)
            return;

        btnLogin.Enabled = !busy;
        btnLogin.Text = busy ? "SIGNING IN..." : "LOGIN";
        btnLogin.Cursor = busy ? Cursors.WaitCursor : Cursors.Hand;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void ShowStatus(string message)
    {
        statusLabel.Text = message;
        statusLabel.ForeColor = Color.Firebrick;
        statusLabel.Visible = true;
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void leftPanel_Paint(object? sender, PaintEventArgs e)
    {

    }

    private void welcomeLabel_Click(object? sender, EventArgs e)
    {

    }
}
