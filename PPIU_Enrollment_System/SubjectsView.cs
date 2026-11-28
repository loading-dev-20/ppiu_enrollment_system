using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class SubjectsView : CatalogView
{
    private readonly UserAccount currentUser;
    private IReadOnlyList<ProgramLookup> programs = Array.Empty<ProgramLookup>();
    private IReadOnlyList<LookupOption> yearLevels = Array.Empty<LookupOption>();
    private IReadOnlyList<LookupOption> semesters = Array.Empty<LookupOption>();

    public SubjectsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "subjectsPage";
        Configure(
            "Subjects",
            "Manage subjects and unit loads.",
            "Add Subject",
            "Edit",
            null,
            "Search subject code or title...");
        SetEmptyText("No subjects found.");

        Grid.Columns.AddRange(
            CreateColumn("Subject Code", "colCode", 12, 100),
            CreateColumn("Subject Title", "colTitle", 30, 230),
            CreateColumn("Units", "colUnits", 8, 65),
            CreateColumn("Program", "colProgram", 14, 110),
            CreateColumn("Year Level", "colYearLevel", 12, 95),
            CreateColumn("Semester", "colSemester", 15, 130),
            CreateColumn("Status", "colStatus", 9, 90));

        AddRequested += async (_, _) => await ShowEditorAsync(null);
        Action1Requested += async (_, _) =>
        {
            if (SelectedItem is SubjectRecord subject)
                await ShowEditorAsync(subject);
        };
        DeleteRequested += async (_, _) =>
        {
            if (SelectedItem is SubjectRecord subject)
                await DeleteSubjectAsync(subject);
        };

        if (currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            EnableDeleteAction();
    }

    private async Task DeleteSubjectAsync(SubjectRecord subject)
    {
        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete subject {subject.SubjectCode} - {subject.SubjectTitle}?",
                "Delete Subject",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteSubjectAsync(subject.SubjectId, currentUser.UserId);
            await ReloadAsync();
            SetStatus($"Subject {subject.SubjectCode} deleted.", false);
        }
        catch (SqlException ex)
        {
            SetStatus(ex.Message, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to delete the subject. Please try again.", true);
        }
    }

    protected override async Task LoadDataAsync()
    {
        await EnsureLookupsAsync();

        var subjects = await Database.GetSubjectsAsync(includeInactive: true);
        var search = SearchText;

        var filtered = string.IsNullOrWhiteSpace(search)
            ? subjects.ToList()
            : subjects.Where(subject =>
                subject.SubjectCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                subject.SubjectTitle.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (subject.ProgramCode?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                subject.YearLevelName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                subject.SemesterName.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var rows = filtered.Select(subject => new CatalogRow(
            new[]
            {
                subject.SubjectCode,
                subject.SubjectTitle,
                subject.Units.ToString("0.##"),
                subject.ProgramCode ?? "—",
                subject.YearLevelName,
                subject.SemesterName,
                subject.IsActive ? "Active" : "Inactive"
            },
            subject));

        SetRows(rows, $"{filtered.Count:N0} subjects");
    }

    private async Task EnsureLookupsAsync()
    {
        if (programs.Count > 0 && yearLevels.Count > 0 && semesters.Count > 0)
            return;

        var programsTask = Database.GetProgramsAsync(includeInactive: true);
        var yearLevelsTask = Database.GetStudentLookupsAsync();
        var semestersTask = Database.GetSemestersAsync();
        await Task.WhenAll(new Task[] { programsTask, yearLevelsTask, semestersTask });

        programs = await programsTask;
        yearLevels = (await yearLevelsTask).YearLevels;
        semesters = await semestersTask;
    }

    private async Task ShowEditorAsync(SubjectRecord? subject)
    {
        await EnsureLookupsAsync();

        var fields = new[]
        {
            new FormField("code", "Subject Code", FormFieldType.Text, true, 20),
            new FormField("title", "Subject Title", FormFieldType.Text, true, 150),
            new FormField("units", "Units", FormFieldType.Number, true,
                Minimum: 0.5m, Maximum: 12m, DecimalPlaces: 1),
            new FormField("lectureHours", "Lecture Hours", FormFieldType.Number, true,
                Minimum: 0m, Maximum: 20m, DecimalPlaces: 1),
            new FormField("labHours", "Lab Hours", FormFieldType.Number, true,
                Minimum: 0m, Maximum: 20m, DecimalPlaces: 1),
            new FormField("program", "Program", FormFieldType.Combo, false,
                Choices: new[] { new FormChoice(0, "— None / General —") }
                    .Concat(programs.Select(program =>
                        new FormChoice(program.ProgramId, program.ProgramCode)))
                    .ToList()),
            new FormField("yearLevel", "Year Level", FormFieldType.Combo, true,
                Choices: yearLevels.Select(level =>
                    new FormChoice(level.Id, level.Name)).ToList()),
            new FormField("semester", "Semester", FormFieldType.Combo, true,
                Choices: semesters.Select(semester =>
                    new FormChoice(semester.Id, semester.Name)).ToList()),
            new FormField("active", "Active", FormFieldType.CheckBox)
        };

        var values = new Dictionary<string, object?>
        {
            ["code"] = subject?.SubjectCode ?? string.Empty,
            ["title"] = subject?.SubjectTitle ?? string.Empty,
            ["units"] = subject?.Units ?? 3m,
            ["lectureHours"] = subject?.LectureHours ?? 0m,
            ["labHours"] = subject?.LabHours ?? 0m,
            ["program"] = subject?.ProgramId ?? 0,
            ["yearLevel"] = subject?.YearLevelId ?? (yearLevels.Count > 0 ? yearLevels[0].Id : 0),
            ["semester"] = subject?.SemesterId ?? (semesters.Count > 0 ? semesters[0].Id : 0),
            ["active"] = subject?.IsActive ?? true
        };

        using var form = new RecordEditForm(
            subject is null ? "Add Subject" : "Edit Subject",
            subject is null ? "Create a subject" : "Update the subject",
            fields,
            values,
            async result =>
            {
                var programId = Convert.ToInt32(result["program"]);
                var units = Convert.ToDecimal(result["units"]);

                if (units <= 0)
                    return "Units must be greater than zero.";

                try
                {
                    await Database.UpsertSubjectAsync(
                        subject?.SubjectId,
                        result["code"]?.ToString() ?? string.Empty,
                        result["title"]?.ToString() ?? string.Empty,
                        units,
                        Convert.ToDecimal(result["lectureHours"]),
                        Convert.ToDecimal(result["labHours"]),
                        programId == 0 ? null : programId,
                        Convert.ToInt32(result["yearLevel"]),
                        Convert.ToInt32(result["semester"]),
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
                    return "Unable to save the subject. Please try again.";
                }
            },
            subject is null ? "Create" : "Save");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await ReloadAsync();
    }
}
