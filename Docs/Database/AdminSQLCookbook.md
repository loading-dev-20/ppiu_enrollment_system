# PPIU Enrollment System — Admin SQL Cookbook

**Database:** `PPIUEnrollmentDB`
**Server:** `(localdb)\MSSQLLocalDB`
**Authentication:** Windows Authentication
**Last updated:** 2026-11-28

Use this file when you need to add, edit, deactivate, or clean up data without opening the WinForms application.

> **Important**
> - Prefer the stored procedures below. They validate data and write `dbo.ActionLog` entries.
> - The application's Admin **Delete** buttons call the new delete procedures in section **4.1**.
> - Direct `DELETE` statements do not create audit entries. Use them only for cleanup or when no procedure exists.
> - Back up the database before destructive changes.
> - Run **one section at a time** in SQL Server Management Studio or `sqlcmd`.
> - Replace values in `<ANGLE_BRACKETS>` and review the `SELECT` results before committing deletes.

---

## 1. Connect and prepare

### SQL Server Management Studio

Connect to:

```text
Server: (localdb)\MSSQLLocalDB
Authentication: Windows Authentication
Database: PPIUEnrollmentDB
```

Open a new query window and start with:

```sql
USE [PPIUEnrollmentDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET NOCOUNT ON;
GO
```

These `SET` options are required for the filtered indexes on `Students.StudentIdNumber` and `AcademicTerms.IsActive`.

### sqlcmd

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d PPIUEnrollmentDB -E -b -i "C:\path\to\script.sql"
```

Or run a single command:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d PPIUEnrollmentDB -E -Q "SELECT TOP 20 * FROM dbo.Students;"
```

### Backup first

```sql
BACKUP DATABASE [PPIUEnrollmentDB]
TO DISK = N'C:\Backups\PPIUEnrollmentDB_20261128.bak'
WITH INIT, COMPRESSION;
```

### Get the admin actor ID

Most write procedures expect the current administrator's `UserID`:

```sql
DECLARE @AdminID INT =
(
    SELECT UserID
    FROM dbo.Users
    WHERE Username = N'admin'
      AND Role = N'Admin'
      AND IsActive = 1
);

SELECT @AdminID AS AdminUserID;
```

Use `@AdminID` for `@ActorUserID`.

---

## 2. Safe transaction template

Use this for deletes and multi-step changes:

```sql
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Change statements here.

    COMMIT TRANSACTION;
    PRINT 'Committed.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
```

For cleanup, replace `COMMIT TRANSACTION` with `ROLLBACK TRANSACTION` first and inspect the affected rows. Commit only after confirming.

---

## 3. Quick reference

| Entity | Add | Edit | Delete / deactivate |
|---|---|---|---|
| Program | `sp_UpsertProgram` | `sp_UpsertProgram` with ID | `sp_DeleteProgram`; deactivate if referenced |
| Academic Term | `sp_UpsertAcademicTerm` | `sp_UpsertAcademicTerm` with ID | `sp_DeleteAcademicTerm`; only if unused |
| Instructor | `sp_UpsertInstructor` | `sp_UpsertInstructor` with ID | `sp_DeleteInstructor`; deactivate if referenced |
| Subject | `sp_UpsertSubject` | `sp_UpsertSubject` with ID | `sp_DeleteSubject`; deactivate if referenced |
| Section | `sp_UpsertSection` | `sp_UpsertSection` with ID | `sp_DeleteSection`; only if no enrollment subjects |
| Section Schedule | `sp_AddSectionSchedule` | Delete + re-add | `sp_DeleteSectionSchedule` |
| Student | `sp_CreateStudent` | `sp_UpdateStudent` | `sp_DeleteStudent`; status change preferred |
| User | `sp_UpsertUser` | `sp_UpsertUser` | `sp_DeleteUser`; deactivate if referenced |
| Enrollment | `sp_CreateEnrollment` | Status/subject procedures | `sp_DeleteEnrollment` |
| Enrollment Subject | `sp_AddEnrollmentSubject` | `sp_SetEnrollmentSubjectGrade` | `sp_RemoveEnrollmentSubject` (soft) or `sp_DeleteEnrollmentSubject` |
| Settings | Defaults already exist | `sp_UpdateAppSettings` | No delete |
| Audit Log | System writes it | Avoid editing | Delete old test rows only with care |

### 4.1 Admin-only delete procedures

These are the procedures used by the application's Admin **Delete** actions. They reject the operation when dependent records exist and write a `DELETE` audit entry.

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');

-- Program
EXEC dbo.sp_DeleteProgram @ProgramID = <PROGRAM_ID>, @ActorUserID = @AdminID;

