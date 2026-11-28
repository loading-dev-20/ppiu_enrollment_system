namespace PPIU_Enrollment_System.Data;

public sealed record UserAccount(
    int UserId,
    string Username,
    string PasswordHash,
    string FullName,
    string? Email,
    string Role,
    bool IsActive,
    int? StudentId,
    int? InstructorId,
    string? StudentNo,
    string? StudentName,
    string? EmployeeNo,
    string? InstructorName);
