using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class InstructorsView : CatalogView
{
    private readonly UserAccount currentUser;

    public InstructorsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "instructorsPage";
        Configure(
            "Instructors",
            "Manage instructor records.",
            "Add Instructor",
            "Edit",
            null,
            "Search employee no, name, or email...");
        SetEmptyText("No instructors found.");

        Grid.Columns.AddRange(
            CreateColumn("Employee No", "colEmployeeNo", 13, 110),
            CreateColumn("Full Name", "colFullName", 25, 190),
            CreateColumn("Email", "colEmail", 24, 190),
            CreateColumn("Contact No", "colContact", 14, 110),
            CreateColumn("Department", "colDepartment", 16, 140),
            CreateColumn("Status", "colStatus", 8, 90));

        AddRequested += async (_, _) => await ShowEditorAsync(null);
        Action1Requested += async (_, _) =>
        {
            if (SelectedItem is InstructorRecord instructor)
                await ShowEditorAsync(instructor);
        };
        DeleteRequested += async (_, _) =>
        {
            if (SelectedItem is InstructorRecord instructor)
                await DeleteInstructorAsync(instructor);
        };

        if (currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            EnableDeleteAction();
    }

    private async Task DeleteInstructorAsync(InstructorRecord instructor)
    {
        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete instructor {instructor.FullName}?",
                "Delete Instructor",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteInstructorAsync(instructor.InstructorId, currentUser.UserId);
            await ReloadAsync();
            SetStatus($"Instructor {instructor.FullName} deleted.", false);
        }
        catch (SqlException ex)
        {
            SetStatus(ex.Message, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to delete the instructor. Please try again.", true);
        }
    }

    protected override async Task LoadDataAsync()
    {
        var instructors = await Database.GetInstructorsAsync(includeInactive: true);
        var search = SearchText;

        var filtered = string.IsNullOrWhiteSpace(search)
            ? instructors.ToList()
            : instructors.Where(instructor =>
                instructor.EmployeeNo.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                instructor.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (instructor.Email?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (instructor.Department?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        var rows = filtered.Select(instructor => new CatalogRow(
            new[]
            {
                instructor.EmployeeNo,
                instructor.FullName,
                instructor.Email ?? "—",
                instructor.ContactNo ?? "—",
                instructor.Department ?? "—",
                instructor.IsActive ? "Active" : "Inactive"
            },
            instructor));

        SetRows(rows, $"{filtered.Count:N0} instructors");
    }

    private async Task ShowEditorAsync(InstructorRecord? instructor)
    {
        var fields = new[]
        {
            new FormField("employeeNo", "Employee No", FormFieldType.Text, true, 20),
            new FormField("firstName", "First Name", FormFieldType.Text, true, 50),
            new FormField("middleName", "Middle Name", FormFieldType.Text, false, 50),
            new FormField("lastName", "Last Name", FormFieldType.Text, true, 50),
            new FormField("email", "Email", FormFieldType.Text, false, 100),
            new FormField("contactNo", "Contact No", FormFieldType.Text, false, 20),
            new FormField("department", "Department", FormFieldType.Text, false, 100),
            new FormField("active", "Active", FormFieldType.CheckBox)
        };

        var values = new Dictionary<string, object?>
        {
            ["employeeNo"] = instructor?.EmployeeNo ?? string.Empty,
            ["firstName"] = instructor?.FirstName ?? string.Empty,
            ["middleName"] = instructor?.MiddleName ?? string.Empty,
            ["lastName"] = instructor?.LastName ?? string.Empty,
            ["email"] = instructor?.Email ?? string.Empty,
            ["contactNo"] = instructor?.ContactNo ?? string.Empty,
            ["department"] = instructor?.Department ?? string.Empty,
            ["active"] = instructor?.IsActive ?? true
        };

        using var form = new RecordEditForm(
            instructor is null ? "Add Instructor" : "Edit Instructor",
            instructor is null ? "Create an instructor record" : "Update the instructor record",
            fields,
            values,
            async result =>
            {
                try
                {
                    await Database.UpsertInstructorAsync(
                        instructor?.InstructorId,
                        result["employeeNo"]?.ToString() ?? string.Empty,
                        result["firstName"]?.ToString() ?? string.Empty,
                        result["middleName"]?.ToString(),
                        result["lastName"]?.ToString() ?? string.Empty,
                        result["email"]?.ToString(),
                        result["contactNo"]?.ToString(),
                        result["department"]?.ToString(),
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
                    return "Unable to save the instructor. Please try again.";
                }
            },
            instructor is null ? "Create" : "Save");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await ReloadAsync();
    }
}