-- Academic term
EXEC dbo.sp_DeleteAcademicTerm @TermID = <TERM_ID>, @ActorUserID = @AdminID;

-- Instructor
EXEC dbo.sp_DeleteInstructor @InstructorID = <INSTRUCTOR_ID>, @ActorUserID = @AdminID;

-- Subject
EXEC dbo.sp_DeleteSubject @SubjectID = <SUBJECT_ID>, @ActorUserID = @AdminID;

-- Section
EXEC dbo.sp_DeleteSection @SectionID = <SECTION_ID>, @ActorUserID = @AdminID;

-- Student
EXEC dbo.sp_DeleteStudent @StudentID = <STUDENT_ID>, @ActorUserID = @AdminID;

-- User
EXEC dbo.sp_DeleteUser @UserID = <USER_ID>, @ActorUserID = @AdminID;

-- Enrollment
EXEC dbo.sp_DeleteEnrollment @EnrollmentID = <ENROLLMENT_ID>, @ActorUserID = @AdminID;

-- One enrollment subject
EXEC dbo.sp_DeleteEnrollmentSubject
    @EnrollmentSubjectID = <ENROLLMENT_SUBJECT_ID>,
    @ActorUserID = @AdminID;
```

The procedures block deletion when referenced:

- Program: students or subjects
- Academic term: sections or enrollments
- Instructor: sections or users
- Subject: sections
- Section: enrollment subjects
- Student: enrollments or user accounts
- User: enrollments created by the user; you also cannot delete your own account or the last active Admin
- Enrollment: cascades enrollment subjects
- Enrollment subject: recalculates the parent enrollment's units

The direct delete examples later in this file are fallback cleanup commands. Prefer section 4.1 for normal Admin deletion.

---

## 4. Find IDs before changing data

```sql
-- Programs
SELECT ProgramID, ProgramCode, ProgramName, IsActive
FROM dbo.Programs
ORDER BY ProgramCode;

-- Academic terms
SELECT TermID, SchoolYear, SemesterID, IsActive
FROM dbo.AcademicTerms
ORDER BY TermID;

-- Semesters and year levels
SELECT SemesterID, SemesterName FROM dbo.Semesters ORDER BY SortOrder;
SELECT YearLevelID, YearLevelName FROM dbo.YearLevels ORDER BY SortOrder;
SELECT StudentStatusID, StatusName FROM dbo.StudentStatuses ORDER BY SortOrder;
SELECT EnrollmentStatusID, StatusName FROM dbo.EnrollmentStatuses ORDER BY SortOrder;

-- Instructors
SELECT InstructorID, EmployeeNo, FirstName, LastName, IsActive
FROM dbo.Instructors
ORDER BY LastName, FirstName;

-- Subjects
SELECT SubjectID, SubjectCode, SubjectTitle, ProgramID, YearLevelID, SemesterID, IsActive
FROM dbo.Subjects
ORDER BY SubjectCode;

-- Sections
SELECT sec.SectionID, sec.SectionCode, sec.TermID, sec.SubjectID,
       sec.InstructorID, sec.Capacity, sec.IsActive
FROM dbo.Sections sec
ORDER BY sec.SectionCode;

-- Students
SELECT StudentID, StudentNo, StudentIdNumber, FirstName, LastName,
       ProgramID, YearLevelID, StudentStatusID
FROM dbo.Students
ORDER BY StudentNo;

-- Enrollments
SELECT e.EnrollmentID, e.StudentID, e.TermID, e.EnrollmentStatusID,
       e.TotalUnits, e.CreatedByUserID
FROM dbo.Enrollments e
ORDER BY e.EnrollmentID;

-- Users
SELECT UserID, Username, FullName, Role, StudentID, InstructorID, IsActive
FROM dbo.Users
ORDER BY UserID;
```

---

## 5. Programs

### Add

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');

EXEC dbo.sp_UpsertProgram
    @ProgramID = NULL,
    @ProgramCode = N'BSIT',
    @ProgramName = N'Bachelor of Science in Information Technology',
    @Department = N'College of Information Technology',
    @YearsToComplete = 4,
    @IsActive = 1,
    @ActorUserID = @AdminID;

SELECT ProgramID, ProgramCode, ProgramName
FROM dbo.Programs
WHERE ProgramCode = N'BSIT';
```

### Edit

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @ProgramID INT = (SELECT ProgramID FROM dbo.Programs WHERE ProgramCode = N'BSIT');

EXEC dbo.sp_UpsertProgram
    @ProgramID = @ProgramID,
    @ProgramCode = N'BSIT',
    @ProgramName = N'Bachelor of Science in Information Technology',
    @Department = N'College of Information Technology',
    @YearsToComplete = 4,
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

