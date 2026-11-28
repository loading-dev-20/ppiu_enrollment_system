/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 04 - VERIFICATION
   ------------------------------------------------------------
   Run after 03_SeedData.sql.

   This script is read-only. It prints database information and
   checks that the expected tables, procedures, lookups, accounts,
   and sample data are present.
   ============================================================ */

USE [PPIUEnrollmentDB];
GO

SET NOCOUNT ON;
GO

-- Required for tables that have filtered indexes.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

PRINT '============================================================';
PRINT 'PPIU ENROLLMENT DATABASE - VERIFICATION';
PRINT '============================================================';
GO

PRINT '--- Database information ---';

SELECT
    DB_NAME() AS DatabaseName,
    @@SERVERNAME AS ServerName,
    (SELECT create_date FROM sys.databases WHERE name = DB_NAME()) AS CreatedAt,
    (SELECT compatibility_level FROM sys.databases WHERE name = DB_NAME()) AS CompatibilityLevel,
    (SELECT state_desc FROM sys.databases WHERE name = DB_NAME()) AS StateDescription;
GO

PRINT '--- Object counts ---';

SELECT 'Tables' AS ObjectType, COUNT(*) AS ObjectCount
FROM sys.tables
UNION ALL
SELECT 'Stored Procedures', COUNT(*)
FROM sys.procedures
UNION ALL
SELECT 'Foreign Keys', COUNT(*)
FROM sys.foreign_keys
UNION ALL
SELECT 'Indexes', COUNT(*)
FROM sys.indexes
WHERE type > 0
  AND object_id IN (SELECT object_id FROM sys.tables)
UNION ALL
SELECT 'Sequences', COUNT(*)
FROM sys.sequences;
GO

PRINT '--- Table row counts ---';

SELECT
    t.name AS TableName,
    SUM(p.rows) AS [Rows]
FROM sys.tables t
INNER JOIN sys.partitions p
    ON p.object_id = t.object_id
   AND p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY t.name;
GO

PRINT '--- Active academic term ---';

SELECT
    t.TermID,
    t.SchoolYear,
    sem.SemesterName,
    t.StartDate,
    t.EndDate,
    t.IsActive
FROM dbo.AcademicTerms t
INNER JOIN dbo.Semesters sem ON sem.SemesterID = t.SemesterID
WHERE t.IsActive = 1;
GO

PRINT '--- Login accounts ---';

SELECT
    UserID,
    Username,
    FullName,
    Email,
    Role,
    IsActive,
    CreatedAt,
    LastLoginDate
FROM dbo.Users
ORDER BY UserID;
GO

PRINT '--- Programs ---';

SELECT
    ProgramID,
    ProgramCode,
    ProgramName,
    Department,
    YearsToComplete,
    IsActive
FROM dbo.Programs
ORDER BY ProgramCode;
GO

PRINT '--- Subjects ---';

SELECT
    sub.SubjectID,
    sub.SubjectCode,
    sub.SubjectTitle,
    sub.Units,
    p.ProgramCode,
    yl.YearLevelName,
    sem.SemesterName,
    sub.IsActive
FROM dbo.Subjects sub
LEFT JOIN dbo.Programs p       ON p.ProgramID = sub.ProgramID
INNER JOIN dbo.YearLevels yl   ON yl.YearLevelID = sub.YearLevelID
INNER JOIN dbo.Semesters sem   ON sem.SemesterID = sub.SemesterID
ORDER BY sem.SortOrder, sub.SubjectCode;
GO

PRINT '--- Sections and schedules ---';

