using System.Diagnostics;
using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class NewEnrollmentForm : Form
{
    private readonly UserAccount currentUser;
    private readonly IReadOnlyList<StudentListItem> activeStudents;
    private readonly IReadOnlyList<AcademicTermOption> terms;

    private ComboBox cboStudent = null!;
    private ComboBox cboTerm = null!;
    private Label lblEnrollmentFormError = null!;
    private Button btnCreateEnrollment = null!;
    private Button btnCancelEnrollment = null!;

    public int CreatedEnrollmentId { get; private set; }

    public NewEnrollmentForm(
        UserAccount actor,
        IReadOnlyList<StudentListItem> activeStudents,
        IReadOnlyList<AcademicTermOption> terms)
    {
        currentUser = actor;
        this.activeStudents = activeStudents;
        this.terms = terms;

        Name = "dlgNewEnrollment";
        Text = "PPIU Enrollment System - New Enrollment";
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(540, 320);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        BuildUi();
        PopulateChoices();

        AcceptButton = btnCreateEnrollment;
        CancelButton = btnCancelEnrollment;
    }

    private void BuildUi()
    {
        var header = new Panel
        {
            BackColor = Color.FromArgb(128, 0, 0),
            Dock = DockStyle.Top,
            Height = 64
        };

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 10),
            Text = "New Enrollment"
        };

        var subtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(255, 220, 220),
            Location = new Point(22, 38),
            Text = "Create a pending enrollment"
        };

        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        var content = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill
        };

        var lblStudent = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.Gray,
            Location = new Point(20, 20),
            Text = "STUDENT"
        };

        cboStudent = new ComboBox
        {
            AccessibleName = "Enrollment student",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9F),
            FormattingEnabled = true,
            Location = new Point(20, 42),
            Name = "cboEnrollmentStudent",
            Size = new Size(480, 30)
        };

        var lblTerm = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.Gray,
            Location = new Point(20, 90),
            Text = "TERM"
        };

        cboTerm = new ComboBox
        {
            AccessibleName = "Enrollment term",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9F),
            FormattingEnabled = true,
            Location = new Point(20, 112),
            Name = "cboEnrollmentTerm",
            Size = new Size(480, 30)
        };

        var hint = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.Gray,
            Location = new Point(20, 150),
            Size = new Size(480, 18),
            Text = "Only active students can be enrolled."
        };

        lblEnrollmentFormError = new Label
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Firebrick,
            Location = new Point(20, 174),
            Name = "lblEnrollmentFormError",
            Size = new Size(480, 20),
            Text = string.Empty,
            Visible = false
        };

        content.Controls.Add(lblEnrollmentFormError);
        content.Controls.Add(hint);
        content.Controls.Add(cboTerm);
        content.Controls.Add(lblTerm);
        content.Controls.Add(cboStudent);
        content.Controls.Add(lblStudent);

        var footer = new Panel
        {
            BackColor = Color.White,
            Dock = DockStyle.Bottom,
            Height = 60
        };

        btnCreateEnrollment = CreateFormButton(
            "Create", "btnCreateEnrollment", 320, 14, 100, 34, primary: true);
        btnCreateEnrollment.Click += btnCreateEnrollment_Click;

        btnCancelEnrollment = CreateFormButton(
            "Cancel", "btnCancelEnrollment", 428, 14, 92, 34, primary: false);
        btnCancelEnrollment.DialogResult = DialogResult.Cancel;

        footer.Controls.Add(btnCreateEnrollment);
        footer.Controls.Add(btnCancelEnrollment);

        Controls.Add(content);
        Controls.Add(footer);
        Controls.Add(header);
    }

    private void PopulateChoices()
    {
        cboStudent.Items.Clear();
        foreach (var student in activeStudents)
        {
            cboStudent.Items.Add(new StudentOption(
                student.StudentId,
                $"{student.StudentNo} - {student.FullName}"));
        }
        cboStudent.SelectedIndex = -1;

        cboTerm.Items.Clear();
        foreach (var term in terms)
            cboTerm.Items.Add(term);

        var activeTerm = terms.FirstOrDefault(term => term.IsActive);
        cboTerm.SelectedItem = activeTerm ?? (terms.Count > 0 ? terms[0] : null);
    }

    private void ShowError(string message)
    {
        lblEnrollmentFormError.Text = message;
        lblEnrollmentFormError.Visible = true;
    }

    private async void btnCreateEnrollment_Click(object? sender, EventArgs e)
    {
        if (cboStudent.SelectedItem is not StudentOption student)
        {
            ShowError("Select a student.");
            cboStudent.Focus();
            return;
        }

        if (cboTerm.SelectedItem is not AcademicTermOption term)
        {
            ShowError("Select an academic term.");
            cboTerm.Focus();
            return;
        }

        SetBusy(true);

        try
        {
            CreatedEnrollmentId = await Database.CreateEnrollmentAsync(
                student.StudentId,
                term.TermId,
                currentUser.UserId);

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
            ShowError("Unable to create the enrollment. Please try again.");
        }
        finally
        {
            if (!IsDisposed)
                SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnCreateEnrollment.Enabled = !busy;
        btnCancelEnrollment.Enabled = !busy;
        btnCreateEnrollment.Text = busy ? "Creating..." : "Create";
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

    private sealed record StudentOption(int StudentId, string DisplayName)
    {
        public override string ToString() => DisplayName;
    }
}