### Deactivate instead of delete

```sql
UPDATE dbo.Programs
SET IsActive = 0
WHERE ProgramID = <PROGRAM_ID>;
```

### Delete only if unused

```sql
DECLARE @ProgramID INT = <PROGRAM_ID>;

SELECT
    (SELECT COUNT(*) FROM dbo.Students WHERE ProgramID = @ProgramID) AS Students,
    (SELECT COUNT(*) FROM dbo.Subjects WHERE ProgramID = @ProgramID) AS Subjects;

-- Only if both counts are zero:
DELETE FROM dbo.Programs
WHERE ProgramID = @ProgramID;
```

---

## 6. Academic Terms

Only one term may have `IsActive = 1`.

### Add

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @SemesterID INT = (SELECT SemesterID FROM dbo.Semesters WHERE SemesterName = N'First Semester');

EXEC dbo.sp_UpsertAcademicTerm
    @TermID = NULL,
    @SchoolYear = N'2026-2027',
    @SemesterID = @SemesterID,
    @StartDate = '2026-08-01',
    @EndDate = '2027-01-31',
    @IsActive = 0,
    @ActorUserID = @AdminID;

SELECT TermID, SchoolYear, SemesterID, IsActive
FROM dbo.AcademicTerms
WHERE SchoolYear = N'2026-2027';
```

### Edit

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @TermID INT = <TERM_ID>;
DECLARE @SemesterID INT = <SEMESTER_ID>;

EXEC dbo.sp_UpsertAcademicTerm
    @TermID = @TermID,
    @SchoolYear = N'2026-2027',
    @SemesterID = @SemesterID,
    @StartDate = '2026-08-01',
    @EndDate = '2027-01-31',
    @IsActive = 0,
    @ActorUserID = @AdminID;
```

### Make a term active

```sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;

UPDATE dbo.AcademicTerms SET IsActive = 0 WHERE IsActive = 1;
UPDATE dbo.AcademicTerms SET IsActive = 1 WHERE TermID = <TERM_ID>;

COMMIT TRANSACTION;
```

### Delete only if unused

```sql
DECLARE @TermID INT = <TERM_ID>;

SELECT
    (SELECT COUNT(*) FROM dbo.Sections WHERE TermID = @TermID) AS Sections,
    (SELECT COUNT(*) FROM dbo.Enrollments WHERE TermID = @TermID) AS Enrollments;

-- Only if both are zero:
DELETE FROM dbo.AcademicTerms WHERE TermID = @TermID;
```

---

## 7. Instructors

### Add

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');

EXEC dbo.sp_UpsertInstructor
    @InstructorID = NULL,
    @EmployeeNo = N'EMP-001',
    @FirstName = N'Maria',
    @MiddleName = NULL,
    @LastName = N'Santos',
    @Email = N'maria.santos@ppiu.edu',
    @ContactNo = N'0123456789',
    @Department = N'College of Information Technology',
    @IsActive = 1,
    @ActorUserID = @AdminID;

SELECT InstructorID, EmployeeNo, FirstName, LastName
FROM dbo.Instructors
WHERE EmployeeNo = N'EMP-001';
```

### Edit

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @InstructorID INT = <INSTRUCTOR_ID>;

EXEC dbo.sp_UpsertInstructor
    @InstructorID = @InstructorID,
    @EmployeeNo = N'EMP-001',
    @FirstName = N'Maria',
    @MiddleName = NULL,
    @LastName = N'Santos',
    @Email = N'maria.santos@ppiu.edu',
    @ContactNo = N'0123456789',
    @Department = N'College of Information Technology',
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

### Deactivate

```sql
UPDATE dbo.Instructors
SET IsActive = 0
WHERE InstructorID = <INSTRUCTOR_ID>;
```

### Delete only if unused

```sql
DECLARE @InstructorID INT = <INSTRUCTOR_ID>;

SELECT
    (SELECT COUNT(*) FROM dbo.Sections WHERE InstructorID = @InstructorID) AS Sections,
    (SELECT COUNT(*) FROM dbo.Users WHERE InstructorID = @InstructorID) AS Users;

