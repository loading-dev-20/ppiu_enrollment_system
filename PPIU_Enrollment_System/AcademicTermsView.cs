using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class AcademicTermsView : CatalogView
{
    private readonly UserAccount currentUser;
    private IReadOnlyList<LookupOption> semesters = Array.Empty<LookupOption>();

    public AcademicTermsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "academicTermsPage";
        Configure(
            "Academic Terms",
            "Manage school years and semesters.",
            "Add Academic Term",
            "Edit",
            null,
            "Search school year or semester...");
        SetEmptyText("No academic terms found.");

        Grid.Columns.AddRange(
            CreateColumn("Term", "colTerm", 30, 220),
            CreateColumn("School Year", "colSchoolYear", 14, 120),
            CreateColumn("Semester", "colSemester", 18, 150),
            CreateColumn("Start Date", "colStartDate", 13, 110),
            CreateColumn("End Date", "colEndDate", 13, 110),
            CreateColumn("Status", "colStatus", 10, 100));

        AddRequested += async (_, _) => await ShowEditorAsync(null);
        Action1Requested += async (_, _) =>
        {
            if (SelectedItem is AcademicTermOption term)
                await ShowEditorAsync(term);
        };
        DeleteRequested += async (_, _) =>
        {
            if (SelectedItem is AcademicTermOption term)
                await DeleteTermAsync(term);
        };

        if (currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            EnableDeleteAction();
    }

    private async Task DeleteTermAsync(AcademicTermOption term)
    {
        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete academic term {term.TermName}?",
                "Delete Academic Term",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteAcademicTermAsync(term.TermId, currentUser.UserId);
            await ReloadAsync();
            SetStatus($"Academic term {term.TermName} deleted.", false);
        }
        catch (SqlException ex)
        {
            SetStatus(ex.Message, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to delete the academic term. Please try again.", true);
        }
    }

    protected override async Task LoadDataAsync()
    {
        if (semesters.Count == 0)
            semesters = await Database.GetSemestersAsync();

        var terms = await Database.GetAcademicTermsAsync(includeInactive: true);
        var search = SearchText;

        var filtered = string.IsNullOrWhiteSpace(search)
            ? terms.ToList()
            : terms.Where(term =>
                term.TermName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                term.SchoolYear.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                term.SemesterName.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var rows = filtered.Select(term => new CatalogRow(
            new[]
            {
                term.TermName,
                term.SchoolYear,
                term.SemesterName,
                term.StartDate.ToString("dd MMM yyyy"),
                term.EndDate.ToString("dd MMM yyyy"),
                term.IsActive ? "Active" : "Inactive"
            },
            term));

        SetRows(rows, $"{filtered.Count:N0} academic terms");
    }

    private async Task ShowEditorAsync(AcademicTermOption? term)
    {
        if (semesters.Count == 0)
            semesters = await Database.GetSemestersAsync();

        var fields = new[]
        {
            new FormField("schoolYear", "School Year", FormFieldType.Text, true, 9,
                Placeholder: "2026-2027"),
            new FormField("semester", "Semester", FormFieldType.Combo, true,
                Choices: semesters.Select(semester =>
                    new FormChoice(semester.Id, semester.Name)).ToList()),
            new FormField("startDate", "Start Date", FormFieldType.Date),
            new FormField("endDate", "End Date", FormFieldType.Date),
            new FormField("active", "Active", FormFieldType.CheckBox)
        };

        var values = new Dictionary<string, object?>
        {
            ["schoolYear"] = term?.SchoolYear ?? string.Empty,
            ["semester"] = term?.SemesterId ?? (semesters.Count > 0 ? semesters[0].Id : 0),
            ["startDate"] = term?.StartDate ?? DateTime.Today,
            ["endDate"] = term?.EndDate ?? DateTime.Today.AddMonths(5),
            ["active"] = term?.IsActive ?? false
        };

        using var form = new RecordEditForm(
            term is null ? "Add Academic Term" : "Edit Academic Term",
            term is null ? "Create a school year and semester" : "Update the academic term",
            fields,
            values,
            async result =>
            {
                var startDate = (DateTime)(result["startDate"] ?? DateTime.Today);
                var endDate = (DateTime)(result["endDate"] ?? DateTime.Today);

                if (endDate <= startDate)
                    return "End date must be after the start date.";

                try
                {
                    await Database.UpsertAcademicTermAsync(
                        term?.TermId,
                        result["schoolYear"]?.ToString() ?? string.Empty,
                        Convert.ToInt32(result["semester"]),
                        startDate,
                        endDate,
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
                    return "Unable to save the academic term. Please try again.";
                }
            },
            term is null ? "Create" : "Save");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await ReloadAsync();
    }
}
