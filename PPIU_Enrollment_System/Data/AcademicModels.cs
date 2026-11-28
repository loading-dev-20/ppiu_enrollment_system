namespace PPIU_Enrollment_System.Data;

internal sealed record InstructorRecord(
    int InstructorId,
    string EmployeeNo,
    string FirstName,
    string? MiddleName,
    string LastName,
    string FullName,
    string? Email,
    string? ContactNo,
    string? Department,
    bool IsActive,
    DateTime CreatedAt);

internal sealed record SubjectRecord(
    int SubjectId,
    string SubjectCode,
    string SubjectTitle,
    decimal Units,
    decimal LectureHours,
    decimal LabHours,
    int? ProgramId,
    string? ProgramCode,
    string? ProgramName,
    int YearLevelId,
    string YearLevelName,
    int SemesterId,
    string SemesterName,
    bool IsActive,
    DateTime CreatedAt);

internal sealed record SectionScheduleRecord(
    int ScheduleId,
    int SectionId,
    int DayOfWeek,
    string DayName,
    TimeSpan StartTime,
    TimeSpan EndTime,
    string? Room);

internal sealed record AppSettingsRecord(
    string InstitutionName,
    string? InstitutionAddress,
    string? ContactEmail,
    string? ContactPhone,
    int DefaultPageSize,
    string Theme);

internal sealed record UserListRecord(
    int UserId,
    string Username,
    string FullName,
    string? Email,
    string Role,
    bool IsActive,
    int? StudentId,
    string? StudentNo,
    string? StudentName,
    int? InstructorId,
    string? EmployeeNo,
    string? InstructorName,
    DateTime CreatedAt,
    DateTime? LastLoginDate);
