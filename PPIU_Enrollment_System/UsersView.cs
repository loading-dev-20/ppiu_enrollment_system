using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class UsersView : CatalogView
{
    private readonly UserAccount currentUser;
    private IReadOnlyList<StudentListItem> students = Array.Empty<StudentListItem>();
    private IReadOnlyList<InstructorRecord> instructors = Array.Empty<InstructorRecord>();

    public UsersView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "usersPage";
        Configure(
            "Users",
            "Manage system user accounts.",
            "Add User",
            "Edit",
            "Reset Password",
            "Search username, name, email, or role...");
        SetEmptyText("No users found.");

        Grid.Columns.AddRange(
            CreateColumn("Username", "colUsername", 14, 120),
            CreateColumn("Full Name", "colFullName", 22, 180),
            CreateColumn("Email", "colEmail", 22, 180),
            CreateColumn("Role", "colRole", 12, 100),
            CreateColumn("Linked To", "colLinked", 22, 180),
            CreateColumn("Status", "colStatus", 8, 90));

        AddRequested += async (_, _) => await ShowEditorAsync(null);
        Action1Requested += async (_, _) =>
        {
            if (SelectedItem is UserListRecord user)
                await ShowEditorAsync(user);
        };
        Action2Requested += async (_, _) =>
        {
            if (SelectedItem is UserListRecord user)
                await ShowResetPasswordAsync(user);
        };
        DeleteRequested += async (_, _) =>
        {
            if (SelectedItem is UserListRecord user)
                await DeleteUserAsync(user);
        };

        if (currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            EnableDeleteAction();
    }

    private async Task DeleteUserAsync(UserListRecord user)
    {
        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete user {user.Username} ({user.Role})?",
                "Delete User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteUserAsync(user.UserId, currentUser.UserId);
            await ReloadAsync();
            SetStatus($"User {user.Username} deleted.", false);
        }
        catch (SqlException ex)
        {
            SetStatus(ex.Message, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to delete the user. Please try again.", true);
        }
    }

    protected override async Task LoadDataAsync()
    {
        if (!currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            SetRows(Array.Empty<CatalogRow>(), "Administrator access required");
            SetEmptyText("Administrator access required.");
            return;
        }

        await EnsureLookupsAsync();

        var users = await Database.GetUsersAsync();
        var search = SearchText;

        var filtered = string.IsNullOrWhiteSpace(search)
            ? users.ToList()
            : users.Where(user =>
                user.Username.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                user.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (user.Email?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                user.Role.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var rows = filtered.Select(user => new CatalogRow(
            new[]
            {
                user.Username,
                user.FullName,
                user.Email ?? "—",
                user.Role,
                LinkedTo(user),
                user.IsActive ? "Active" : "Inactive"
            },
            user));

        SetRows(rows, $"{filtered.Count:N0} users");
    }

    private async Task EnsureLookupsAsync()
    {
        if (students.Count > 0 && instructors.Count > 0)
            return;

        var studentsTask = Database.GetStudentsAsync(
            search: null,
            programId: null,
            yearLevelId: null,
            studentStatusId: null,
            pageNumber: 1,
            pageSize: 200);

        var instructorsTask = Database.GetInstructorsAsync(includeInactive: true);
        await Task.WhenAll(new Task[] { studentsTask, instructorsTask });

        students = (await studentsTask).Students;
        instructors = await instructorsTask;
    }

    private static string LinkedTo(UserListRecord user) => user.Role switch
    {
        "Student" => string.Join(" - ", new[] { user.StudentNo, user.StudentName }
            .Where(part => !string.IsNullOrWhiteSpace(part))),
        "Instructor" => string.Join(" - ", new[] { user.EmployeeNo, user.InstructorName }
            .Where(part => !string.IsNullOrWhiteSpace(part))),
        _ => "—"
    };

    private async Task ShowEditorAsync(UserListRecord? user)
    {
        await EnsureLookupsAsync();

        var fields = new List<FormField>
        {
            new("username", "Username", FormFieldType.Text, true, 50),
            new("fullName", "Full Name", FormFieldType.Text, true, 100),
            new("email", "Email", FormFieldType.Text, false, 100),
            new("role", "Role", FormFieldType.Combo, true,
                Choices: new[]
                {
                    new FormChoice("Admin", "Admin"),
                    new FormChoice("Registrar", "Registrar"),
                    new FormChoice("Instructor", "Instructor"),
                    new FormChoice("Student", "Student")
                }),
            new("student", "Linked Student", FormFieldType.Combo, false,
                Choices: new[] { new FormChoice(0, "— None —") }
                    .Concat(students.Select(student =>
                        new FormChoice(student.StudentId, $"{student.StudentNo} - {student.FullName}")))
                    .ToList()),
            new("instructor", "Linked Instructor", FormFieldType.Combo, false,
                Choices: new[] { new FormChoice(0, "— None —") }
                    .Concat(instructors.Select(instructor =>
                        new FormChoice(instructor.InstructorId, instructor.FullName)))
                    .ToList()),
            new("active", "Active", FormFieldType.CheckBox)
        };

        if (user is null)
        {
            fields.Add(new FormField(
                "password", "Password", FormFieldType.Password, true, 100,
                Placeholder: "At least 8 characters"));
        }

        var values = new Dictionary<string, object?>
        {
            ["username"] = user?.Username ?? string.Empty,
            ["fullName"] = user?.FullName ?? string.Empty,
            ["email"] = user?.Email ?? string.Empty,
            ["role"] = user?.Role ?? "Registrar",
            ["student"] = user?.StudentId ?? 0,
            ["instructor"] = user?.InstructorId ?? 0,
            ["active"] = user?.IsActive ?? true,
            ["password"] = string.Empty
        };

        using var form = new RecordEditForm(
            user is null ? "Add User" : "Edit User",
            user is null ? "Create a system user account" : "Update the system user account",
            fields,
            values,
            async result =>
            {
                var role = result["role"]?.ToString() ?? "Registrar";
                var studentId = Convert.ToInt32(result["student"]);
                var instructorId = Convert.ToInt32(result["instructor"]);

                if (role == "Student" && studentId == 0)
                    return "Select a linked student for the Student role.";

                if (role == "Instructor" && instructorId == 0)
                    return "Select a linked instructor for the Instructor role.";

                var password = result["password"]?.ToString() ?? string.Empty;
                string? passwordHash = null;

                if (user is null)
                {
                    if (password.Length < 8)
                        return "Password must be at least 8 characters.";

                    passwordHash = PasswordHasher.Hash(password);
                }

                try
                {
                    await Database.UpsertUserAsync(
                        user?.UserId,
                        result["username"]?.ToString() ?? string.Empty,
                        passwordHash,
                        result["fullName"]?.ToString() ?? string.Empty,
                        result["email"]?.ToString(),
                        role,
                        role == "Student" ? studentId : null,
                        role == "Instructor" ? instructorId : null,
                        result["active"] is true,
                        currentUser.UserId);

                    return null;
                }
                catch (SqlException ex)
                {
                    return ex.Message;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    return "Unable to save the user. Please try again.";
                }
            },
            user is null ? "Create" : "Save");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await ReloadAsync();
    }

    private async Task ShowResetPasswordAsync(UserListRecord user)
    {
        var fields = new[]
        {
            new FormField("password", "New Password", FormFieldType.Password, true, 100),
            new FormField("confirm", "Confirm Password", FormFieldType.Password, true, 100)
        };

        using var form = new RecordEditForm(
            "Reset Password",
            $"Reset the password for {user.Username}",
            fields,
            new Dictionary<string, object?>(),
            async result =>
            {
                var password = result["password"]?.ToString() ?? string.Empty;
                var confirm = result["confirm"]?.ToString() ?? string.Empty;

                if (password.Length < 8)
                    return "Password must be at least 8 characters.";

                if (password != confirm)
                    return "Passwords do not match.";

                try
                {
                    await Database.AdminResetPasswordAsync(
                        user.UserId,
                        PasswordHasher.Hash(password),
                        currentUser.UserId);

                    return null;
                }
                catch (SqlException ex)
                {
                    return ex.Message;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    return "Unable to reset the password. Please try again.";
                }
            },
            "Reset Password");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            SetStatus($"Password reset for {user.Username}.", isError: false);
    }
}
