using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class ProgramsView : CatalogView
{
    private readonly UserAccount currentUser;

    public ProgramsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "programsPage";
        Configure(
            "Programs",
            "Manage degree programs.",
            "Add Program",
            "Edit",
            null,
            "Search program code or name...");
        SetEmptyText("No programs found.");

        Grid.Columns.AddRange(
            CreateColumn("Program Code", "colCode", 14, 120),
            CreateColumn("Program Name", "colName", 36, 280),
            CreateColumn("Department", "colDepartment", 26, 180),
            CreateColumn("Years", "colYears", 10, 80),
            CreateColumn("Status", "colStatus", 10, 100));

        AddRequested += async (_, _) => await ShowEditorAsync(null);
        Action1Requested += async (_, _) =>
        {
            if (SelectedItem is ProgramLookup program)
                await ShowEditorAsync(program);
        };
        DeleteRequested += async (_, _) =>
        {
            if (SelectedItem is ProgramLookup program)
                await DeleteProgramAsync(program);
        };

        if (currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            EnableDeleteAction();
    }

    private async Task DeleteProgramAsync(ProgramLookup program)
    {
        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete program {program.ProgramCode} - {program.ProgramName}?",
                "Delete Program",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteProgramAsync(program.ProgramId, currentUser.UserId);
            await ReloadAsync();
            SetStatus($"Program {program.ProgramCode} deleted.", false);
        }
        catch (SqlException ex)
        {
            SetStatus(ex.Message, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to delete the program. Please try again.", true);
        }
    }

    protected override async Task LoadDataAsync()
    {
        var programs = await Database.GetProgramsAsync(includeInactive: true);
        var search = SearchText;

        var filtered = string.IsNullOrWhiteSpace(search)
            ? programs
            : programs.Where(program =>
                program.ProgramCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                program.ProgramName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (program.Department?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        var rows = filtered.Select(program => new CatalogRow(
            new[]
            {
                program.ProgramCode,
                program.ProgramName,
                program.Department ?? "—",
                program.YearsToComplete.ToString(),
                program.IsActive ? "Active" : "Inactive"
            },
            program));

        SetRows(rows, $"{filtered.Count:N0} programs");
    }

    private async Task ShowEditorAsync(ProgramLookup? program)
    {
        var fields = new[]
        {
            new FormField("code", "Program Code", FormFieldType.Text, true, 20),
            new FormField("name", "Program Name", FormFieldType.Text, true, 150),
            new FormField("department", "Department", FormFieldType.Text, false, 100),
            new FormField("years", "Years to Complete", FormFieldType.Number, true, Minimum: 1, Maximum: 6),
            new FormField("active", "Active", FormFieldType.CheckBox)
        };

        var values = new Dictionary<string, object?>
        {
            ["code"] = program?.ProgramCode ?? string.Empty,
            ["name"] = program?.ProgramName ?? string.Empty,
            ["department"] = program?.Department ?? string.Empty,
            ["years"] = program?.YearsToComplete ?? 4,
            ["active"] = program?.IsActive ?? true
        };

        using var form = new RecordEditForm(
            program is null ? "Add Program" : "Edit Program",
            program is null ? "Create a degree program" : "Update the degree program",
            fields,
            values,
            async result =>
            {
                try
                {
                    await Database.UpsertProgramAsync(
                        program?.ProgramId,
                        result["code"]?.ToString() ?? string.Empty,
                        result["name"]?.ToString() ?? string.Empty,
                        result["department"]?.ToString(),
                        Convert.ToInt32(result["years"]),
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
                    return "Unable to save the program. Please try again.";
                }
            },
            program is null ? "Create" : "Save");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await ReloadAsync();
    }
}