-- Only if both are zero:
DELETE FROM dbo.Instructors WHERE InstructorID = @InstructorID;
```

If sections reference the instructor and you still need to remove the instructor, first reassign those sections:

```sql
UPDATE dbo.Sections
SET InstructorID = NULL
WHERE InstructorID = <INSTRUCTOR_ID>;
```

---

## 8. Subjects

### Add

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @ProgramID INT = (SELECT ProgramID FROM dbo.Programs WHERE ProgramCode = N'BSIT');
DECLARE @YearLevelID INT = (SELECT YearLevelID FROM dbo.YearLevels WHERE YearLevelName = N'1st Year');
DECLARE @SemesterID INT = (SELECT SemesterID FROM dbo.Semesters WHERE SemesterName = N'First Semester');

EXEC dbo.sp_UpsertSubject
    @SubjectID = NULL,
    @SubjectCode = N'IT102',
    @SubjectTitle = N'Computer Programming 2',
    @Units = 3.0,
    @LectureHours = 2.0,
    @LabHours = 1.0,
    @ProgramID = @ProgramID,
    @YearLevelID = @YearLevelID,
    @SemesterID = @SemesterID,
    @IsActive = 1,
    @ActorUserID = @AdminID;

SELECT SubjectID, SubjectCode, SubjectTitle
FROM dbo.Subjects
WHERE SubjectCode = N'IT102';
```

### Edit

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @SubjectID INT = <SUBJECT_ID>;
DECLARE @ProgramID INT = <PROGRAM_ID>;
DECLARE @YearLevelID INT = <YEAR_LEVEL_ID>;
DECLARE @SemesterID INT = <SEMESTER_ID>;

EXEC dbo.sp_UpsertSubject
    @SubjectID = @SubjectID,
    @SubjectCode = N'IT102',
    @SubjectTitle = N'Computer Programming 2',
    @Units = 3.0,
    @LectureHours = 2.0,
    @LabHours = 1.0,
    @ProgramID = @ProgramID,
    @YearLevelID = @YearLevelID,
    @SemesterID = @SemesterID,
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

### Deactivate

```sql
UPDATE dbo.Subjects
SET IsActive = 0
WHERE SubjectID = <SUBJECT_ID>;
```

### Delete only if unused

```sql
DECLARE @SubjectID INT = <SUBJECT_ID>;

SELECT COUNT(*) AS Sections
FROM dbo.Sections
WHERE SubjectID = @SubjectID;

-- Only if Sections = 0:
DELETE FROM dbo.Subjects WHERE SubjectID = @SubjectID;
```

---

## 9. Sections

### Add

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @SubjectID INT = (SELECT SubjectID FROM dbo.Subjects WHERE SubjectCode = N'IT102');
DECLARE @TermID INT = (SELECT TermID FROM dbo.AcademicTerms WHERE IsActive = 1);
DECLARE @InstructorID INT = (SELECT InstructorID FROM dbo.Instructors WHERE EmployeeNo = N'EMP-001');

EXEC dbo.sp_UpsertSection
    @SectionID = NULL,
    @SectionCode = N'IT102-A',
    @SubjectID = @SubjectID,
    @TermID = @TermID,
    @InstructorID = @InstructorID,
    @Capacity = 40,
    @IsActive = 1,
    @ActorUserID = @AdminID;

SELECT SectionID, SectionCode, SubjectID, TermID
FROM dbo.Sections
WHERE SectionCode = N'IT102-A';
```

### Edit

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @SectionID INT = <SECTION_ID>;
DECLARE @SubjectID INT = <SUBJECT_ID>;
DECLARE @TermID INT = <TERM_ID>;
DECLARE @InstructorID INT = <INSTRUCTOR_ID_OR_NULL>;

EXEC dbo.sp_UpsertSection
    @SectionID = @SectionID,
    @SectionCode = N'IT102-A',
    @SubjectID = @SubjectID,
    @TermID = @TermID,
    @InstructorID = @InstructorID,
    @Capacity = 40,
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

### Deactivate

```sql
UPDATE dbo.Sections
SET IsActive = 0
WHERE SectionID = <SECTION_ID>;
```

### Delete only if unused

`SectionSchedules` are deleted automatically when the section is deleted, but `EnrollmentSubjects` block deletion.

```sql
DECLARE @SectionID INT = <SECTION_ID>;

SELECT COUNT(*) AS EnrollmentSubjects
FROM dbo.EnrollmentSubjects
WHERE SectionID = @SectionID;

-- Only if EnrollmentSubjects = 0:
DELETE FROM dbo.Sections WHERE SectionID = @SectionID;
```

---

## 10. Section Schedules

`DayOfWeek`: 1 = Monday, 2 = Tuesday, … 7 = Sunday.

### Add

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @SectionID INT = <SECTION_ID>;

EXEC dbo.sp_AddSectionSchedule
    @SectionID = @SectionID,
    @DayOfWeek = 1,
    @StartTime = '08:00',
    @EndTime = '09:30',
    @Room = N'Room 202',
    @ActorUserID = @AdminID;

SELECT ScheduleID, SectionID, DayOfWeek, StartTime, EndTime, Room
FROM dbo.SectionSchedules
WHERE SectionID = @SectionID;
```

