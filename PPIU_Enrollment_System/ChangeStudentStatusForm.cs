using System.Diagnostics;
using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class ChangeStudentStatusForm : Form
{
    private readonly UserAccount currentUser;
    private readonly int studentId;
    private readonly int currentStatusId;
    private readonly IReadOnlyList<LookupOption> statuses;

    private ComboBox cboNewStudentStatus = null!;
    private Label lblStatusFormError = null!;
    private Button btnConfirmStatusChange = null!;
    private Button btnCancelStatusChange = null!;

    public ChangeStudentStatusForm(
        UserAccount actor,
        int studentId,
        string studentName,
        int currentStatusId,
        IReadOnlyList<LookupOption> statuses)
    {
        currentUser = actor;
        this.studentId = studentId;
        this.currentStatusId = currentStatusId;
        this.statuses = statuses;

        Name = "dlgChangeStatus";
        Text = "PPIU Enrollment System - Change Student Status";
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(460, 280);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        BuildUi(studentName);
        PopulateStatuses();

        AcceptButton = btnConfirmStatusChange;
        CancelButton = btnCancelStatusChange;
    }

    private void BuildUi(string studentName)
    {
        var header = new Panel
        {
            BackColor = Color.FromArgb(128, 0, 0),
            Dock = DockStyle.Top,
            Height = 60
        };

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 10),
            Text = "Change Student Status"
        };

        var subtitle = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(255, 220, 220),
            Location = new Point(22, 36),
            Size = new Size(416, 18),
            Text = studentName
        };

        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        var content = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill
        };

        var lblStudentCaption = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.Gray,
            Location = new Point(20, 14),
            Text = "STUDENT"
        };

        var lblStudentName = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            Location = new Point(20, 34),
            Size = new Size(420, 22),
            Text = studentName
        };

        var lblCurrentStatusCaption = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.Gray,
            Location = new Point(20, 64),
            Text = "CURRENT STATUS"
        };

        var currentStatusName = statuses
            .FirstOrDefault(status => status.Id == currentStatusId)?.Name ?? "Unknown";

        var lblCurrentStatus = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(60, 60, 60),
            Location = new Point(20, 84),
            Text = currentStatusName
        };

        var lblNewStatus = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.Gray,
            Location = new Point(20, 114),
            Text = "NEW STATUS"
        };

        cboNewStudentStatus = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9F),
            FormattingEnabled = true,
            Location = new Point(20, 134),
            Name = "cboNewStudentStatus",
            Size = new Size(420, 30)
        };

        lblStatusFormError = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Firebrick,
            Location = new Point(20, 170),
            Name = "lblStatusFormError",
            Size = new Size(420, 20),
            Text = string.Empty,
            Visible = false
        };

        content.Controls.Add(lblStatusFormError);
        content.Controls.Add(cboNewStudentStatus);
        content.Controls.Add(lblNewStatus);
        content.Controls.Add(lblCurrentStatus);
        content.Controls.Add(lblCurrentStatusCaption);
        content.Controls.Add(lblStudentName);
        content.Controls.Add(lblStudentCaption);

        var footer = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Bottom,
            Height = 60
        };

        btnConfirmStatusChange = CreateFormButton(
            "Save", "btnConfirmStatusChange", 236, 14, 100, 34, primary: true);
        btnConfirmStatusChange.Click += btnConfirmStatusChange_Click;

        btnCancelStatusChange = CreateFormButton(
            "Cancel", "btnCancelStatusChange", 344, 14, 96, 34, primary: false);
        btnCancelStatusChange.DialogResult = DialogResult.Cancel;

        footer.Controls.Add(btnConfirmStatusChange);
        footer.Controls.Add(btnCancelStatusChange);

        Controls.Add(content);
        Controls.Add(footer);
        Controls.Add(header);
    }

    private void PopulateStatuses()
    {
        cboNewStudentStatus.Items.Clear();

        foreach (var status in statuses)
            cboNewStudentStatus.Items.Add(status);

        cboNewStudentStatus.SelectedItem = statuses
            .FirstOrDefault(status => status.Id == currentStatusId);
    }

    private async void btnConfirmStatusChange_Click(object? sender, EventArgs e)
    {
        if (cboNewStudentStatus.SelectedItem is not LookupOption selected)
        {
            ShowError("Select a new status.");
            return;
        }

        if (selected.Id == currentStatusId)
        {
            ShowError("Select a status different from the current one.");
            return;
        }

        SetBusy(true);

        try
        {
            await Database.SetStudentStatusAsync(studentId, selected.Id, currentUser.UserId);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SqlException ex)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ShowError("Unable to change the student status. Please try again.");
        }
        finally
        {
            if (!IsDisposed)
                SetBusy(false);
        }
    }

    private void ShowError(string message)
    {
        lblStatusFormError.Text = message;
        lblStatusFormError.Visible = true;
    }

    private void SetBusy(bool busy)
    {
        btnConfirmStatusChange.Enabled = !busy;
        btnCancelStatusChange.Enabled = !busy;
        btnConfirmStatusChange.Text = busy ? "Saving..." : "Save";
        UseWaitCursor = busy;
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
