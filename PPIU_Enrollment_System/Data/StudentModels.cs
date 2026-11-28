namespace PPIU_Enrollment_System.Data;

internal sealed record StudentListPage(
    IReadOnlyList<StudentListItem> Students,
    int TotalCount);

internal sealed record StudentListItem(
    int StudentId,
    string StudentNo,
    string? StudentIdNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string FullName,
    string Sex,
    string? Email,
    string? ContactNo,
    int ProgramId,
    string ProgramCode,
    string ProgramName,
    int YearLevelId,
    string YearLevelName,
    int StudentStatusId,
    string StatusName,
    DateTime DateAdmitted,
    int TotalCount);

internal sealed record StudentDetails(
    int StudentId,
    string StudentNo,
    string? StudentIdNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string FullName,
    string Sex,
    DateTime? BirthDate,
    string? Address,
    string? ContactNo,
    string? Email,
    int ProgramId,
    string ProgramCode,
    string ProgramName,
    int YearLevelId,
    string YearLevelName,
    int StudentStatusId,
    string StatusName,
    DateTime DateAdmitted,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

internal sealed record StudentEnrollment(
    int EnrollmentId,
    int StudentId,
    int TermId,
    string SchoolYear,
    string SemesterName,
    string TermName,
    DateTime EnrollmentDate,
    int EnrollmentStatusId,
    string StatusName,
    decimal TotalUnits,
    string? Remarks,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

internal sealed record ProgramLookup(
    int ProgramId,
    string ProgramCode,
    string ProgramName,
    string? Department,
    int YearsToComplete,
    bool IsActive)
{
    public override string ToString() => $"{ProgramCode} - {ProgramName}";
}

internal sealed record LookupOption(int Id, string Name)
{
    public override string ToString() => Name;
}

internal sealed record StudentLookups(
    IReadOnlyList<LookupOption> YearLevels,
    IReadOnlyList<LookupOption> Statuses);

internal sealed record StudentCreateResult(
    int StudentId,
    string StudentNo,
    string Result);
