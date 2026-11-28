using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed partial class SettingsView : UserControl, ILoadablePage
{
    private readonly UserAccount currentUser;
    private bool isBusy;

    public SettingsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        InitializeComponent();
        Name = "settingsPage";

        if (!IsAdmin)
        {
            SetEditorEnabled(false);
            ShowStatus("Administrator access required.", isError: true);
        }

        btnSaveSettings.Click += async (_, _) => await SaveAsync();
    }

    private bool IsAdmin => currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

    public async Task EnsureLoadedAsync()
    {
        if (isBusy || !IsAdmin)
            return;

        SetBusy(true);

        try
        {
            var settings = await Database.GetAppSettingsAsync();
            txtInstitutionName.Text = settings.InstitutionName;
            txtAddress.Text = settings.InstitutionAddress ?? string.Empty;
            txtEmail.Text = settings.ContactEmail ?? string.Empty;
            txtPhone.Text = settings.ContactPhone ?? string.Empty;
            numPageSize.Value = Math.Clamp(settings.DefaultPageSize, 5, 100);
            chkDarkTheme.Checked = string.Equals(
                settings.Theme, "Dark", StringComparison.OrdinalIgnoreCase);
            ShowStatus(string.Empty, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ShowStatus("Unable to load settings. Please try again.", isError: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task SaveAsync()
    {
        if (isBusy || !IsAdmin)
            return;

        var institutionName = txtInstitutionName.Text.Trim();
        if (institutionName.Length == 0)
        {
            ShowStatus("Institution name is required.", isError: true);
            txtInstitutionName.Focus();
            return;
        }

        var theme = chkDarkTheme.Checked ? "Dark" : "Light";

        SetBusy(true);

        try
        {
            await Database.UpdateAppSettingsAsync(
                institutionName,
                txtAddress.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPhone.Text.Trim(),
                (int)numPageSize.Value,
                theme,
                currentUser.UserId);

            ThemeManager.SetTheme(theme == "Dark" ? AppTheme.Dark : AppTheme.Light);
            ApplyInstitutionName(institutionName);
            ShowStatus("Settings saved.", isError: false);
        }
        catch (SqlException ex)
        {
            ShowStatus(ex.Message, isError: true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ShowStatus("Unable to save settings. Please try again.", isError: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ApplyInstitutionName(string institutionName)
    {
        if (FindForm() is not Form form)
            return;

        var labels = form.Controls.Find("lblBrandSub", searchAllChildren: true);
        if (labels.Length > 0)
            labels[0].Text = institutionName;
    }

    private void SetBusy(bool busy)
    {
        isBusy = busy;
        UseWaitCursor = busy;
        btnSaveSettings.Enabled = !busy && IsAdmin;
        SetEditorEnabled(!busy && IsAdmin);
    }

    private void SetEditorEnabled(bool enabled)
    {
        txtInstitutionName.Enabled = enabled;
        txtAddress.Enabled = enabled;
        txtEmail.Enabled = enabled;
        txtPhone.Enabled = enabled;
        numPageSize.Enabled = enabled;
        chkDarkTheme.Enabled = enabled;
        btnSaveSettings.Enabled = enabled;
    }

    private void ShowStatus(string message, bool isError)
    {
        lblSettingsStatus.Text = message;
        lblSettingsStatus.ForeColor = isError
            ? ThemeManager.ErrorColor
            : ThemeManager.SuccessColor;
        lblSettingsStatus.Visible = !string.IsNullOrWhiteSpace(message);
    }
}