### Edit

There is no update procedure. Delete the old slot and add the corrected one:

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @ScheduleID INT = <SCHEDULE_ID>;
DECLARE @SectionID INT = <SECTION_ID>;

EXEC dbo.sp_DeleteSectionSchedule
    @ScheduleID = @ScheduleID,
    @ActorUserID = @AdminID;

EXEC dbo.sp_AddSectionSchedule
    @SectionID = @SectionID,
    @DayOfWeek = 1,
    @StartTime = '09:00',
    @EndTime = '10:30',
    @Room = N'Room 202',
    @ActorUserID = @AdminID;
```

### Delete

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @ScheduleID INT = <SCHEDULE_ID>;

EXEC dbo.sp_DeleteSectionSchedule
    @ScheduleID = @ScheduleID,
    @ActorUserID = @AdminID;
```

---

## 11. Students

### Add

`StudentNo` is generated automatically as `STU-YYYY-####` when left blank. `StudentIdNumber` is optional and must be unique when supplied.

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @ProgramID INT = (SELECT ProgramID FROM dbo.Programs WHERE ProgramCode = N'BSIT');
DECLARE @YearLevelID INT = (SELECT YearLevelID FROM dbo.YearLevels WHERE YearLevelName = N'1st Year');
DECLARE @ActiveStatusID INT = (SELECT StudentStatusID FROM dbo.StudentStatuses WHERE StatusName = N'Active');

EXEC dbo.sp_CreateStudent
    @StudentNo = NULL,
    @StudentIdNumber = N'MIS2025230046',
    @FirstName = N'New',
    @MiddleName = N'Student',
    @LastName = N'Name',
    @Sex = N'M',
    @BirthDate = '2007-01-15',
    @Address = N'Phnom Penh',
    @ContactNo = N'0123456789',
    @Email = N'new.student@example.com',
    @ProgramID = @ProgramID,
    @YearLevelID = @YearLevelID,
    @StudentStatusID = @ActiveStatusID,
    @DateAdmitted = '2026-08-01',
    @ActorUserID = @AdminID;

SELECT StudentID, StudentNo, StudentIdNumber, FirstName, LastName
FROM dbo.Students
WHERE Email = N'new.student@example.com';
```

### Edit

`sp_UpdateStudent` requires the complete record. For an Admin, passing `@StudentIdNumber = NULL` clears the Student ID. To preserve it, pass the current value.

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @StudentID INT = <STUDENT_ID>;
DECLARE @ProgramID INT = <PROGRAM_ID>;
DECLARE @YearLevelID INT = <YEAR_LEVEL_ID>;
DECLARE @StatusID INT = <STUDENT_STATUS_ID>;
DECLARE @CurrentStudentIdNumber NVARCHAR(30) =
    (SELECT StudentIdNumber FROM dbo.Students WHERE StudentID = @StudentID);

EXEC dbo.sp_UpdateStudent
    @StudentID = @StudentID,
    @StudentIdNumber = @CurrentStudentIdNumber,
    @FirstName = N'New',
    @MiddleName = N'Student',
    @LastName = N'Name',
    @Sex = N'M',
    @BirthDate = '2007-01-15',
    @Address = N'Phnom Penh',
    @ContactNo = N'0123456789',
    @Email = N'new.student@example.com',
    @ProgramID = @ProgramID,
    @YearLevelID = @YearLevelID,
    @StudentStatusID = @StatusID,
    @DateAdmitted = '2026-08-01',
    @ActorUserID = @AdminID;
```

### Change status

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @StudentID INT = <STUDENT_ID>;
DECLARE @StatusID INT = (SELECT StudentStatusID FROM dbo.StudentStatuses WHERE StatusName = N'Inactive');

EXEC dbo.sp_SetStudentStatus
    @StudentID = @StudentID,
    @StudentStatusID = @StatusID,
    @ActorUserID = @AdminID;
```

### Delete only if unused

```sql
DECLARE @StudentID INT = <STUDENT_ID>;

SELECT
    (SELECT COUNT(*) FROM dbo.Enrollments WHERE StudentID = @StudentID) AS Enrollments,
    (SELECT COUNT(*) FROM dbo.Users WHERE StudentID = @StudentID) AS UserAccounts;

