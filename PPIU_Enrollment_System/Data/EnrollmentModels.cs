namespace PPIU_Enrollment_System.Data;

internal sealed record EnrollmentListPage(
    IReadOnlyList<EnrollmentListItem> Enrollments,
    int TotalCount);

internal sealed record EnrollmentListItem(
    int EnrollmentId,
    int StudentId,
    string StudentNo,
    string StudentName,
    int ProgramId,
    string ProgramCode,
    string ProgramName,
    int TermId,
    string SchoolYear,
    string SemesterName,
    string TermName,
    DateTime EnrollmentDate,
    int EnrollmentStatusId,
    string StatusName,
    decimal TotalUnits,
    int TotalCount);

internal sealed record EnrollmentHeader(
    int EnrollmentId,
    int StudentId,
    string StudentNo,
    string StudentName,
    int ProgramId,
    string ProgramCode,
    string ProgramName,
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

internal sealed record EnrollmentSubjectItem(
    int EnrollmentSubjectId,
    int SectionId,
    string SectionCode,
    int SubjectId,
    string SubjectCode,
    string SubjectTitle,
    decimal Units,
    int? InstructorId,
    string? EmployeeNo,
    string? InstructorName,
    string Status,
    decimal? Grade,
    string? Remarks,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

internal sealed record EnrollmentDetails(
    EnrollmentHeader Header,
    IReadOnlyList<EnrollmentSubjectItem> Subjects);

internal sealed record AcademicTermOption(
    int TermId,
    string SchoolYear,
    int SemesterId,
    string SemesterName,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive,
    string TermName)
{
    public override string ToString() => TermName;
}

internal sealed record SectionOption(
    int SectionId,
    string SectionCode,
    int SubjectId,
    string SubjectCode,
    string SubjectTitle,
    decimal Units,
    int TermId,
    string SchoolYear,
    string SemesterName,
    int? InstructorId,
    string? EmployeeNo,
    string? InstructorName,
    int Capacity,
    int EnrolledCount,
    bool IsActive)
{
    public override string ToString() => $"{SectionCode} - {SubjectCode}";
}

internal sealed record ClassRosterItem(
    int StudentId,
    string StudentNo,
    string StudentName,
    string ProgramCode,
    string YearLevelName,
    string Status,
    decimal? Grade);
