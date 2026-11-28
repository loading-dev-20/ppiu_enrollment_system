using Microsoft.Data.SqlClient;
using PPIU_Enrollment_System.Data;

namespace PPIU_Enrollment_System;

internal sealed class SectionsView : CatalogView
{
    private readonly UserAccount currentUser;
    private IReadOnlyList<SubjectRecord> subjects = Array.Empty<SubjectRecord>();
    private IReadOnlyList<AcademicTermOption> terms = Array.Empty<AcademicTermOption>();
    private IReadOnlyList<InstructorRecord> instructors = Array.Empty<InstructorRecord>();

    public SectionsView(UserAccount currentUser)
    {
        this.currentUser = currentUser;

        Name = "sectionsPage";
        Configure(
            "Sections",
            "Manage class sections and schedules.",
            "Add Section",
            "Edit",
            "Schedules",
            "Search section code, subject, or instructor...");
        SetEmptyText("No sections found.");

        Grid.Columns.AddRange(
            CreateColumn("Section", "colSection", 12, 100),
            CreateColumn("Subject", "colSubject", 28, 220),
            CreateColumn("Term", "colTerm", 24, 210),
            CreateColumn("Instructor", "colInstructor", 18, 160),
            CreateColumn("Capacity", "colCapacity", 8, 80),
            CreateColumn("Enrolled", "colEnrolled", 8, 80),
            CreateColumn("Status", "colStatus", 8, 85));

        AddRequested += async (_, _) => await ShowEditorAsync(null);
        Action1Requested += async (_, _) =>
        {
            if (SelectedItem is SectionOption section)
                await ShowEditorAsync(section);
        };
        Action2Requested += (_, _) =>
        {
            if (SelectedItem is not SectionOption section)
                return;

            using var form = new SectionSchedulesForm(currentUser, section);
            form.ShowDialog(FindForm());
        };
        DeleteRequested += async (_, _) =>
        {
            if (SelectedItem is SectionOption section)
                await DeleteSectionAsync(section);
        };

        if (currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            EnableDeleteAction();
    }

    private async Task DeleteSectionAsync(SectionOption section)
    {
        if (MessageBox.Show(
                FindForm(),
                $"Permanently delete section {section.SectionCode}? Its schedules will also be deleted.",
                "Delete Section",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await Database.DeleteSectionAsync(section.SectionId, currentUser.UserId);
            await ReloadAsync();
            SetStatus($"Section {section.SectionCode} deleted.", false);
        }
        catch (SqlException ex)
        {
            SetStatus(ex.Message, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            SetStatus("Unable to delete the section. Please try again.", true);
        }
    }

    protected override async Task LoadDataAsync()
    {
        await EnsureLookupsAsync();

        var sections = await Database.GetSectionsAsync(
            termId: null,
            includeInactive: true);

        var search = SearchText;
        var filtered = string.IsNullOrWhiteSpace(search)
            ? sections.ToList()
            : sections.Where(section =>
                section.SectionCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                section.SubjectCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                section.SubjectTitle.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (section.InstructorName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                section.SemesterName.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var rows = filtered.Select(section => new CatalogRow(
            new[]
            {
                section.SectionCode,
                $"{section.SubjectCode} - {section.SubjectTitle}",
                $"{section.SchoolYear} - {section.SemesterName}",
                section.InstructorName ?? "—",
                section.Capacity.ToString(),
                section.EnrolledCount.ToString(),
                section.IsActive ? "Active" : "Inactive"
            },
            section));

        SetRows(rows, $"{filtered.Count:N0} sections");
    }

    private async Task EnsureLookupsAsync()
    {
        if (subjects.Count > 0 && terms.Count > 0 && instructors.Count > 0)
            return;

        var subjectsTask = Database.GetSubjectsAsync(includeInactive: true);
        var termsTask = Database.GetAcademicTermsAsync(includeInactive: true);
        var instructorsTask = Database.GetInstructorsAsync(includeInactive: true);
        await Task.WhenAll(new Task[] { subjectsTask, termsTask, instructorsTask });

        subjects = await subjectsTask;
        terms = await termsTask;
        instructors = await instructorsTask;
    }

    private async Task ShowEditorAsync(SectionOption? section)
    {
        await EnsureLookupsAsync();

        var fields = new[]
        {
            new FormField("code", "Section Code", FormFieldType.Text, true, 30),
            new FormField("subject", "Subject", FormFieldType.Combo, true,
                Choices: subjects.Select(subject =>
                    new FormChoice(subject.SubjectId, $"{subject.SubjectCode} - {subject.SubjectTitle}")).ToList()),
            new FormField("term", "Term", FormFieldType.Combo, true,
                Choices: terms.Select(term =>
                    new FormChoice(term.TermId, term.TermName)).ToList()),
            new FormField("instructor", "Instructor", FormFieldType.Combo, false,
                Choices: new[] { new FormChoice(0, "— Unassigned —") }
                    .Concat(instructors.Select(instructor =>
                        new FormChoice(instructor.InstructorId, instructor.FullName)))
                    .ToList()),
            new FormField("capacity", "Capacity", FormFieldType.Number, true,
                Minimum: 1m, Maximum: 500m),
            new FormField("active", "Active", FormFieldType.CheckBox)
        };

        var values = new Dictionary<string, object?>
        {
            ["code"] = section?.SectionCode ?? string.Empty,
            ["subject"] = section?.SubjectId ?? (subjects.Count > 0 ? subjects[0].SubjectId : 0),
            ["term"] = section?.TermId ?? (terms.Count > 0 ? terms[0].TermId : 0),
            ["instructor"] = section?.InstructorId ?? 0,
            ["capacity"] = section?.Capacity ?? 40,
            ["active"] = section?.IsActive ?? true
        };

        using var form = new RecordEditForm(
            section is null ? "Add Section" : "Edit Section",
            section is null ? "Create a class section" : "Update the class section",
            fields,
            values,
            async result =>
            {
                var instructorId = Convert.ToInt32(result["instructor"]);

                try
                {
                    await Database.UpsertSectionAsync(
                        section?.SectionId,
                        result["code"]?.ToString() ?? string.Empty,
                        Convert.ToInt32(result["subject"]),
                        Convert.ToInt32(result["term"]),
                        instructorId == 0 ? null : instructorId,
                        Convert.ToInt32(result["capacity"]),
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
                    return "Unable to save the section. Please try again.";
                }
            },
            section is null ? "Create" : "Save");

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await ReloadAsync();
    }
}