SELECT
    sec.SectionCode,
    sub.SubjectCode,
    t.SchoolYear,
    sem.SemesterName,
    i.EmployeeNo AS Instructor,
    sec.Capacity,
    (SELECT COUNT(*)
     FROM dbo.EnrollmentSubjects es
     WHERE es.SectionID = sec.SectionID
       AND es.Status IN ('Enrolled', 'Completed')) AS EnrolledCount,
    STUFF(
        (
            SELECT CONCAT(', ', ss2.DayOfWeek, ' ', CONVERT(VARCHAR(5), ss2.StartTime, 108),
                          '-', CONVERT(VARCHAR(5), ss2.EndTime, 108),
                          CASE WHEN ss2.Room IS NULL THEN '' ELSE CONCAT(' ', ss2.Room) END)
            FROM dbo.SectionSchedules ss2
            WHERE ss2.SectionID = sec.SectionID
            ORDER BY ss2.DayOfWeek, ss2.StartTime
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'),
        1, 2, ''
    ) AS Schedule
FROM dbo.Sections sec
INNER JOIN dbo.Subjects sub     ON sub.SubjectID = sec.SubjectID
INNER JOIN dbo.AcademicTerms t  ON t.TermID = sec.TermID
INNER JOIN dbo.Semesters sem    ON sem.SemesterID = t.SemesterID
LEFT JOIN dbo.Instructors i     ON i.InstructorID = sec.InstructorID
ORDER BY t.SchoolYear DESC, sem.SortOrder, sub.SubjectCode, sec.SectionCode;
GO

PRINT '--- Sample students ---';

SELECT
    s.StudentID,
    s.StudentNo,
    s.StudentIdNumber,
    CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS FullName,
    s.Sex,
    p.ProgramCode,
    yl.YearLevelName,
    st.StatusName
FROM dbo.Students s
INNER JOIN dbo.Programs p        ON p.ProgramID = s.ProgramID
INNER JOIN dbo.YearLevels yl     ON yl.YearLevelID = s.YearLevelID
INNER JOIN dbo.StudentStatuses st ON st.StudentStatusID = s.StudentStatusID
ORDER BY s.StudentNo;
GO

PRINT '--- Sample enrollments ---';

SELECT
    e.EnrollmentID,
    s.StudentNo,
    CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS StudentName,
    t.SchoolYear,
    sem.SemesterName,
    est.StatusName,
    e.TotalUnits,
    (SELECT COUNT(*)
     FROM dbo.EnrollmentSubjects es
     WHERE es.EnrollmentID = e.EnrollmentID
       AND es.Status = 'Enrolled') AS SubjectCount
FROM dbo.Enrollments e
INNER JOIN dbo.Students s          ON s.StudentID = e.StudentID
INNER JOIN dbo.AcademicTerms t     ON t.TermID = e.TermID
INNER JOIN dbo.Semesters sem       ON sem.SemesterID = t.SemesterID
INNER JOIN dbo.EnrollmentStatuses est ON est.EnrollmentStatusID = e.EnrollmentStatusID
ORDER BY e.EnrollmentID;
GO

PRINT '--- Pending enrollment subjects ---';

SELECT
    e.EnrollmentID,
    s.StudentNo,
    sub.SubjectCode,
    sec.SectionCode,
    es.Status
FROM dbo.EnrollmentSubjects es
INNER JOIN dbo.Enrollments e  ON e.EnrollmentID = es.EnrollmentID
INNER JOIN dbo.Students s     ON s.StudentID = e.StudentID
INNER JOIN dbo.Sections sec   ON sec.SectionID = es.SectionID
INNER JOIN dbo.Subjects sub   ON sub.SubjectID = sec.SubjectID
INNER JOIN dbo.EnrollmentStatuses est ON est.EnrollmentStatusID = e.EnrollmentStatusID
WHERE est.StatusName = 'Pending'
ORDER BY s.StudentNo, sub.SubjectCode;
GO

PRINT '--- Dashboard statistics ---';

EXEC dbo.sp_GetDashboardStats;
GO

PRINT '--- Recent action log ---';

EXEC dbo.sp_GetActionLog @Limit = 20;
GO

PRINT '============================================================';
PRINT 'Verification complete.';
PRINT 'Expected: 15 tables, 36 stored procedures, 2 users, 3 students.';
PRINT '============================================================';
GO