-- Only if both are zero:
DELETE FROM dbo.Students WHERE StudentID = @StudentID;
```

Prefer setting the status to `Inactive` or `Dropped` instead of deleting.

---

## 12. Users

User passwords are PBKDF2 strings in the format `v1$iterations$salt$hash`.

### Generate a password hash without the application

Run this in PowerShell:

```powershell
$password = 'NewPassword@123'
$salt = [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes(16)
$kdf = New-Object System.Security.Cryptography.Rfc2898DeriveBytes(
    $password,
    $salt,
    100000,
    [System.Security.Cryptography.HashAlgorithmName]::SHA256)
$hash = $kdf.GetBytes(32)
'v1$100000${0}${1}' -f `
    [Convert]::ToBase64String($salt), `
    [Convert]::ToBase64String($hash)
```

Copy the generated `v1$...` value into `@Hash`.

### Add

Admin and Registrar accounts have no student/instructor link.

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @Hash NVARCHAR(255) = N'<PASTE_GENERATED_HASH>';

EXEC dbo.sp_UpsertUser
    @UserID = NULL,
    @Username = N'newregistrar',
    @PasswordHash = @Hash,
    @FullName = N'New Registrar',
    @Email = N'newregistrar@ppiu.edu',
    @Role = N'Registrar',
    @StudentID = NULL,
    @InstructorID = NULL,
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

Instructor account:

```sql
DECLARE @InstructorID INT =
    (SELECT InstructorID FROM dbo.Instructors WHERE EmployeeNo = N'EMP-001');

EXEC dbo.sp_UpsertUser
    @UserID = NULL,
    @Username = N'instructor.one',
    @PasswordHash = N'<PASTE_GENERATED_HASH>',
    @FullName = N'Maria Santos',
    @Email = N'maria.santos@ppiu.edu',
    @Role = N'Instructor',
    @StudentID = NULL,
    @InstructorID = @InstructorID,
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

Student account:

```sql
DECLARE @StudentID INT =
    (SELECT StudentID FROM dbo.Students WHERE StudentNo = N'STU-2026-0001');

EXEC dbo.sp_UpsertUser
    @UserID = NULL,
    @Username = N'student.one',
    @PasswordHash = N'<PASTE_GENERATED_HASH>',
    @FullName = N'Kimhong Pech',
    @Email = N'student.one@ppiu.edu',
    @Role = N'Student',
    @StudentID = @StudentID,
    @InstructorID = NULL,
    @IsActive = 1,
    @ActorUserID = @AdminID;
```

### Edit / deactivate

Pass `@PasswordHash = NULL` to keep the existing password.

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @UserID INT =
    (SELECT UserID FROM dbo.Users WHERE Username = N'newregistrar');

EXEC dbo.sp_UpsertUser
    @UserID = @UserID,
    @Username = N'newregistrar',
    @PasswordHash = NULL,
    @FullName = N'New Registrar',
    @Email = N'newregistrar@ppiu.edu',
    @Role = N'Registrar',
    @StudentID = NULL,
    @InstructorID = NULL,
    @IsActive = 0,
    @ActorUserID = @AdminID;
```

### Reset password

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @UserID INT = <USER_ID>;
DECLARE @Hash NVARCHAR(255) = N'<PASTE_GENERATED_HASH>';

EXEC dbo.sp_AdminResetPassword
    @UserID = @UserID,
    @NewPasswordHash = @Hash,
    @ActorUserID = @AdminID;
```

### Delete only if unused

`ActionLog.UserID` is set to `NULL` on user deletion, but enrollments created by the user must not reference the account.

```sql
DECLARE @UserID INT = <USER_ID>;

SELECT COUNT(*) AS CreatedEnrollments
FROM dbo.Enrollments
WHERE CreatedByUserID = @UserID;

-- Only if CreatedEnrollments = 0:
DELETE FROM dbo.Users WHERE UserID = @UserID;
```

Deactivate instead of deleting whenever possible.

---

## 13. Enrollments

### Create a pending enrollment

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @StudentID INT = (SELECT StudentID FROM dbo.Students WHERE StudentNo = N'STU-2026-0003');
DECLARE @TermID INT = (SELECT TermID FROM dbo.AcademicTerms WHERE IsActive = 1);

DECLARE @Created TABLE
(
    EnrollmentID INT,
    Status NVARCHAR(20),
    Result NVARCHAR(20)
);

INSERT INTO @Created
EXEC dbo.sp_CreateEnrollment
    @StudentID = @StudentID,
    @TermID = @TermID,
    @ActorUserID = @AdminID;

SELECT * FROM @Created;

DECLARE @EnrollmentID INT = (SELECT EnrollmentID FROM @Created);
SELECT @EnrollmentID AS NewEnrollmentID;
```

### Add a subject

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @EnrollmentID INT = <ENROLLMENT_ID>;
DECLARE @SectionID INT = (SELECT SectionID FROM dbo.Sections WHERE SectionCode = N'IT101-A');

DECLARE @Added TABLE
(
    EnrollmentSubjectID INT,
    Result NVARCHAR(20)
);

INSERT INTO @Added
EXEC dbo.sp_AddEnrollmentSubject
    @EnrollmentID = @EnrollmentID,
    @SectionID = @SectionID,
    @ActorUserID = @AdminID;

SELECT * FROM @Added;
```

### Drop a subject

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @EnrollmentSubjectID INT = <ENROLLMENT_SUBJECT_ID>;

EXEC dbo.sp_RemoveEnrollmentSubject
    @EnrollmentSubjectID = @EnrollmentSubjectID,
    @ActorUserID = @AdminID;
```

### Submit a pending enrollment

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @EnrollmentID INT = <ENROLLMENT_ID>;

EXEC dbo.sp_SubmitEnrollment
    @EnrollmentID = @EnrollmentID,
    @ActorUserID = @AdminID;
```

### Drop an enrollment

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @EnrollmentID INT = <ENROLLMENT_ID>;

EXEC dbo.sp_DropEnrollment
    @EnrollmentID = @EnrollmentID,
    @ActorUserID = @AdminID;
```

### Complete an enrollment

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @EnrollmentID INT = <ENROLLMENT_ID>;

EXEC dbo.sp_CompleteEnrollment
    @EnrollmentID = @EnrollmentID,
    @ActorUserID = @AdminID;
```

### Post a grade

The current procedure accepts a grade from 0 to 100.

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
DECLARE @EnrollmentSubjectID INT = <ENROLLMENT_SUBJECT_ID>;

EXEC dbo.sp_SetEnrollmentSubjectGrade
    @EnrollmentSubjectID = @EnrollmentSubjectID,
    @Grade = 88.50,
    @ActorUserID = @AdminID;
```

### Delete an enrollment for cleanup

This cascades to `EnrollmentSubjects`.

```sql
DECLARE @EnrollmentID INT = <ENROLLMENT_ID>;

BEGIN TRANSACTION;

DELETE FROM dbo.Enrollments
WHERE EnrollmentID = @EnrollmentID;

-- Inspect the affected rows, then COMMIT or ROLLBACK.
-- COMMIT TRANSACTION;
ROLLBACK TRANSACTION;
```

### Delete one enrollment subject for cleanup

```sql
DECLARE @EnrollmentSubjectID INT = <ENROLLMENT_SUBJECT_ID>;
DECLARE @EnrollmentID INT =
    (SELECT EnrollmentID FROM dbo.EnrollmentSubjects
     WHERE EnrollmentSubjectID = @EnrollmentSubjectID);

DELETE FROM dbo.EnrollmentSubjects
WHERE EnrollmentSubjectID = @EnrollmentSubjectID;

EXEC dbo.sp_RecalculateEnrollmentUnits @EnrollmentID = @EnrollmentID;
```

Prefer `sp_RemoveEnrollmentSubject` for normal use; it records a `DROP_SUBJECT` audit entry.

---

## 14. Application Settings

The settings are key/value rows in `dbo.AppSettings`.

### Read

```sql
SELECT SettingKey, SettingValue
FROM dbo.AppSettings
ORDER BY SettingKey;
```

### Edit through the procedure

```sql
DECLARE @AdminID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');

EXEC dbo.sp_UpdateAppSettings
    @InstitutionName = N'Phnom Penh International University',
    @InstitutionAddress = N'Phnom Penh, Cambodia',
    @ContactEmail = N'info@ppiu.edu',
    @ContactPhone = N'',
    @DefaultPageSize = 20,
    @Theme = N'Light',          -- Light or Dark
    @ActorUserID = @AdminID;
```

### Direct update for one key

Use this only when a procedure call is not practical:

```sql
UPDATE dbo.AppSettings
SET SettingValue = N'Dark'
WHERE SettingKey = N'Theme';
```

Allowed theme values are `Light` and `Dark`. Default page size must be between 5 and 100.

---

## 15. Lookup tables

Use these only when adding a new institution-wide lookup. Deleting lookups can break existing records.

### Semesters

```sql
INSERT INTO dbo.Semesters (SemesterName, SortOrder)
VALUES (N'Summer', 3);

UPDATE dbo.Semesters
SET SemesterName = N'Summer Term', SortOrder = 3
WHERE SemesterID = <SEMESTER_ID>;
```

### Year levels

```sql
INSERT INTO dbo.YearLevels (YearLevelName, SortOrder)
VALUES (N'5th Year', 5);

UPDATE dbo.YearLevels
SET YearLevelName = N'Fifth Year', SortOrder = 5
WHERE YearLevelID = <YEAR_LEVEL_ID>;
```

### Student statuses

```sql
INSERT INTO dbo.StudentStatuses (StatusName, SortOrder)
VALUES (N'On Leave', 5);
```

### Enrollment statuses

```sql
INSERT INTO dbo.EnrollmentStatuses (StatusName, SortOrder)
VALUES (N'Waitlisted', 5);
```

Do not delete lookup rows that are referenced by programs, students, subjects, sections, or enrollments.

---

## 16. Audit log

### Read recent activity

```sql
SELECT TOP (100)
    al.LogID,
    al.ActionDate,
    u.Username,
    al.ActionType,
    al.EntityType,
    al.EntityID,
    al.Description
FROM dbo.ActionLog al
LEFT JOIN dbo.Users u ON u.UserID = al.UserID
ORDER BY al.ActionDate DESC, al.LogID DESC;
```

### Delete very old log entries

```sql
DELETE FROM dbo.ActionLog
WHERE ActionDate < '2026-01-01';
```

Audit entries are normally important. Delete only test or expired data.

---

## 17. Useful admin queries

### Student list

```sql
SELECT
    s.StudentNo,
    s.StudentIdNumber,
    CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS FullName,
    p.ProgramCode,
    y.YearLevelName,
    st.StatusName,
    s.DateAdmitted
FROM dbo.Students s
INNER JOIN dbo.Programs p       ON p.ProgramID = s.ProgramID
INNER JOIN dbo.YearLevels y     ON y.YearLevelID = s.YearLevelID
INNER JOIN dbo.StudentStatuses st ON st.StudentStatusID = s.StudentStatusID
ORDER BY s.LastName, s.FirstName;
```

### Enrollment list

```sql
SELECT
    e.EnrollmentID,
    s.StudentNo,
    CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS StudentName,
    CONCAT(t.SchoolYear, ' - ', sem.SemesterName) AS TermName,
    es.StatusName,
    e.EnrollmentDate,
    e.TotalUnits
FROM dbo.Enrollments e
INNER JOIN dbo.Students s           ON s.StudentID = e.StudentID
INNER JOIN dbo.AcademicTerms t      ON t.TermID = e.TermID
INNER JOIN dbo.Semesters sem        ON sem.SemesterID = t.SemesterID
INNER JOIN dbo.EnrollmentStatuses es ON es.EnrollmentStatusID = e.EnrollmentStatusID
ORDER BY e.EnrollmentDate DESC, e.EnrollmentID DESC;
```

### Section roster

```sql
DECLARE @SectionID INT = <SECTION_ID>;

EXEC dbo.sp_GetClassRoster @SectionID = @SectionID;
```

### Student enrollments

```sql
DECLARE @StudentID INT = <STUDENT_ID>;

EXEC dbo.sp_GetStudentEnrollments @StudentID = @StudentID;
```

---

## 18. Delete dependency summary

| Table | References that block deletion |
|---|---|
| `Programs` | `Students.ProgramID`, `Subjects.ProgramID` |
| `AcademicTerms` | `Sections.TermID`, `Enrollments.TermID` |
| `Instructors` | `Sections.InstructorID`, `Users.InstructorID` |
| `Subjects` | `Sections.SubjectID` |
| `Sections` | `EnrollmentSubjects.SectionID`; schedules cascade |
| `Students` | `Enrollments.StudentID`, `Users.StudentID` |
| `Users` | `Enrollments.CreatedByUserID`; audit user references become `NULL` |
| `Enrollments` | `EnrollmentSubjects` cascade |
| `EnrollmentSubjects` | None after deletion; recalculate units if deleting directly |

Use statuses and `IsActive` flags instead of hard deletes in production.

---

## 19. Admin rules of thumb

1. Use `sp_` procedures for normal business changes.
2. Use a transaction for deletes and multi-row changes.
3. Run dependency checks before deleting.
4. Keep `@ActorUserID` set to an active Admin for audited changes.
5. Never edit `StudentID`, `EnrollmentID`, `UserID`, or primary keys manually.
6. Preserve `Students.StudentIdNumber` when updating a student if you do not want to clear it.
7. Only one `AcademicTerms` row can have `IsActive = 1`.
8. Password hashes are one-way PBKDF2 strings; do not try to read a user's password.
9. Use `IsActive = 0` for programs, instructors, subjects, sections, and users.
10. Back up before large deletes or bulk updates.
