/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 03 - SEED DATA
   ------------------------------------------------------------
   Run after 02_StoredProcedures.sql.

   This script is idempotent: it can be re-run without creating
   duplicate lookup values, programs, subjects, sections, users,
   or the sample enrollment.

   Seeded login accounts:
       admin     / Admin@123       (Role: Admin)
       registrar / Registrar@123   (Role: Registrar)

   IMPORTANT: Change these passwords before using the system with
   real data. The hashes below are PBKDF2-SHA256 (100,000 rounds)
   in the format: v1$iterations$base64Salt$base64Hash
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

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    /* --------------------------------------------------------
       1. LOOKUPS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.Semesters WHERE SemesterName = N'First Semester')
        INSERT dbo.Semesters (SemesterName, SortOrder) VALUES (N'First Semester', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.Semesters WHERE SemesterName = N'Second Semester')
        INSERT dbo.Semesters (SemesterName, SortOrder) VALUES (N'Second Semester', 2);

    IF NOT EXISTS (SELECT 1 FROM dbo.Semesters WHERE SemesterName = N'Summer')
        INSERT dbo.Semesters (SemesterName, SortOrder) VALUES (N'Summer', 3);

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelName = N'1st Year')
        INSERT dbo.YearLevels (YearLevelName, SortOrder) VALUES (N'1st Year', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelName = N'2nd Year')
        INSERT dbo.YearLevels (YearLevelName, SortOrder) VALUES (N'2nd Year', 2);

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelName = N'3rd Year')
        INSERT dbo.YearLevels (YearLevelName, SortOrder) VALUES (N'3rd Year', 3);

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelName = N'4th Year')
        INSERT dbo.YearLevels (YearLevelName, SortOrder) VALUES (N'4th Year', 4);

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelName = N'5th Year')
        INSERT dbo.YearLevels (YearLevelName, SortOrder) VALUES (N'5th Year', 5);

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StatusName = N'Active')
        INSERT dbo.StudentStatuses (StatusName, SortOrder) VALUES (N'Active', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StatusName = N'Inactive')
        INSERT dbo.StudentStatuses (StatusName, SortOrder) VALUES (N'Inactive', 2);

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StatusName = N'Graduated')
        INSERT dbo.StudentStatuses (StatusName, SortOrder) VALUES (N'Graduated', 3);

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StatusName = N'Dropped')
        INSERT dbo.StudentStatuses (StatusName, SortOrder) VALUES (N'Dropped', 4);

    IF NOT EXISTS (SELECT 1 FROM dbo.EnrollmentStatuses WHERE StatusName = N'Pending')
        INSERT dbo.EnrollmentStatuses (StatusName, SortOrder) VALUES (N'Pending', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.EnrollmentStatuses WHERE StatusName = N'Enrolled')
        INSERT dbo.EnrollmentStatuses (StatusName, SortOrder) VALUES (N'Enrolled', 2);

    IF NOT EXISTS (SELECT 1 FROM dbo.EnrollmentStatuses WHERE StatusName = N'Dropped')
        INSERT dbo.EnrollmentStatuses (StatusName, SortOrder) VALUES (N'Dropped', 3);

    IF NOT EXISTS (SELECT 1 FROM dbo.EnrollmentStatuses WHERE StatusName = N'Completed')
        INSERT dbo.EnrollmentStatuses (StatusName, SortOrder) VALUES (N'Completed', 4);

    DECLARE @FirstSemesterID  INT = (SELECT SemesterID FROM dbo.Semesters WHERE SemesterName = N'First Semester');
    DECLARE @SecondSemesterID INT = (SELECT SemesterID FROM dbo.Semesters WHERE SemesterName = N'Second Semester');
    DECLARE @Year1ID          INT = (SELECT YearLevelID FROM dbo.YearLevels WHERE YearLevelName = N'1st Year');
    DECLARE @ActiveStatusID   INT = (SELECT StudentStatusID FROM dbo.StudentStatuses WHERE StatusName = N'Active');
    DECLARE @EnrolledStatusID INT = (SELECT EnrollmentStatusID FROM dbo.EnrollmentStatuses WHERE StatusName = N'Enrolled');
    DECLARE @PendingStatusID  INT = (SELECT EnrollmentStatusID FROM dbo.EnrollmentStatuses WHERE StatusName = N'Pending');


    /* --------------------------------------------------------
       2. PROGRAMS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramCode = N'BSIT')
        INSERT dbo.Programs (ProgramCode, ProgramName, Department, YearsToComplete)
        VALUES (N'BSIT', N'Bachelor of Science in Information Technology', N'College of Information Technology', 4);

    IF NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramCode = N'BSCS')
        INSERT dbo.Programs (ProgramCode, ProgramName, Department, YearsToComplete)
        VALUES (N'BSCS', N'Bachelor of Science in Computer Science', N'College of Information Technology', 4);

    DECLARE @BSITID INT = (SELECT ProgramID FROM dbo.Programs WHERE ProgramCode = N'BSIT');


    /* --------------------------------------------------------
       3. ACADEMIC TERMS
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.AcademicTerms
        WHERE SchoolYear = N'2026-2027' AND SemesterID = @FirstSemesterID
    )
    BEGIN
        UPDATE dbo.AcademicTerms SET IsActive = 0 WHERE IsActive = 1;

        INSERT dbo.AcademicTerms (SchoolYear, SemesterID, StartDate, EndDate, IsActive)
        VALUES (N'2026-2027', @FirstSemesterID, '2026-08-01', '2026-12-15', 1);
    END

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.AcademicTerms
        WHERE SchoolYear = N'2026-2027' AND SemesterID = @SecondSemesterID
    )
    BEGIN
        INSERT dbo.AcademicTerms (SchoolYear, SemesterID, StartDate, EndDate, IsActive)
        VALUES (N'2026-2027', @SecondSemesterID, '2027-01-05', '2027-05-15', 0);
    END

    DECLARE @TermFirst  INT = (SELECT TermID FROM dbo.AcademicTerms WHERE SchoolYear = N'2026-2027' AND SemesterID = @FirstSemesterID);
    DECLARE @TermSecond INT = (SELECT TermID FROM dbo.AcademicTerms WHERE SchoolYear = N'2026-2027' AND SemesterID = @SecondSemesterID);


    /* --------------------------------------------------------
       4. INSTRUCTORS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE EmployeeNo = N'EMP-0001')
        INSERT dbo.Instructors (EmployeeNo, FirstName, MiddleName, LastName, Email, Department)
        VALUES (N'EMP-0001', N'Maria', NULL, N'Santos', N'maria.santos@ppiu.edu', N'College of Information Technology');

    IF NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE EmployeeNo = N'EMP-0002')
        INSERT dbo.Instructors (EmployeeNo, FirstName, MiddleName, LastName, Email, Department)
        VALUES (N'EMP-0002', N'David', NULL, N'Kim', N'david.kim@ppiu.edu', N'College of Information Technology');

    IF NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE EmployeeNo = N'EMP-0003')
        INSERT dbo.Instructors (EmployeeNo, FirstName, MiddleName, LastName, Email, Department)
        VALUES (N'EMP-0003', N'Anna', NULL, N'Reyes', N'anna.reyes@ppiu.edu', N'General Education');

    DECLARE @InstructorMaria INT = (SELECT InstructorID FROM dbo.Instructors WHERE EmployeeNo = N'EMP-0001');
    DECLARE @InstructorDavid INT = (SELECT InstructorID FROM dbo.Instructors WHERE EmployeeNo = N'EMP-0002');
    DECLARE @InstructorAnna  INT = (SELECT InstructorID FROM dbo.Instructors WHERE EmployeeNo = N'EMP-0003');


    /* --------------------------------------------------------
       5. SUBJECTS
       -------------------------------------------------------- */

    -- First semester, 1st year
    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'IT101')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'IT101', N'Introduction to Information Technology', 3.0, 2.0, 1.0, @BSITID, @Year1ID, @FirstSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'CS101')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'CS101', N'Programming Fundamentals', 3.0, 2.0, 1.0, @BSITID, @Year1ID, @FirstSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'GE101')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'GE101', N'English Communication Skills', 3.0, 3.0, 0.0, NULL, @Year1ID, @FirstSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'GE102')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'GE102', N'Mathematics in the Modern World', 3.0, 3.0, 0.0, NULL, @Year1ID, @FirstSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'PE101')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'PE101', N'Physical Education 1', 2.0, 2.0, 0.0, NULL, @Year1ID, @FirstSemesterID);

    -- Second semester, 1st year
    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'IT102')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'IT102', N'Computer Hardware Fundamentals', 3.0, 2.0, 1.0, @BSITID, @Year1ID, @SecondSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'CS102')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'CS102', N'Object-Oriented Programming', 3.0, 2.0, 1.0, @BSITID, @Year1ID, @SecondSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'GE103')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'GE103', N'Purposive Communication', 3.0, 3.0, 0.0, NULL, @Year1ID, @SecondSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'GE104')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'GE104', N'Understanding the Self', 3.0, 3.0, 0.0, NULL, @Year1ID, @SecondSemesterID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectCode = N'PE102')
        INSERT dbo.Subjects (SubjectCode, SubjectTitle, Units, LectureHours, LabHours, ProgramID, YearLevelID, SemesterID)
        VALUES (N'PE102', N'Physical Education 2', 2.0, 2.0, 0.0, NULL, @Year1ID, @SecondSemesterID);


    /* --------------------------------------------------------
       6. SECTIONS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermFirst AND SectionCode = N'IT101-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'IT101-A', SubjectID, @TermFirst, @InstructorMaria, 40 FROM dbo.Subjects WHERE SubjectCode = N'IT101';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermFirst AND SectionCode = N'CS101-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'CS101-A', SubjectID, @TermFirst, @InstructorDavid, 40 FROM dbo.Subjects WHERE SubjectCode = N'CS101';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermFirst AND SectionCode = N'GE101-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'GE101-A', SubjectID, @TermFirst, @InstructorAnna, 45 FROM dbo.Subjects WHERE SubjectCode = N'GE101';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermFirst AND SectionCode = N'GE102-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'GE102-A', SubjectID, @TermFirst, @InstructorAnna, 45 FROM dbo.Subjects WHERE SubjectCode = N'GE102';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermFirst AND SectionCode = N'PE101-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'PE101-A', SubjectID, @TermFirst, @InstructorMaria, 50 FROM dbo.Subjects WHERE SubjectCode = N'PE101';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermSecond AND SectionCode = N'IT102-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'IT102-A', SubjectID, @TermSecond, @InstructorMaria, 40 FROM dbo.Subjects WHERE SubjectCode = N'IT102';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermSecond AND SectionCode = N'CS102-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'CS102-A', SubjectID, @TermSecond, @InstructorDavid, 40 FROM dbo.Subjects WHERE SubjectCode = N'CS102';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermSecond AND SectionCode = N'GE103-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'GE103-A', SubjectID, @TermSecond, @InstructorAnna, 45 FROM dbo.Subjects WHERE SubjectCode = N'GE103';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermSecond AND SectionCode = N'GE104-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'GE104-A', SubjectID, @TermSecond, @InstructorAnna, 45 FROM dbo.Subjects WHERE SubjectCode = N'GE104';

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermSecond AND SectionCode = N'PE102-A')
        INSERT dbo.Sections (SectionCode, SubjectID, TermID, InstructorID, Capacity)
        SELECT N'PE102-A', SubjectID, @TermSecond, @InstructorMaria, 50 FROM dbo.Subjects WHERE SubjectCode = N'PE102';


    /* --------------------------------------------------------
       7. SECTION SCHEDULES
       -------------------------------------------------------- */

    DECLARE @SeedSchedules TABLE
    (
        TermID      INT NOT NULL,
        SectionCode NVARCHAR(30) NOT NULL,
        DayOfWeek   TINYINT NOT NULL,
        StartTime   TIME(0) NOT NULL,
        EndTime     TIME(0) NOT NULL,
        Room        NVARCHAR(30) NULL
    );

    INSERT @SeedSchedules (TermID, SectionCode, DayOfWeek, StartTime, EndTime, Room)
    VALUES
        (@TermFirst,  N'IT101-A', 1, '08:00', '10:00', N'Room 201'),
        (@TermFirst,  N'CS101-A', 2, '08:00', '10:00', N'Room 202'),
        (@TermFirst,  N'GE101-A', 3, '08:00', '10:00', N'Room 101'),
        (@TermFirst,  N'GE102-A', 4, '08:00', '10:00', N'Room 102'),
        (@TermFirst,  N'PE101-A', 5, '08:00', '09:00', N'Gym'),
        (@TermSecond, N'IT102-A', 1, '10:00', '12:00', N'Room 201'),
        (@TermSecond, N'CS102-A', 2, '10:00', '12:00', N'Room 202'),
        (@TermSecond, N'GE103-A', 3, '10:00', '12:00', N'Room 101'),
        (@TermSecond, N'GE104-A', 4, '10:00', '12:00', N'Room 102'),
        (@TermSecond, N'PE102-A', 5, '09:00', '10:00', N'Gym');

    INSERT dbo.SectionSchedules (SectionID, DayOfWeek, StartTime, EndTime, Room)
    SELECT sec.SectionID, s.DayOfWeek, s.StartTime, s.EndTime, s.Room
    FROM @SeedSchedules s
    INNER JOIN dbo.Sections sec
        ON sec.TermID = s.TermID
       AND sec.SectionCode = s.SectionCode
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.SectionSchedules ss
        WHERE ss.SectionID = sec.SectionID
          AND ss.DayOfWeek = s.DayOfWeek
          AND ss.StartTime = s.StartTime
    );


    /* --------------------------------------------------------
       8. SAMPLE STUDENTS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentNo = N'STU-2026-0001')
        INSERT dbo.Students
            (StudentNo, FirstName, MiddleName, LastName, Sex, BirthDate,
             Address, ContactNo, Email, ProgramID, YearLevelID, StudentStatusID, DateAdmitted)
        VALUES
            (N'STU-2026-0001', N'Sok', NULL, N'Dara', 'M', '2007-05-12',
             N'Phnom Penh', N'012345678', N'sok.dara@example.com',
             @BSITID, @Year1ID, @ActiveStatusID, '2026-08-01');

    IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentNo = N'STU-2026-0002')
        INSERT dbo.Students
            (StudentNo, FirstName, MiddleName, LastName, Sex, BirthDate,
             Address, ContactNo, Email, ProgramID, YearLevelID, StudentStatusID, DateAdmitted)
        VALUES
            (N'STU-2026-0002', N'Lisa', NULL, N'Chen', 'F', '2007-09-23',
             N'Phnom Penh', N'098765432', N'lisa.chen@example.com',
             @BSITID, @Year1ID, @ActiveStatusID, '2026-08-01');

    IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentNo = N'STU-2026-0003')
        INSERT dbo.Students
            (StudentNo, FirstName, MiddleName, LastName, Sex, BirthDate,
             Address, ContactNo, Email, ProgramID, YearLevelID, StudentStatusID, DateAdmitted)
        VALUES
            (N'STU-2026-0003', N'John', NULL, N'Smith', 'M', '2006-12-05',
             N'Phnom Penh', N'011223344', N'john.smith@example.com',
             @BSITID, @Year1ID, @ActiveStatusID, '2026-08-01');

    DECLARE @Student1 INT = (SELECT StudentID FROM dbo.Students WHERE StudentNo = N'STU-2026-0001');
    DECLARE @Student2 INT = (SELECT StudentID FROM dbo.Students WHERE StudentNo = N'STU-2026-0002');


    /* --------------------------------------------------------
       9. SEEDED LOGIN ACCOUNTS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
        INSERT dbo.Users (Username, PasswordHash, FullName, Email, Role, IsActive)
        VALUES
        (
            N'admin',
            N'v1$100000$JULA20vhoGpq++P7Y9ZRgg==$NG365UzYIAAS7ivkiNf+bI7W/TpKUIJOov4I7JH7M4Q=',
            N'System Administrator',
            N'admin@ppiu.edu',
            N'Admin',
            1
        );

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'registrar')
        INSERT dbo.Users (Username, PasswordHash, FullName, Email, Role, IsActive)
        VALUES
        (
            N'registrar',
            N'v1$100000$zqt6P2zE+K3u9T9r51NHVg==$Cu/hpL2DLs0+KirZUuvUQbNkDlxvnNBIVmkJd7V5rYU=',
            N'Registrar Office',
            N'registrar@ppiu.edu',
            N'Registrar',
            1
        );

    DECLARE @AdminUserID     INT = (SELECT UserID FROM dbo.Users WHERE Username = N'admin');
    DECLARE @RegistrarUserID INT = (SELECT UserID FROM dbo.Users WHERE Username = N'registrar');


    /* --------------------------------------------------------
       10. SAMPLE ENROLLMENTS
       -------------------------------------------------------- */

    -- Sok Dara: fully enrolled in four first-semester subjects.
    IF @Student1 IS NOT NULL AND @TermFirst IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Enrollments WHERE StudentID = @Student1 AND TermID = @TermFirst)
    BEGIN
        INSERT dbo.Enrollments
            (StudentID, TermID, EnrollmentStatusID, TotalUnits, Remarks, CreatedByUserID)
        VALUES
            (@Student1, @TermFirst, @EnrolledStatusID, 0,
             N'Sample enrollment created by seed data.', @AdminUserID);
    END

    DECLARE @Enrollment1 INT =
    (
        SELECT EnrollmentID
        FROM dbo.Enrollments
        WHERE StudentID = @Student1 AND TermID = @TermFirst
    );

    IF @Enrollment1 IS NOT NULL
    BEGIN
        INSERT dbo.EnrollmentSubjects (EnrollmentID, SectionID, Status)
        SELECT @Enrollment1, sec.SectionID, 'Enrolled'
        FROM dbo.Sections sec
        WHERE sec.TermID = @TermFirst
          AND sec.SectionCode IN (N'IT101-A', N'CS101-A', N'GE101-A', N'PE101-A')
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.EnrollmentSubjects es
              WHERE es.EnrollmentID = @Enrollment1
                AND es.SectionID = sec.SectionID
          );

        EXEC dbo.sp_RecalculateEnrollmentUnits @Enrollment1;
    END

    -- Lisa Chen: pending enrollment, ready to be submitted from the app.
    IF @Student2 IS NOT NULL AND @TermFirst IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Enrollments WHERE StudentID = @Student2 AND TermID = @TermFirst)
    BEGIN
        INSERT dbo.Enrollments
            (StudentID, TermID, EnrollmentStatusID, TotalUnits, Remarks, CreatedByUserID)
        VALUES
            (@Student2, @TermFirst, @PendingStatusID, 0,
             N'Sample pending enrollment created by seed data.', @RegistrarUserID);
    END

    DECLARE @Enrollment2 INT =
    (
        SELECT EnrollmentID
        FROM dbo.Enrollments
        WHERE StudentID = @Student2 AND TermID = @TermFirst
    );

    IF @Enrollment2 IS NOT NULL
    BEGIN
        INSERT dbo.EnrollmentSubjects (EnrollmentID, SectionID, Status)
        SELECT @Enrollment2, sec.SectionID, 'Enrolled'
        FROM dbo.Sections sec
        WHERE sec.TermID = @TermFirst
          AND sec.SectionCode IN (N'GE101-A', N'GE102-A')
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.EnrollmentSubjects es
              WHERE es.EnrollmentID = @Enrollment2
                AND es.SectionID = sec.SectionID
          );

        EXEC dbo.sp_RecalculateEnrollmentUnits @Enrollment2;
    END


    /* --------------------------------------------------------
       11. SEED AUDIT ENTRY
       -------------------------------------------------------- */

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.ActionLog
        WHERE ActionType = N'SYSTEM' AND EntityType = N'Database'
    )
    BEGIN
        INSERT dbo.ActionLog (UserID, ActionType, EntityType, Description)
        VALUES (@AdminUserID, N'SYSTEM', N'Database', N'Database initialized with seed data.');
    END


    /* --------------------------------------------------------
       12. APPLICATION DEFAULTS
       -------------------------------------------------------- */

    IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'InstitutionName')
        INSERT dbo.AppSettings (SettingKey, SettingValue)
        VALUES (N'InstitutionName', N'Phnom Penh International University');

    IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'InstitutionAddress')
        INSERT dbo.AppSettings (SettingKey, SettingValue)
        VALUES (N'InstitutionAddress', N'Phnom Penh, Cambodia');

    IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'ContactEmail')
        INSERT dbo.AppSettings (SettingKey, SettingValue)
        VALUES (N'ContactEmail', N'info@ppiu.edu');

    IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'ContactPhone')
        INSERT dbo.AppSettings (SettingKey, SettingValue)
        VALUES (N'ContactPhone', N'');

    IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'DefaultPageSize')
        INSERT dbo.AppSettings (SettingKey, SettingValue)
        VALUES (N'DefaultPageSize', N'20');

    IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'Theme')
        INSERT dbo.AppSettings (SettingKey, SettingValue)
        VALUES (N'Theme', N'Light');


    /* --------------------------------------------------------
       13. KEEP STUDENT NUMBER SEQUENCE SAFE
       -------------------------------------------------------- */

    DECLARE @MaxStudentSuffix INT =
    (
        SELECT ISNULL(MAX(TRY_CAST(RIGHT(StudentNo, 4) AS INT)), 0)
        FROM dbo.Students
        WHERE StudentNo LIKE N'STU-%'
    );

    DECLARE @RestartAt INT =
        CASE WHEN @MaxStudentSuffix < 1000 THEN 1000 ELSE @MaxStudentSuffix + 1 END;

    DECLARE @Sql NVARCHAR(200) =
        N'ALTER SEQUENCE dbo.StudentNoSequence RESTART WITH ' + CAST(@RestartAt AS NVARCHAR(10)) + N';';

    EXEC sys.sp_executesql @Sql;

    COMMIT TRANSACTION;

    PRINT 'Seed data inserted successfully.';
    PRINT 'Login: admin / Admin@123';
    PRINT 'Login: registrar / Registrar@123';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO
