/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 02 - STORED PROCEDURES
   ------------------------------------------------------------
   Run after 01_Tables.sql.

   Conventions:
     - All procedures are created with CREATE OR ALTER so this file
       can be re-run safely.
     - Validation errors are raised with THROW (error number 50000).
     - Multi-step writes use transactions.
     - Password hashing/verification happens in the WinForms app;
       the database only stores the PBKDF2 hash string.
   ============================================================ */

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


/* ============================================================
   AUTHENTICATION
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetUserForLogin
    @UsernameOrEmail NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        u.UserID,
        u.Username,
        u.PasswordHash,
        u.FullName,
        u.Email,
        u.Role,
        u.IsActive,
        u.StudentID,
        u.InstructorID,
        u.LastLoginDate,
        s.StudentNo,
        CASE WHEN s.StudentID IS NULL THEN NULL
             ELSE CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName)
        END AS StudentName,
        i.EmployeeNo,
        CASE WHEN i.InstructorID IS NULL THEN NULL
             ELSE CONCAT(i.FirstName, ' ', ISNULL(NULLIF(i.MiddleName, '') + ' ', ''), i.LastName)
        END AS InstructorName
    FROM dbo.Users u
    LEFT JOIN dbo.Students s    ON s.StudentID = u.StudentID
    LEFT JOIN dbo.Instructors i ON i.InstructorID = u.InstructorID
    WHERE u.Username = @UsernameOrEmail
       OR u.Email    = @UsernameOrEmail
    ORDER BY
        CASE WHEN u.Username = @UsernameOrEmail THEN 0 ELSE 1 END,
        u.UserID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_RecordLogin
    @UserID   INT = NULL,
    @Username NVARCHAR(100) = NULL,
    @Success  BIT,
    @Message  NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Success = 1 AND @UserID IS NOT NULL
    BEGIN
        UPDATE dbo.Users
        SET LastLoginDate = SYSDATETIME()
        WHERE UserID = @UserID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES
        (
            @UserID,
            'LOGIN',
            'User',
            @UserID,
            COALESCE(@Message, 'Login successful')
        );
    END
    ELSE
    BEGIN
        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES
        (
            @UserID,
            'LOGIN_FAILED',
            'User',
            @UserID,
            COALESCE(
                @Message,
                CONCAT('Failed login for username or email: ', ISNULL(@Username, '(unknown)'))
            )
        );
    END

    SELECT CASE WHEN @Success = 1 THEN 'Success' ELSE 'Failed' END AS Result;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_ChangePassword
    @UserID          INT,
    @NewPasswordHash NVARCHAR(255),
    @ActorUserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID)
        THROW 50000, 'User not found.', 1;

    IF @NewPasswordHash IS NULL OR LEN(LTRIM(RTRIM(@NewPasswordHash))) < 20
        THROW 50000, 'A valid PBKDF2 password hash is required.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Users
        SET PasswordHash = LTRIM(RTRIM(@NewPasswordHash))
        WHERE UserID = @UserID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'PASSWORD_CHANGE', 'User', @UserID, 'Password changed.');

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetUsers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UserID,
        u.Username,
        u.FullName,
        u.Email,
        u.Role,
        u.IsActive,
        u.StudentID,
        s.StudentNo,
        CASE WHEN s.StudentID IS NULL THEN NULL
             ELSE CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName)
        END AS StudentName,
        u.InstructorID,
        i.EmployeeNo,
        CASE WHEN i.InstructorID IS NULL THEN NULL
             ELSE CONCAT(i.FirstName, ' ', ISNULL(NULLIF(i.MiddleName, '') + ' ', ''), i.LastName)
        END AS InstructorName,
        u.CreatedAt,
        u.LastLoginDate
    FROM dbo.Users u
    LEFT JOIN dbo.Students s    ON s.StudentID = u.StudentID
    LEFT JOIN dbo.Instructors i ON i.InstructorID = u.InstructorID
    ORDER BY u.Role, u.FullName, u.Username;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpsertUser
    @UserID       INT = NULL,
    @Username     NVARCHAR(50),
    @PasswordHash NVARCHAR(255) = NULL,
    @FullName     NVARCHAR(100),
    @Email        NVARCHAR(100) = NULL,
    @Role         NVARCHAR(20),
    @StudentID    INT = NULL,
    @InstructorID INT = NULL,
    @IsActive     BIT = 1,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS
       (
           SELECT 1
           FROM dbo.Users
           WHERE UserID = @ActorUserID
             AND Role = 'Admin'
             AND IsActive = 1
       )
        THROW 50000, 'Only an active administrator can manage users.', 1;

    SET @Username     = NULLIF(LTRIM(RTRIM(@Username)), '');
    SET @FullName     = NULLIF(LTRIM(RTRIM(@FullName)), '');
    SET @Email        = NULLIF(LTRIM(RTRIM(@Email)), '');
    SET @PasswordHash = NULLIF(LTRIM(RTRIM(@PasswordHash)), '');

    IF @Username IS NULL
        THROW 50000, 'Username is required.', 1;

    IF @FullName IS NULL
        THROW 50000, 'Full name is required.', 1;

    IF @Role IS NULL OR @Role NOT IN ('Admin', 'Registrar', 'Instructor', 'Student')
        THROW 50000, 'Invalid user role.', 1;

    IF @Role IN ('Admin', 'Registrar')
    BEGIN
        SET @StudentID = NULL;
        SET @InstructorID = NULL;
    END
    ELSE IF @Role = 'Student'
    BEGIN
        IF @StudentID IS NULL
           OR NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentID = @StudentID)
            THROW 50000, 'A valid linked student is required for the Student role.', 1;

        SET @InstructorID = NULL;
    END
    ELSE IF @Role = 'Instructor'
    BEGIN
        IF @InstructorID IS NULL
           OR NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE InstructorID = @InstructorID)
            THROW 50000, 'A valid linked instructor is required for the Instructor role.', 1;

        SET @StudentID = NULL;
    END

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Users
        WHERE Username = @Username
          AND (@UserID IS NULL OR UserID <> @UserID)
    )
        THROW 50000, 'Username already exists.', 1;

    IF @PasswordHash IS NOT NULL AND LEN(@PasswordHash) < 20
        THROW 50000, 'A valid PBKDF2 password hash is required.', 1;

    IF @UserID IS NULL AND @PasswordHash IS NULL
        THROW 50000, 'A password is required for a new user.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @UserID IS NULL
        BEGIN
            INSERT dbo.Users
                (Username, PasswordHash, FullName, Email, Role,
                 StudentID, InstructorID, IsActive)
            VALUES
                (@Username, @PasswordHash, @FullName, @Email, @Role,
                 @StudentID, @InstructorID, @IsActive);

            SET @UserID = SCOPE_IDENTITY();

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'CREATE', 'User', @UserID,
                    CONCAT('Created user: ', @Username, ' (', @Role, ')'));
        END
        ELSE
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID)
                THROW 50000, 'User not found.', 1;

            UPDATE dbo.Users
            SET Username     = @Username,
                FullName     = @FullName,
                Email        = @Email,
                Role         = @Role,
                StudentID    = @StudentID,
                InstructorID = @InstructorID,
                IsActive     = @IsActive,
                PasswordHash = COALESCE(@PasswordHash, PasswordHash)
            WHERE UserID = @UserID;

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'UPDATE', 'User', @UserID,
                    CONCAT('Updated user: ', @Username, ' (', @Role, ')'));
        END

        COMMIT TRANSACTION;

        SELECT @UserID AS UserID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_AdminResetPassword
    @UserID          INT,
    @NewPasswordHash NVARCHAR(255),
    @ActorUserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS
       (
           SELECT 1
           FROM dbo.Users
           WHERE UserID = @ActorUserID
             AND Role = 'Admin'
             AND IsActive = 1
       )
        THROW 50000, 'Only an active administrator can reset passwords.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID)
        THROW 50000, 'User not found.', 1;

    IF @NewPasswordHash IS NULL OR LEN(LTRIM(RTRIM(@NewPasswordHash))) < 20
        THROW 50000, 'A valid PBKDF2 password hash is required.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Users
        SET PasswordHash = LTRIM(RTRIM(@NewPasswordHash))
        WHERE UserID = @UserID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'PASSWORD_CHANGE', 'User', @UserID,
                'Administrator reset the password.');

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


/* ============================================================
   LOOKUPS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetLookups
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SemesterID, SemesterName, SortOrder
    FROM dbo.Semesters
    ORDER BY SortOrder, SemesterName;

    SELECT YearLevelID, YearLevelName, SortOrder
    FROM dbo.YearLevels
    ORDER BY SortOrder, YearLevelName;

    SELECT StudentStatusID, StatusName, SortOrder
    FROM dbo.StudentStatuses
    ORDER BY SortOrder, StatusName;

    SELECT EnrollmentStatusID, StatusName, SortOrder
    FROM dbo.EnrollmentStatuses
    ORDER BY SortOrder, StatusName;
END
GO


/* ============================================================
   PROGRAMS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetPrograms
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.ProgramID,
        p.ProgramCode,
        p.ProgramName,
        p.Department,
        p.YearsToComplete,
        p.IsActive,
        p.CreatedAt,
        (SELECT COUNT(*) FROM dbo.Students s WHERE s.ProgramID = p.ProgramID) AS StudentCount
    FROM dbo.Programs p
    WHERE @IncludeInactive = 1 OR p.IsActive = 1
    ORDER BY p.ProgramCode;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpsertProgram
    @ProgramID       INT = NULL,
    @ProgramCode     NVARCHAR(20),
    @ProgramName     NVARCHAR(150),
    @Department      NVARCHAR(100) = NULL,
    @YearsToComplete TINYINT = 4,
    @IsActive        BIT = 1,
    @ActorUserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @ProgramCode = NULLIF(LTRIM(RTRIM(@ProgramCode)), '');
    SET @ProgramName = NULLIF(LTRIM(RTRIM(@ProgramName)), '');
    SET @Department  = NULLIF(LTRIM(RTRIM(@Department)), '');

    IF @ProgramCode IS NULL
        THROW 50000, 'Program code is required.', 1;

    IF @ProgramName IS NULL
        THROW 50000, 'Program name is required.', 1;

    IF @YearsToComplete IS NULL OR @YearsToComplete NOT BETWEEN 1 AND 6
        THROW 50000, 'Years to complete must be between 1 and 6.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Programs
        WHERE ProgramCode = @ProgramCode
          AND (@ProgramID IS NULL OR ProgramID <> @ProgramID)
    )
        THROW 50000, 'Program code already exists.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @ProgramID IS NULL
        BEGIN
            INSERT dbo.Programs (ProgramCode, ProgramName, Department, YearsToComplete, IsActive)
            VALUES (@ProgramCode, @ProgramName, @Department, @YearsToComplete, @IsActive);

            SET @ProgramID = SCOPE_IDENTITY();

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'CREATE', 'Program', @ProgramID,
                    CONCAT('Created program: ', @ProgramName));
        END
        ELSE
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramID = @ProgramID)
                THROW 50000, 'Program not found.', 1;

            UPDATE dbo.Programs
            SET ProgramCode     = @ProgramCode,
                ProgramName     = @ProgramName,
                Department      = @Department,
                YearsToComplete = @YearsToComplete,
                IsActive        = @IsActive
            WHERE ProgramID = @ProgramID;

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'UPDATE', 'Program', @ProgramID,
                    CONCAT('Updated program: ', @ProgramName));
        END

        COMMIT TRANSACTION;

        SELECT @ProgramID AS ProgramID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


/* ============================================================
   ACADEMIC TERMS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetAcademicTerms
    @IncludeInactive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.TermID,
        t.SchoolYear,
        t.SemesterID,
        sem.SemesterName,
        t.StartDate,
        t.EndDate,
        t.IsActive,
        t.CreatedAt,
        CONCAT(t.SchoolYear, ' - ', sem.SemesterName) AS TermName
    FROM dbo.AcademicTerms t
    INNER JOIN dbo.Semesters sem ON sem.SemesterID = t.SemesterID
    WHERE @IncludeInactive = 1 OR t.IsActive = 1
    ORDER BY t.SchoolYear DESC, sem.SortOrder DESC;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpsertAcademicTerm
    @TermID     INT = NULL,
    @SchoolYear NVARCHAR(9),
    @SemesterID INT,
    @StartDate  DATE,
    @EndDate    DATE,
    @IsActive   BIT = 0,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Required for tables that have filtered indexes.
    SET ANSI_NULLS ON;
    SET QUOTED_IDENTIFIER ON;
    SET ANSI_PADDING ON;
    SET ANSI_WARNINGS ON;
    SET ARITHABORT ON;
    SET CONCAT_NULL_YIELDS_NULL ON;
    SET NUMERIC_ROUNDABORT OFF;

    SET @SchoolYear = NULLIF(LTRIM(RTRIM(@SchoolYear)), '');

    IF @SchoolYear IS NULL
        THROW 50000, 'School year is required.', 1;

    IF @StartDate IS NULL OR @EndDate IS NULL OR @EndDate <= @StartDate
        THROW 50000, 'End date must be after start date.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Semesters WHERE SemesterID = @SemesterID)
        THROW 50000, 'Invalid semester.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.AcademicTerms
        WHERE SchoolYear = @SchoolYear
          AND SemesterID = @SemesterID
          AND (@TermID IS NULL OR TermID <> @TermID)
    )
        THROW 50000, 'An academic term for that school year and semester already exists.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @IsActive = 1
        BEGIN
            UPDATE dbo.AcademicTerms
            SET IsActive = 0
            WHERE IsActive = 1
              AND (@TermID IS NULL OR TermID <> @TermID);
        END

        IF @TermID IS NULL
        BEGIN
            INSERT dbo.AcademicTerms (SchoolYear, SemesterID, StartDate, EndDate, IsActive)
            VALUES (@SchoolYear, @SemesterID, @StartDate, @EndDate, @IsActive);

            SET @TermID = SCOPE_IDENTITY();

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'CREATE', 'AcademicTerm', @TermID,
                    CONCAT('Created academic term: ', @SchoolYear));
        END
        ELSE
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE TermID = @TermID)
                THROW 50000, 'Academic term not found.', 1;

            UPDATE dbo.AcademicTerms
            SET SchoolYear = @SchoolYear,
                SemesterID = @SemesterID,
                StartDate  = @StartDate,
                EndDate    = @EndDate,
                IsActive   = @IsActive
            WHERE TermID = @TermID;

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'UPDATE', 'AcademicTerm', @TermID,
                    CONCAT('Updated academic term: ', @SchoolYear));
        END

        COMMIT TRANSACTION;

        SELECT @TermID AS TermID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


/* ============================================================
   INSTRUCTORS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetInstructors
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        InstructorID,
        EmployeeNo,
        FirstName,
        MiddleName,
        LastName,
        CONCAT(FirstName, ' ', ISNULL(NULLIF(MiddleName, '') + ' ', ''), LastName) AS FullName,
        Email,
        ContactNo,
        Department,
        IsActive,
        CreatedAt
    FROM dbo.Instructors
    WHERE @IncludeInactive = 1 OR IsActive = 1
    ORDER BY LastName, FirstName;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpsertInstructor
    @InstructorID INT = NULL,
    @EmployeeNo   NVARCHAR(20),
    @FirstName    NVARCHAR(50),
    @MiddleName   NVARCHAR(50) = NULL,
    @LastName     NVARCHAR(50),
    @Email        NVARCHAR(100) = NULL,
    @ContactNo    NVARCHAR(20) = NULL,
    @Department   NVARCHAR(100) = NULL,
    @IsActive     BIT = 1,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @EmployeeNo = NULLIF(LTRIM(RTRIM(@EmployeeNo)), '');
    SET @FirstName  = NULLIF(LTRIM(RTRIM(@FirstName)), '');
    SET @LastName   = NULLIF(LTRIM(RTRIM(@LastName)), '');
    SET @MiddleName = NULLIF(LTRIM(RTRIM(@MiddleName)), '');
    SET @Email      = NULLIF(LTRIM(RTRIM(@Email)), '');
    SET @ContactNo  = NULLIF(LTRIM(RTRIM(@ContactNo)), '');
    SET @Department = NULLIF(LTRIM(RTRIM(@Department)), '');

    IF @EmployeeNo IS NULL
        THROW 50000, 'Employee number is required.', 1;

    IF @FirstName IS NULL
        THROW 50000, 'First name is required.', 1;

    IF @LastName IS NULL
        THROW 50000, 'Last name is required.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Instructors
        WHERE EmployeeNo = @EmployeeNo
          AND (@InstructorID IS NULL OR InstructorID <> @InstructorID)
    )
        THROW 50000, 'Employee number already exists.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @InstructorID IS NULL
        BEGIN
            INSERT dbo.Instructors
                (EmployeeNo, FirstName, MiddleName, LastName, Email, ContactNo, Department, IsActive)
            VALUES
                (@EmployeeNo, @FirstName, @MiddleName, @LastName, @Email, @ContactNo, @Department, @IsActive);

            SET @InstructorID = SCOPE_IDENTITY();

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'CREATE', 'Instructor', @InstructorID,
                    CONCAT('Created instructor: ', @FirstName, ' ', @LastName));
        END
        ELSE
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE InstructorID = @InstructorID)
                THROW 50000, 'Instructor not found.', 1;

            UPDATE dbo.Instructors
            SET EmployeeNo = @EmployeeNo,
                FirstName  = @FirstName,
                MiddleName = @MiddleName,
                LastName   = @LastName,
                Email      = @Email,
                ContactNo  = @ContactNo,
                Department = @Department,
                IsActive   = @IsActive
            WHERE InstructorID = @InstructorID;

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'UPDATE', 'Instructor', @InstructorID,
                    CONCAT('Updated instructor: ', @FirstName, ' ', @LastName));
        END

        COMMIT TRANSACTION;

        SELECT @InstructorID AS InstructorID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


/* ============================================================
   SUBJECTS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetSubjects
    @ProgramID     INT = NULL,
    @YearLevelID   INT = NULL,
    @SemesterID    INT = NULL,
    @IncludeInactive BIT = 0,
    @Search        NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sub.SubjectID,
        sub.SubjectCode,
        sub.SubjectTitle,
        sub.Units,
        sub.LectureHours,
        sub.LabHours,
        sub.ProgramID,
        p.ProgramCode,
        p.ProgramName,
        sub.YearLevelID,
        yl.YearLevelName,
        sub.SemesterID,
        sem.SemesterName,
        sub.IsActive,
        sub.CreatedAt
    FROM dbo.Subjects sub
    LEFT JOIN dbo.Programs p     ON p.ProgramID = sub.ProgramID
    INNER JOIN dbo.YearLevels yl ON yl.YearLevelID = sub.YearLevelID
    INNER JOIN dbo.Semesters sem ON sem.SemesterID = sub.SemesterID
    WHERE (@IncludeInactive = 1 OR sub.IsActive = 1)
      AND (@ProgramID IS NULL OR sub.ProgramID = @ProgramID OR sub.ProgramID IS NULL)
      AND (@YearLevelID IS NULL OR sub.YearLevelID = @YearLevelID)
      AND (@SemesterID IS NULL OR sub.SemesterID = @SemesterID)
      AND (@Search IS NULL
           OR sub.SubjectCode LIKE '%' + @Search + '%'
           OR sub.SubjectTitle LIKE '%' + @Search + '%')
    ORDER BY sub.SubjectCode;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpsertSubject
    @SubjectID    INT = NULL,
    @SubjectCode  NVARCHAR(20),
    @SubjectTitle NVARCHAR(150),
    @Units        DECIMAL(4,1) = 3.0,
    @LectureHours DECIMAL(4,1) = 0,
    @LabHours     DECIMAL(4,1) = 0,
    @ProgramID    INT = NULL,
    @YearLevelID  INT,
    @SemesterID   INT,
    @IsActive     BIT = 1,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @SubjectCode  = NULLIF(LTRIM(RTRIM(@SubjectCode)), '');
    SET @SubjectTitle = NULLIF(LTRIM(RTRIM(@SubjectTitle)), '');

    IF @SubjectCode IS NULL
        THROW 50000, 'Subject code is required.', 1;

    IF @SubjectTitle IS NULL
        THROW 50000, 'Subject title is required.', 1;

    IF @Units IS NULL OR @Units <= 0 OR @Units > 12
        THROW 50000, 'Units must be greater than 0 and at most 12.', 1;

    IF @LectureHours IS NULL OR @LectureHours < 0 OR @LabHours IS NULL OR @LabHours < 0
        THROW 50000, 'Lecture and lab hours cannot be negative.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelID = @YearLevelID)
        THROW 50000, 'Invalid year level.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Semesters WHERE SemesterID = @SemesterID)
        THROW 50000, 'Invalid semester.', 1;

    IF @ProgramID IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramID = @ProgramID)
        THROW 50000, 'Invalid program.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Subjects
        WHERE SubjectCode = @SubjectCode
          AND (@SubjectID IS NULL OR SubjectID <> @SubjectID)
    )
        THROW 50000, 'Subject code already exists.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @SubjectID IS NULL
        BEGIN
            INSERT dbo.Subjects
                (SubjectCode, SubjectTitle, Units, LectureHours, LabHours,
                 ProgramID, YearLevelID, SemesterID, IsActive)
            VALUES
                (@SubjectCode, @SubjectTitle, @Units, @LectureHours, @LabHours,
                 @ProgramID, @YearLevelID, @SemesterID, @IsActive);

            SET @SubjectID = SCOPE_IDENTITY();

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'CREATE', 'Subject', @SubjectID,
                    CONCAT('Created subject: ', @SubjectCode, ' - ', @SubjectTitle));
        END
        ELSE
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectID = @SubjectID)
                THROW 50000, 'Subject not found.', 1;

            UPDATE dbo.Subjects
            SET SubjectCode  = @SubjectCode,
                SubjectTitle = @SubjectTitle,
                Units        = @Units,
                LectureHours = @LectureHours,
                LabHours     = @LabHours,
                ProgramID    = @ProgramID,
                YearLevelID  = @YearLevelID,
                SemesterID   = @SemesterID,
                IsActive     = @IsActive
            WHERE SubjectID = @SubjectID;

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'UPDATE', 'Subject', @SubjectID,
                    CONCAT('Updated subject: ', @SubjectCode, ' - ', @SubjectTitle));
        END

        COMMIT TRANSACTION;

        SELECT @SubjectID AS SubjectID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


/* ============================================================
   SECTIONS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetSections
    @TermID          INT = NULL,
    @SubjectID       INT = NULL,
    @InstructorID    INT = NULL,
    @IncludeInactive BIT = 0,
    @Search          NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sec.SectionID,
        sec.SectionCode,
        sec.SubjectID,
        sub.SubjectCode,
        sub.SubjectTitle,
        sub.Units,
        sec.TermID,
        t.SchoolYear,
        sem.SemesterName,
        sec.InstructorID,
        i.EmployeeNo,
        CASE WHEN i.InstructorID IS NULL THEN NULL
             ELSE CONCAT(i.FirstName, ' ', ISNULL(NULLIF(i.MiddleName, '') + ' ', ''), i.LastName)
        END AS InstructorName,
        sec.Capacity,
        (SELECT COUNT(*)
         FROM dbo.EnrollmentSubjects es
         WHERE es.SectionID = sec.SectionID
           AND es.Status IN ('Enrolled', 'Completed')) AS EnrolledCount,
        sec.IsActive,
        sec.CreatedAt
    FROM dbo.Sections sec
    INNER JOIN dbo.Subjects sub       ON sub.SubjectID = sec.SubjectID
    INNER JOIN dbo.AcademicTerms t    ON t.TermID = sec.TermID
    INNER JOIN dbo.Semesters sem      ON sem.SemesterID = t.SemesterID
    LEFT JOIN dbo.Instructors i       ON i.InstructorID = sec.InstructorID
    WHERE (@IncludeInactive = 1 OR sec.IsActive = 1)
      AND (@TermID IS NULL OR sec.TermID = @TermID)
      AND (@SubjectID IS NULL OR sec.SubjectID = @SubjectID)
      AND (@InstructorID IS NULL OR sec.InstructorID = @InstructorID)
      AND (@Search IS NULL
           OR sec.SectionCode LIKE '%' + @Search + '%'
           OR sub.SubjectCode LIKE '%' + @Search + '%'
           OR sub.SubjectTitle LIKE '%' + @Search + '%')
    ORDER BY t.SchoolYear DESC, sem.SortOrder DESC, sub.SubjectCode, sec.SectionCode;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpsertSection
    @SectionID    INT = NULL,
    @SectionCode  NVARCHAR(30),
    @SubjectID    INT,
    @TermID       INT,
    @InstructorID INT = NULL,
    @Capacity     INT = 40,
    @IsActive     BIT = 1,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @SectionCode = NULLIF(LTRIM(RTRIM(@SectionCode)), '');

    IF @SectionCode IS NULL
        THROW 50000, 'Section code is required.', 1;

    IF @Capacity IS NULL OR @Capacity <= 0
        THROW 50000, 'Capacity must be greater than zero.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Subjects WHERE SubjectID = @SubjectID)
        THROW 50000, 'Invalid subject.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE TermID = @TermID)
        THROW 50000, 'Invalid academic term.', 1;

    IF @InstructorID IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE InstructorID = @InstructorID)
        THROW 50000, 'Invalid instructor.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Sections
        WHERE TermID = @TermID
          AND SectionCode = @SectionCode
          AND (@SectionID IS NULL OR SectionID <> @SectionID)
    )
        THROW 50000, 'Section code already exists for this term.', 1;

    IF @SectionID IS NOT NULL
    BEGIN
        DECLARE @CurrentEnrolled INT =
        (
            SELECT COUNT(*)
            FROM dbo.EnrollmentSubjects
            WHERE SectionID = @SectionID
              AND Status IN ('Enrolled', 'Completed')
        );

        IF @Capacity < @CurrentEnrolled
            THROW 50000, 'Capacity cannot be less than the number of currently enrolled students.', 1;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @SectionID IS NULL
        BEGIN
            INSERT dbo.Sections
                (SectionCode, SubjectID, TermID, InstructorID, Capacity, IsActive)
            VALUES
                (@SectionCode, @SubjectID, @TermID, @InstructorID, @Capacity, @IsActive);

            SET @SectionID = SCOPE_IDENTITY();

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'CREATE', 'Section', @SectionID,
                    CONCAT('Created section: ', @SectionCode));
        END
        ELSE
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE SectionID = @SectionID)
                THROW 50000, 'Section not found.', 1;

            UPDATE dbo.Sections
            SET SectionCode  = @SectionCode,
                SubjectID    = @SubjectID,
                TermID       = @TermID,
                InstructorID = @InstructorID,
                Capacity     = @Capacity,
                IsActive     = @IsActive
            WHERE SectionID = @SectionID;

            INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
            VALUES (@ActorUserID, 'UPDATE', 'Section', @SectionID,
                    CONCAT('Updated section: ', @SectionCode));
        END

        COMMIT TRANSACTION;

        SELECT @SectionID AS SectionID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetSectionSchedules
    @SectionID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ScheduleID,
        SectionID,
        DayOfWeek,
        CASE DayOfWeek
            WHEN 1 THEN 'Monday'
            WHEN 2 THEN 'Tuesday'
            WHEN 3 THEN 'Wednesday'
            WHEN 4 THEN 'Thursday'
            WHEN 5 THEN 'Friday'
            WHEN 6 THEN 'Saturday'
            WHEN 7 THEN 'Sunday'
        END AS DayName,
        StartTime,
        EndTime,
        Room
    FROM dbo.SectionSchedules
    WHERE SectionID = @SectionID
    ORDER BY DayOfWeek, StartTime;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_AddSectionSchedule
    @SectionID   INT,
    @DayOfWeek   TINYINT,
    @StartTime   TIME(0),
    @EndTime     TIME(0),
    @Room        NVARCHAR(30) = NULL,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Room = NULLIF(LTRIM(RTRIM(@Room)), '');

    IF NOT EXISTS (SELECT 1 FROM dbo.Sections WHERE SectionID = @SectionID)
        THROW 50000, 'Section not found.', 1;

    IF @DayOfWeek IS NULL OR @DayOfWeek NOT BETWEEN 1 AND 7
        THROW 50000, 'Day of week must be between 1 (Monday) and 7 (Sunday).', 1;

    IF @StartTime IS NULL OR @EndTime IS NULL OR @EndTime <= @StartTime
        THROW 50000, 'End time must be after start time.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.SectionSchedules
        WHERE SectionID = @SectionID
          AND DayOfWeek = @DayOfWeek
          AND (@StartTime < EndTime AND @EndTime > StartTime)
    )
        THROW 50000, 'This section already has an overlapping schedule.', 1;

    IF @Room IS NOT NULL
       AND EXISTS
       (
           SELECT 1
           FROM dbo.SectionSchedules ss
           INNER JOIN dbo.Sections s1 ON s1.SectionID = ss.SectionID
           INNER JOIN dbo.Sections s2 ON s2.SectionID = @SectionID
           WHERE ss.Room = @Room
             AND ss.DayOfWeek = @DayOfWeek
             AND s1.TermID = s2.TermID
             AND (@StartTime < ss.EndTime AND @EndTime > ss.StartTime)
       )
        THROW 50000, 'The room is already booked at that time.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.SectionSchedules ss
        INNER JOIN dbo.Sections s1 ON s1.SectionID = ss.SectionID
        INNER JOIN dbo.Sections s2 ON s2.SectionID = @SectionID
        WHERE s1.TermID = s2.TermID
          AND s1.InstructorID IS NOT NULL
          AND s1.InstructorID = s2.InstructorID
          AND ss.DayOfWeek = @DayOfWeek
          AND (@StartTime < ss.EndTime AND @EndTime > ss.StartTime)
    )
        THROW 50000, 'The instructor is already booked at that time.', 1;

    INSERT dbo.SectionSchedules (SectionID, DayOfWeek, StartTime, EndTime, Room)
    VALUES (@SectionID, @DayOfWeek, @StartTime, @EndTime, @Room);

    DECLARE @ScheduleID INT = SCOPE_IDENTITY();

    INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
    VALUES (@ActorUserID, 'CREATE', 'SectionSchedule', @ScheduleID,
            CONCAT('Added schedule to section ', @SectionID));

    SELECT @ScheduleID AS ScheduleID, 'Success' AS Result;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteSectionSchedule
    @ScheduleID  INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @SectionID INT;

    SELECT @SectionID = SectionID
    FROM dbo.SectionSchedules
    WHERE ScheduleID = @ScheduleID;

    IF @SectionID IS NULL
        THROW 50000, 'Schedule not found.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE dbo.SectionSchedules WHERE ScheduleID = @ScheduleID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'SectionSchedule', @ScheduleID,
                CONCAT('Deleted schedule from section ', @SectionID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


/* ============================================================
   STUDENTS
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_CreateStudent
    @StudentNo       NVARCHAR(20) = NULL,
    @StudentIdNumber NVARCHAR(30) = NULL,
    @FirstName       NVARCHAR(50),
    @MiddleName      NVARCHAR(50) = NULL,
    @LastName        NVARCHAR(50),
    @Sex             CHAR(1),
    @BirthDate       DATE = NULL,
    @Address         NVARCHAR(255) = NULL,
    @ContactNo       NVARCHAR(20) = NULL,
    @Email           NVARCHAR(100) = NULL,
    @ProgramID       INT,
    @YearLevelID     INT,
    @StudentStatusID INT,
    @DateAdmitted    DATE = NULL,
    @ActorUserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @StudentNo       = NULLIF(LTRIM(RTRIM(@StudentNo)), '');
    SET @StudentIdNumber = NULLIF(LTRIM(RTRIM(@StudentIdNumber)), '');
    SET @FirstName       = NULLIF(LTRIM(RTRIM(@FirstName)), '');
    SET @MiddleName      = NULLIF(LTRIM(RTRIM(@MiddleName)), '');
    SET @LastName        = NULLIF(LTRIM(RTRIM(@LastName)), '');
    SET @Address         = NULLIF(LTRIM(RTRIM(@Address)), '');
    SET @ContactNo       = NULLIF(LTRIM(RTRIM(@ContactNo)), '');
    SET @Email           = NULLIF(LTRIM(RTRIM(@Email)), '');

    DECLARE @CanEditStudentId BIT = CASE
        WHEN EXISTS (
            SELECT 1
            FROM dbo.Users
            WHERE UserID = @ActorUserID
              AND Role = 'Admin'
              AND IsActive = 1)
        THEN 1
        ELSE 0
    END;

    IF @CanEditStudentId = 0
        SET @StudentIdNumber = NULL;

    IF @StudentIdNumber IS NOT NULL AND LEN(@StudentIdNumber) > 30
        THROW 50000, 'Student ID must be 30 characters or fewer.', 1;

    IF @FirstName IS NULL
        THROW 50000, 'First name is required.', 1;

    IF @LastName IS NULL
        THROW 50000, 'Last name is required.', 1;

    IF @Sex IS NULL OR @Sex NOT IN ('M', 'F')
        THROW 50000, 'Sex must be M or F.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramID = @ProgramID)
        THROW 50000, 'Invalid program.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelID = @YearLevelID)
        THROW 50000, 'Invalid year level.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StudentStatusID = @StudentStatusID)
        THROW 50000, 'Invalid student status.', 1;

    IF @StudentNo IS NOT NULL
       AND EXISTS (SELECT 1 FROM dbo.Students WHERE StudentNo = @StudentNo)
        THROW 50000, 'Student number already exists.', 1;

    IF @StudentIdNumber IS NOT NULL
       AND EXISTS (SELECT 1 FROM dbo.Students WHERE StudentIdNumber = @StudentIdNumber)
        THROW 50000, 'Student ID already exists.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @StudentNo IS NULL
        BEGIN
            DECLARE @NextNo INT = NEXT VALUE FOR dbo.StudentNoSequence;

            SET @StudentNo = CONCAT(
                'STU-',
                YEAR(SYSDATETIME()),
                '-',
                RIGHT('0000' + CAST(@NextNo AS NVARCHAR(10)), 4)
            );
        END

        INSERT dbo.Students
            (StudentNo, StudentIdNumber, FirstName, MiddleName, LastName, Sex, BirthDate,
             Address, ContactNo, Email, ProgramID, YearLevelID,
             StudentStatusID, DateAdmitted)
        VALUES
            (@StudentNo, @StudentIdNumber, @FirstName, @MiddleName, @LastName, @Sex, @BirthDate,
             @Address, @ContactNo, @Email, @ProgramID, @YearLevelID,
             @StudentStatusID, ISNULL(@DateAdmitted, CAST(SYSDATETIME() AS DATE)));

        DECLARE @StudentID INT = SCOPE_IDENTITY();

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'CREATE', 'Student', @StudentID,
                CONCAT('Created student: ', @StudentNo, ' - ', @FirstName, ' ', @LastName));

        COMMIT TRANSACTION;

        SELECT @StudentID AS StudentID, @StudentNo AS StudentNo, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpdateStudent
    @StudentID       INT,
    @StudentIdNumber NVARCHAR(30) = NULL,
    @FirstName       NVARCHAR(50),
    @MiddleName      NVARCHAR(50) = NULL,
    @LastName        NVARCHAR(50),
    @Sex             CHAR(1),
    @BirthDate       DATE = NULL,
    @Address         NVARCHAR(255) = NULL,
    @ContactNo       NVARCHAR(20) = NULL,
    @Email           NVARCHAR(100) = NULL,
    @ProgramID       INT,
    @YearLevelID     INT,
    @StudentStatusID INT,
    @DateAdmitted    DATE = NULL,
    @ActorUserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @StudentIdNumber = NULLIF(LTRIM(RTRIM(@StudentIdNumber)), '');
    SET @FirstName       = NULLIF(LTRIM(RTRIM(@FirstName)), '');
    SET @MiddleName      = NULLIF(LTRIM(RTRIM(@MiddleName)), '');
    SET @LastName        = NULLIF(LTRIM(RTRIM(@LastName)), '');
    SET @Address         = NULLIF(LTRIM(RTRIM(@Address)), '');
    SET @ContactNo       = NULLIF(LTRIM(RTRIM(@ContactNo)), '');
    SET @Email           = NULLIF(LTRIM(RTRIM(@Email)), '');

    DECLARE @CanEditStudentId BIT = CASE
        WHEN EXISTS (
            SELECT 1
            FROM dbo.Users
            WHERE UserID = @ActorUserID
              AND Role = 'Admin'
              AND IsActive = 1)
        THEN 1
        ELSE 0
    END;

    IF @CanEditStudentId = 0
        SET @StudentIdNumber = NULL;

    IF @StudentIdNumber IS NOT NULL AND LEN(@StudentIdNumber) > 30
        THROW 50000, 'Student ID must be 30 characters or fewer.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentID = @StudentID)
        THROW 50000, 'Student not found.', 1;

    IF @FirstName IS NULL
        THROW 50000, 'First name is required.', 1;

    IF @LastName IS NULL
        THROW 50000, 'Last name is required.', 1;

    IF @Sex IS NULL OR @Sex NOT IN ('M', 'F')
        THROW 50000, 'Sex must be M or F.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Programs WHERE ProgramID = @ProgramID)
        THROW 50000, 'Invalid program.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.YearLevels WHERE YearLevelID = @YearLevelID)
        THROW 50000, 'Invalid year level.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StudentStatusID = @StudentStatusID)
        THROW 50000, 'Invalid student status.', 1;

    IF @CanEditStudentId = 1
       AND @StudentIdNumber IS NOT NULL
       AND EXISTS (
            SELECT 1
            FROM dbo.Students
            WHERE StudentIdNumber = @StudentIdNumber
              AND StudentID <> @StudentID)
        THROW 50000, 'Student ID already exists.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Students
        SET FirstName       = @FirstName,
            MiddleName      = @MiddleName,
            LastName        = @LastName,
            Sex             = @Sex,
            BirthDate       = @BirthDate,
            Address         = @Address,
            ContactNo       = @ContactNo,
            Email           = @Email,
            ProgramID       = @ProgramID,
            YearLevelID     = @YearLevelID,
            StudentStatusID = @StudentStatusID,
            StudentIdNumber = CASE WHEN @CanEditStudentId = 1
                                   THEN @StudentIdNumber
                                   ELSE StudentIdNumber
                              END,
            DateAdmitted    = ISNULL(@DateAdmitted, DateAdmitted),
            UpdatedAt       = SYSDATETIME()
        WHERE StudentID = @StudentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'UPDATE', 'Student', @StudentID,
                CONCAT('Updated student: ', @FirstName, ' ', @LastName));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_SetStudentStatus
    @StudentID       INT,
    @StudentStatusID INT,
    @ActorUserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentID = @StudentID)
        THROW 50000, 'Student not found.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.StudentStatuses WHERE StudentStatusID = @StudentStatusID)
        THROW 50000, 'Invalid student status.', 1;

    DECLARE @StatusName NVARCHAR(20);

    SELECT @StatusName = StatusName
    FROM dbo.StudentStatuses
    WHERE StudentStatusID = @StudentStatusID;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Students
        SET StudentStatusID = @StudentStatusID,
            UpdatedAt = SYSDATETIME()
        WHERE StudentID = @StudentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'STATUS_CHANGE', 'Student', @StudentID,
                CONCAT('Changed student status to: ', @StatusName));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetStudentByID
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.StudentID,
        s.StudentNo,
        s.StudentIdNumber,
        s.FirstName,
        s.MiddleName,
        s.LastName,
        CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS FullName,
        s.Sex,
        s.BirthDate,
        s.Address,
        s.ContactNo,
        s.Email,
        s.ProgramID,
        p.ProgramCode,
        p.ProgramName,
        s.YearLevelID,
        yl.YearLevelName,
        s.StudentStatusID,
        st.StatusName,
        s.DateAdmitted,
        s.CreatedAt,
        s.UpdatedAt
    FROM dbo.Students s
    INNER JOIN dbo.Programs p       ON p.ProgramID = s.ProgramID
    INNER JOIN dbo.YearLevels yl    ON yl.YearLevelID = s.YearLevelID
    INNER JOIN dbo.StudentStatuses st ON st.StudentStatusID = s.StudentStatusID
    WHERE s.StudentID = @StudentID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetStudents
    @Search          NVARCHAR(100) = NULL,
    @ProgramID       INT = NULL,
    @YearLevelID     INT = NULL,
    @StudentStatusID INT = NULL,
    @PageNumber      INT = 1,
    @PageSize        INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 20;
    IF @PageSize > 200 SET @PageSize = 200;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT
        s.StudentID,
        s.StudentNo,
        s.StudentIdNumber,
        s.FirstName,
        s.MiddleName,
        s.LastName,
        CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS FullName,
        s.Sex,
        s.Email,
        s.ContactNo,
        s.ProgramID,
        p.ProgramCode,
        p.ProgramName,
        s.YearLevelID,
        yl.YearLevelName,
        s.StudentStatusID,
        st.StatusName,
        s.DateAdmitted,
        COUNT(*) OVER() AS TotalCount
    FROM dbo.Students s
    INNER JOIN dbo.Programs p        ON p.ProgramID = s.ProgramID
    INNER JOIN dbo.YearLevels yl     ON yl.YearLevelID = s.YearLevelID
    INNER JOIN dbo.StudentStatuses st ON st.StudentStatusID = s.StudentStatusID
    WHERE (@Search IS NULL
           OR s.StudentNo LIKE '%' + @Search + '%'
           OR s.StudentIdNumber LIKE '%' + @Search + '%'
           OR s.FirstName LIKE '%' + @Search + '%'
           OR s.LastName LIKE '%' + @Search + '%'
           OR s.Email LIKE '%' + @Search + '%')
      AND (@ProgramID IS NULL OR s.ProgramID = @ProgramID)
      AND (@YearLevelID IS NULL OR s.YearLevelID = @YearLevelID)
      AND (@StudentStatusID IS NULL OR s.StudentStatusID = @StudentStatusID)
    ORDER BY s.LastName, s.FirstName, s.StudentNo
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetStudentEnrollments
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.EnrollmentID,
        e.StudentID,
        e.TermID,
        t.SchoolYear,
        sem.SemesterName,
        CONCAT(t.SchoolYear, ' - ', sem.SemesterName) AS TermName,
        e.EnrollmentDate,
        e.EnrollmentStatusID,
        es.StatusName,
        e.TotalUnits,
        e.Remarks,
        e.CreatedAt,
        e.UpdatedAt
    FROM dbo.Enrollments e
    INNER JOIN dbo.AcademicTerms t     ON t.TermID = e.TermID
    INNER JOIN dbo.Semesters sem       ON sem.SemesterID = t.SemesterID
    INNER JOIN dbo.EnrollmentStatuses es ON es.EnrollmentStatusID = e.EnrollmentStatusID
    WHERE e.StudentID = @StudentID
    ORDER BY t.SchoolYear DESC, sem.SortOrder DESC;
END
GO


/* ============================================================
   ENROLLMENT
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_RecalculateEnrollmentUnits
    @EnrollmentID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE e
    SET TotalUnits = ISNULL(x.TotalUnits, 0),
        UpdatedAt  = SYSDATETIME()
    FROM dbo.Enrollments e
    OUTER APPLY
    (
        SELECT SUM(sub.Units) AS TotalUnits
        FROM dbo.EnrollmentSubjects es
        INNER JOIN dbo.Sections sec ON sec.SectionID = es.SectionID
        INNER JOIN dbo.Subjects sub ON sub.SubjectID = sec.SubjectID
        WHERE es.EnrollmentID = e.EnrollmentID
          AND es.Status IN ('Enrolled', 'Completed')
    ) x
    WHERE e.EnrollmentID = @EnrollmentID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_CreateEnrollment
    @StudentID  INT,
    @TermID     INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE StudentID = @StudentID)
        THROW 50000, 'Student not found.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.Students s
        INNER JOIN dbo.StudentStatuses st ON st.StudentStatusID = s.StudentStatusID
        WHERE s.StudentID = @StudentID
          AND st.StatusName = 'Active'
    )
        THROW 50000, 'Only active students can be enrolled.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE TermID = @TermID)
        THROW 50000, 'Academic term not found.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Enrollments WHERE StudentID = @StudentID AND TermID = @TermID)
        THROW 50000, 'The student already has an enrollment for this term.', 1;

    DECLARE @PendingStatusID INT;

    SELECT @PendingStatusID = EnrollmentStatusID
    FROM dbo.EnrollmentStatuses
    WHERE StatusName = 'Pending';

    IF @PendingStatusID IS NULL
        THROW 50000, 'Pending enrollment status is missing.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT dbo.Enrollments
            (StudentID, TermID, EnrollmentStatusID, CreatedByUserID)
        VALUES
            (@StudentID, @TermID, @PendingStatusID, @ActorUserID);

        DECLARE @EnrollmentID INT = SCOPE_IDENTITY();

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'CREATE', 'Enrollment', @EnrollmentID,
                CONCAT('Created enrollment for student ', @StudentID, ' in term ', @TermID));

        COMMIT TRANSACTION;

        SELECT @EnrollmentID AS EnrollmentID, 'Pending' AS Status, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_AddEnrollmentSubject
    @EnrollmentID INT,
    @SectionID    INT,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @StudentID         INT;
    DECLARE @TermID            INT;
    DECLARE @EnrollmentStatusID INT;
    DECLARE @SectionTermID     INT;
    DECLARE @SubjectID         INT;
    DECLARE @Capacity          INT;
    DECLARE @IsActive          BIT;
    DECLARE @SubjectCode       NVARCHAR(20);
    DECLARE @EnrolledCount     INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @StudentID = StudentID,
            @TermID = TermID,
            @EnrollmentStatusID = EnrollmentStatusID
        FROM dbo.Enrollments WITH (UPDLOCK, HOLDLOCK)
        WHERE EnrollmentID = @EnrollmentID;

        IF @StudentID IS NULL
            THROW 50000, 'Enrollment not found.', 1;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.EnrollmentStatuses
            WHERE EnrollmentStatusID = @EnrollmentStatusID
              AND StatusName IN ('Pending', 'Enrolled')
        )
            THROW 50000, 'Only pending or enrolled enrollments can be modified.', 1;

        SELECT
            @SectionTermID = sec.TermID,
            @SubjectID = sec.SubjectID,
            @Capacity = sec.Capacity,
            @IsActive = sec.IsActive
        FROM dbo.Sections sec WITH (UPDLOCK, HOLDLOCK)
        WHERE sec.SectionID = @SectionID;

        IF @SectionTermID IS NULL
            THROW 50000, 'Section not found.', 1;

        IF @IsActive = 0
            THROW 50000, 'The section is inactive.', 1;

        IF @SectionTermID <> @TermID
            THROW 50000, 'The section does not belong to the enrollment term.', 1;

        IF EXISTS
        (
            SELECT 1
            FROM dbo.EnrollmentSubjects
            WHERE EnrollmentID = @EnrollmentID
              AND SectionID = @SectionID
        )
            THROW 50000, 'The student is already enrolled in this section.', 1;

        IF EXISTS
        (
            SELECT 1
            FROM dbo.EnrollmentSubjects es
            INNER JOIN dbo.Sections sec2 ON sec2.SectionID = es.SectionID
            WHERE es.EnrollmentID = @EnrollmentID
              AND es.Status IN ('Enrolled', 'Completed')
              AND sec2.SubjectID = @SubjectID
        )
            THROW 50000, 'The student is already enrolled in this subject for the term.', 1;

        SELECT @EnrolledCount = COUNT(*)
        FROM dbo.EnrollmentSubjects
        WHERE SectionID = @SectionID
          AND Status IN ('Enrolled', 'Completed');

        IF @EnrolledCount >= @Capacity
            THROW 50000, 'The section is already full.', 1;

        SELECT @SubjectCode = SubjectCode
        FROM dbo.Subjects
        WHERE SubjectID = @SubjectID;

        INSERT dbo.EnrollmentSubjects (EnrollmentID, SectionID, Status)
        VALUES (@EnrollmentID, @SectionID, 'Enrolled');

        DECLARE @EnrollmentSubjectID INT = SCOPE_IDENTITY();

        EXEC dbo.sp_RecalculateEnrollmentUnits @EnrollmentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'ENROLL_SUBJECT', 'EnrollmentSubject', @EnrollmentSubjectID,
                CONCAT('Added subject ', @SubjectCode, ' to enrollment ', @EnrollmentID));

        COMMIT TRANSACTION;

        SELECT @EnrollmentSubjectID AS EnrollmentSubjectID, 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_RemoveEnrollmentSubject
    @EnrollmentSubjectID INT,
    @ActorUserID         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EnrollmentID  INT;
    DECLARE @CurrentStatus NVARCHAR(15);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @EnrollmentID = EnrollmentID,
            @CurrentStatus = Status
        FROM dbo.EnrollmentSubjects WITH (UPDLOCK, HOLDLOCK)
        WHERE EnrollmentSubjectID = @EnrollmentSubjectID;

        IF @EnrollmentID IS NULL
            THROW 50000, 'Enrollment subject not found.', 1;

        IF @CurrentStatus = 'Dropped'
            THROW 50000, 'The subject is already dropped.', 1;

        IF @CurrentStatus = 'Completed'
            THROW 50000, 'Completed subjects cannot be dropped.', 1;

        UPDATE dbo.EnrollmentSubjects
        SET Status = 'Dropped',
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentSubjectID = @EnrollmentSubjectID;

        EXEC dbo.sp_RecalculateEnrollmentUnits @EnrollmentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DROP_SUBJECT', 'EnrollmentSubject', @EnrollmentSubjectID,
                CONCAT('Dropped subject from enrollment ', @EnrollmentID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_SubmitEnrollment
    @EnrollmentID INT,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EnrolledStatusID INT;
    DECLARE @CurrentStatus    NVARCHAR(20);
    DECLARE @SubjectCount     INT;

    SELECT @EnrolledStatusID = EnrollmentStatusID
    FROM dbo.EnrollmentStatuses
    WHERE StatusName = 'Enrolled';

    IF @EnrolledStatusID IS NULL
        THROW 50000, 'Enrolled status is missing.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @CurrentStatus = st.StatusName
        FROM dbo.Enrollments e
        INNER JOIN dbo.EnrollmentStatuses st ON st.EnrollmentStatusID = e.EnrollmentStatusID
        WHERE e.EnrollmentID = @EnrollmentID;

        IF @CurrentStatus IS NULL
            THROW 50000, 'Enrollment not found.', 1;

        IF @CurrentStatus <> 'Pending'
            THROW 50000, 'Only pending enrollments can be submitted.', 1;

        SELECT @SubjectCount = COUNT(*)
        FROM dbo.EnrollmentSubjects
        WHERE EnrollmentID = @EnrollmentID
          AND Status = 'Enrolled';

        IF @SubjectCount = 0
            THROW 50000, 'Add at least one subject before submitting.', 1;

        UPDATE dbo.Enrollments
        SET EnrollmentStatusID = @EnrolledStatusID,
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentID = @EnrollmentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'SUBMIT_ENROLLMENT', 'Enrollment', @EnrollmentID,
                CONCAT('Submitted enrollment ', @EnrollmentID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DropEnrollment
    @EnrollmentID INT,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @DroppedStatusID INT;
    DECLARE @CurrentStatus   NVARCHAR(20);

    SELECT @DroppedStatusID = EnrollmentStatusID
    FROM dbo.EnrollmentStatuses
    WHERE StatusName = 'Dropped';

    IF @DroppedStatusID IS NULL
        THROW 50000, 'Dropped status is missing.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @CurrentStatus = st.StatusName
        FROM dbo.Enrollments e
        INNER JOIN dbo.EnrollmentStatuses st ON st.EnrollmentStatusID = e.EnrollmentStatusID
        WHERE e.EnrollmentID = @EnrollmentID;

        IF @CurrentStatus IS NULL
            THROW 50000, 'Enrollment not found.', 1;

        IF @CurrentStatus = 'Completed'
            THROW 50000, 'Completed enrollments cannot be dropped.', 1;

        IF @CurrentStatus = 'Dropped'
            THROW 50000, 'The enrollment is already dropped.', 1;

        UPDATE dbo.Enrollments
        SET EnrollmentStatusID = @DroppedStatusID,
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentID = @EnrollmentID;

        UPDATE dbo.EnrollmentSubjects
        SET Status = 'Dropped',
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentID = @EnrollmentID
          AND Status = 'Enrolled';

        EXEC dbo.sp_RecalculateEnrollmentUnits @EnrollmentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DROP_ENROLLMENT', 'Enrollment', @EnrollmentID,
                CONCAT('Dropped enrollment ', @EnrollmentID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_SetEnrollmentSubjectGrade
    @EnrollmentSubjectID INT,
    @Grade               DECIMAL(5,2) = NULL,
    @ActorUserID         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EnrollmentID   INT;
    DECLARE @CurrentStatus  NVARCHAR(15);
    DECLARE @EnrollmentStatus NVARCHAR(20);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @EnrollmentID = es.EnrollmentID,
            @CurrentStatus = es.Status
        FROM dbo.EnrollmentSubjects es WITH (UPDLOCK, HOLDLOCK)
        WHERE es.EnrollmentSubjectID = @EnrollmentSubjectID;

        IF @EnrollmentID IS NULL
            THROW 50000, 'Enrollment subject not found.', 1;

        IF @CurrentStatus = 'Dropped'
            THROW 50000, 'Cannot grade a dropped subject.', 1;

        SELECT @EnrollmentStatus = st.StatusName
        FROM dbo.Enrollments e
        INNER JOIN dbo.EnrollmentStatuses st ON st.EnrollmentStatusID = e.EnrollmentStatusID
        WHERE e.EnrollmentID = @EnrollmentID;

        IF @EnrollmentStatus IS NULL
            OR @EnrollmentStatus NOT IN ('Enrolled', 'Completed')
            THROW 50000, 'Grades can only be posted for enrolled or completed enrollments.', 1;

        IF @Grade IS NOT NULL AND (@Grade < 0 OR @Grade > 100)
            THROW 50000, 'Grade must be between 0 and 100.', 1;

        UPDATE dbo.EnrollmentSubjects
        SET Grade = @Grade,
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentSubjectID = @EnrollmentSubjectID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'GRADE', 'EnrollmentSubject', @EnrollmentSubjectID,
                CONCAT('Posted grade for enrollment subject ', @EnrollmentSubjectID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_CompleteEnrollment
    @EnrollmentID INT,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CompletedStatusID INT;
    DECLARE @CurrentStatus     NVARCHAR(20);

    SELECT @CompletedStatusID = EnrollmentStatusID
    FROM dbo.EnrollmentStatuses
    WHERE StatusName = 'Completed';

    IF @CompletedStatusID IS NULL
        THROW 50000, 'Completed status is missing.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @CurrentStatus = st.StatusName
        FROM dbo.Enrollments e
        INNER JOIN dbo.EnrollmentStatuses st ON st.EnrollmentStatusID = e.EnrollmentStatusID
        WHERE e.EnrollmentID = @EnrollmentID;

        IF @CurrentStatus IS NULL
            THROW 50000, 'Enrollment not found.', 1;

        IF @CurrentStatus <> 'Enrolled'
            THROW 50000, 'Only enrolled enrollments can be completed.', 1;

        UPDATE dbo.Enrollments
        SET EnrollmentStatusID = @CompletedStatusID,
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentID = @EnrollmentID;

        UPDATE dbo.EnrollmentSubjects
        SET Status = 'Completed',
            UpdatedAt = SYSDATETIME()
        WHERE EnrollmentID = @EnrollmentID
          AND Status = 'Enrolled';

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'COMPLETE_ENROLLMENT', 'Enrollment', @EnrollmentID,
                CONCAT('Completed enrollment ', @EnrollmentID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetEnrollmentByID
    @EnrollmentID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.EnrollmentID,
        e.StudentID,
        s.StudentNo,
        CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS StudentName,
        s.ProgramID,
        p.ProgramCode,
        p.ProgramName,
        e.TermID,
        t.SchoolYear,
        sem.SemesterName,
        CONCAT(t.SchoolYear, ' - ', sem.SemesterName) AS TermName,
        e.EnrollmentDate,
        e.EnrollmentStatusID,
        est.StatusName,
        e.TotalUnits,
        e.Remarks,
        e.CreatedAt,
        e.UpdatedAt
    FROM dbo.Enrollments e
    INNER JOIN dbo.Students s          ON s.StudentID = e.StudentID
    INNER JOIN dbo.Programs p          ON p.ProgramID = s.ProgramID
    INNER JOIN dbo.AcademicTerms t     ON t.TermID = e.TermID
    INNER JOIN dbo.Semesters sem       ON sem.SemesterID = t.SemesterID
    INNER JOIN dbo.EnrollmentStatuses est ON est.EnrollmentStatusID = e.EnrollmentStatusID
    WHERE e.EnrollmentID = @EnrollmentID;

    SELECT
        es.EnrollmentSubjectID,
        es.SectionID,
        sec.SectionCode,
        sec.SubjectID,
        sub.SubjectCode,
        sub.SubjectTitle,
        sub.Units,
        sec.InstructorID,
        i.EmployeeNo,
        CASE WHEN i.InstructorID IS NULL THEN NULL
             ELSE CONCAT(i.FirstName, ' ', ISNULL(NULLIF(i.MiddleName, '') + ' ', ''), i.LastName)
        END AS InstructorName,
        es.Status,
        es.Grade,
        es.Remarks,
        es.CreatedAt,
        es.UpdatedAt
    FROM dbo.EnrollmentSubjects es
    INNER JOIN dbo.Sections sec       ON sec.SectionID = es.SectionID
    INNER JOIN dbo.Subjects sub       ON sub.SubjectID = sec.SubjectID
    LEFT JOIN dbo.Instructors i       ON i.InstructorID = sec.InstructorID
    WHERE es.EnrollmentID = @EnrollmentID
    ORDER BY sub.SubjectCode;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetEnrollments
    @TermID             INT = NULL,
    @StudentID          INT = NULL,
    @EnrollmentStatusID INT = NULL,
    @Search             NVARCHAR(100) = NULL,
    @PageNumber         INT = 1,
    @PageSize           INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 20;
    IF @PageSize > 200 SET @PageSize = 200;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT
        e.EnrollmentID,
        e.StudentID,
        s.StudentNo,
        CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS StudentName,
        s.ProgramID,
        p.ProgramCode,
        p.ProgramName,
        e.TermID,
        t.SchoolYear,
        sem.SemesterName,
        CONCAT(t.SchoolYear, ' - ', sem.SemesterName) AS TermName,
        e.EnrollmentDate,
        e.EnrollmentStatusID,
        est.StatusName,
        e.TotalUnits,
        COUNT(*) OVER() AS TotalCount
    FROM dbo.Enrollments e
    INNER JOIN dbo.Students s          ON s.StudentID = e.StudentID
    INNER JOIN dbo.Programs p          ON p.ProgramID = s.ProgramID
    INNER JOIN dbo.AcademicTerms t     ON t.TermID = e.TermID
    INNER JOIN dbo.Semesters sem       ON sem.SemesterID = t.SemesterID
    INNER JOIN dbo.EnrollmentStatuses est ON est.EnrollmentStatusID = e.EnrollmentStatusID
    WHERE (@TermID IS NULL OR e.TermID = @TermID)
      AND (@StudentID IS NULL OR e.StudentID = @StudentID)
      AND (@EnrollmentStatusID IS NULL OR e.EnrollmentStatusID = @EnrollmentStatusID)
      AND (@Search IS NULL
           OR s.StudentNo LIKE '%' + @Search + '%'
           OR s.FirstName LIKE '%' + @Search + '%'
           OR s.LastName LIKE '%' + @Search + '%')
    ORDER BY e.EnrollmentDate DESC, e.EnrollmentID DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetClassRoster
    @SectionID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sec.SectionID,
        sec.SectionCode,
        sub.SubjectCode,
        sub.SubjectTitle,
        s.StudentID,
        s.StudentNo,
        CONCAT(s.FirstName, ' ', ISNULL(NULLIF(s.MiddleName, '') + ' ', ''), s.LastName) AS StudentName,
        p.ProgramCode,
        yl.YearLevelName,
        es.Status,
        es.Grade
    FROM dbo.EnrollmentSubjects es
    INNER JOIN dbo.Enrollments e      ON e.EnrollmentID = es.EnrollmentID
    INNER JOIN dbo.Students s         ON s.StudentID = e.StudentID
    INNER JOIN dbo.Programs p         ON p.ProgramID = s.ProgramID
    INNER JOIN dbo.YearLevels yl      ON yl.YearLevelID = s.YearLevelID
    INNER JOIN dbo.Sections sec       ON sec.SectionID = es.SectionID
    INNER JOIN dbo.Subjects sub       ON sub.SubjectID = sec.SubjectID
    WHERE es.SectionID = @SectionID
      AND es.Status IN ('Enrolled', 'Completed')
    ORDER BY s.LastName, s.FirstName;
END
GO


/* ============================================================
   DASHBOARD AND AUDIT
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardStats
    @TermID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @TermID IS NULL
        SELECT @TermID = TermID
        FROM dbo.AcademicTerms
        WHERE IsActive = 1;

    DECLARE @ActiveStudentStatusID INT =
    (
        SELECT StudentStatusID FROM dbo.StudentStatuses WHERE StatusName = 'Active'
    );

    DECLARE @EnrolledStatusID INT =
    (
        SELECT EnrollmentStatusID FROM dbo.EnrollmentStatuses WHERE StatusName = 'Enrolled'
    );

    DECLARE @PendingStatusID INT =
    (
        SELECT EnrollmentStatusID FROM dbo.EnrollmentStatuses WHERE StatusName = 'Pending'
    );

    SELECT
        @TermID AS TermID,
        (SELECT COUNT(*) FROM dbo.Students) AS TotalStudents,
        (SELECT COUNT(*) FROM dbo.Students WHERE StudentStatusID = @ActiveStudentStatusID) AS ActiveStudents,
        (SELECT COUNT(*) FROM dbo.Programs WHERE IsActive = 1) AS ActivePrograms,
        (SELECT COUNT(*) FROM dbo.Subjects WHERE IsActive = 1) AS ActiveSubjects,
        (SELECT COUNT(*) FROM dbo.Sections
         WHERE IsActive = 1 AND (@TermID IS NULL OR TermID = @TermID)) AS ActiveSections,
        (SELECT COUNT(*) FROM dbo.Enrollments
         WHERE (@TermID IS NULL OR TermID = @TermID)) AS TotalEnrollments,
        (SELECT COUNT(*) FROM dbo.Enrollments
         WHERE (@TermID IS NULL OR TermID = @TermID)
           AND EnrollmentStatusID = @EnrolledStatusID) AS EnrolledCount,
        (SELECT COUNT(*) FROM dbo.Enrollments
         WHERE (@TermID IS NULL OR TermID = @TermID)
           AND EnrollmentStatusID = @PendingStatusID) AS PendingCount;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteProgram
    @ProgramID  INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @ProgramCode NVARCHAR(20);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @ProgramCode = ProgramCode
        FROM dbo.Programs WITH (UPDLOCK, HOLDLOCK)
        WHERE ProgramID = @ProgramID;

        IF @ProgramCode IS NULL
            THROW 50000, 'Program not found.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Students WHERE ProgramID = @ProgramID)
           OR EXISTS (SELECT 1 FROM dbo.Subjects WHERE ProgramID = @ProgramID)
            THROW 50000, 'Program is referenced by students or subjects. Deactivate it instead.', 1;

        DELETE FROM dbo.Programs WHERE ProgramID = @ProgramID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'Program', @ProgramID,
                CONCAT('Deleted program: ', @ProgramCode));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteAcademicTerm
    @TermID     INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @TermName NVARCHAR(100);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @TermName = CONCAT(t.SchoolYear, ' - ', sem.SemesterName)
        FROM dbo.AcademicTerms t WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.Semesters sem ON sem.SemesterID = t.SemesterID
        WHERE t.TermID = @TermID;

        IF @TermName IS NULL
            THROW 50000, 'Academic term not found.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Sections WHERE TermID = @TermID)
           OR EXISTS (SELECT 1 FROM dbo.Enrollments WHERE TermID = @TermID)
            THROW 50000, 'Academic term is referenced by sections or enrollments.', 1;

        DELETE FROM dbo.AcademicTerms WHERE TermID = @TermID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'AcademicTerm', @TermID,
                CONCAT('Deleted academic term: ', @TermName));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteInstructor
    @InstructorID INT,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @InstructorName NVARCHAR(110);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @InstructorName = CONCAT(FirstName, ' ', ISNULL(NULLIF(MiddleName, '') + ' ', ''), LastName)
        FROM dbo.Instructors WITH (UPDLOCK, HOLDLOCK)
        WHERE InstructorID = @InstructorID;

        IF @InstructorName IS NULL
            THROW 50000, 'Instructor not found.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Sections WHERE InstructorID = @InstructorID)
           OR EXISTS (SELECT 1 FROM dbo.Users WHERE InstructorID = @InstructorID)
            THROW 50000, 'Instructor is referenced by sections or users. Deactivate it instead.', 1;

        DELETE FROM dbo.Instructors WHERE InstructorID = @InstructorID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'Instructor', @InstructorID,
                CONCAT('Deleted instructor: ', @InstructorName));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteSubject
    @SubjectID  INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @SubjectCode NVARCHAR(20);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @SubjectCode = SubjectCode
        FROM dbo.Subjects WITH (UPDLOCK, HOLDLOCK)
        WHERE SubjectID = @SubjectID;

        IF @SubjectCode IS NULL
            THROW 50000, 'Subject not found.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Sections WHERE SubjectID = @SubjectID)
            THROW 50000, 'Subject is referenced by sections. Deactivate it instead.', 1;

        DELETE FROM dbo.Subjects WHERE SubjectID = @SubjectID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'Subject', @SubjectID,
                CONCAT('Deleted subject: ', @SubjectCode));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteSection
    @SectionID  INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @SectionCode NVARCHAR(30);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @SectionCode = SectionCode
        FROM dbo.Sections WITH (UPDLOCK, HOLDLOCK)
        WHERE SectionID = @SectionID;

        IF @SectionCode IS NULL
            THROW 50000, 'Section not found.', 1;

        IF EXISTS (SELECT 1 FROM dbo.EnrollmentSubjects WHERE SectionID = @SectionID)
            THROW 50000, 'Section has enrollment subjects. Remove or drop those records first.', 1;

        DELETE FROM dbo.Sections WHERE SectionID = @SectionID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'Section', @SectionID,
                CONCAT('Deleted section: ', @SectionCode));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteStudent
    @StudentID   INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @StudentNo NVARCHAR(20);
    DECLARE @StudentName NVARCHAR(110);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @StudentNo = StudentNo,
            @StudentName = CONCAT(FirstName, ' ', ISNULL(NULLIF(MiddleName, '') + ' ', ''), LastName)
        FROM dbo.Students WITH (UPDLOCK, HOLDLOCK)
        WHERE StudentID = @StudentID;

        IF @StudentNo IS NULL
            THROW 50000, 'Student not found.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Enrollments WHERE StudentID = @StudentID)
           OR EXISTS (SELECT 1 FROM dbo.Users WHERE StudentID = @StudentID)
            THROW 50000, 'Student is referenced by enrollments or user accounts. Change status instead.', 1;

        DELETE FROM dbo.Students WHERE StudentID = @StudentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'Student', @StudentID,
                CONCAT('Deleted student: ', @StudentNo, ' - ', @StudentName));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteUser
    @UserID      INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    IF @UserID = @ActorUserID
        THROW 50000, 'You cannot delete your own account.', 1;

    DECLARE @Username NVARCHAR(50);
    DECLARE @Role NVARCHAR(20);
    DECLARE @IsActive BIT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @Username = Username, @Role = Role, @IsActive = IsActive
        FROM dbo.Users WITH (UPDLOCK, HOLDLOCK)
        WHERE UserID = @UserID;

        IF @Username IS NULL
            THROW 50000, 'User not found.', 1;

        IF @Role = 'Admin' AND @IsActive = 1
           AND (SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1) <= 1
            THROW 50000, 'Cannot delete the last active administrator.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Enrollments WHERE CreatedByUserID = @UserID)
            THROW 50000, 'User created one or more enrollments. Deactivate the account instead.', 1;

        DELETE FROM dbo.Users WHERE UserID = @UserID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'User', @UserID,
                CONCAT('Deleted user: ', @Username, ' (', @Role, ')'));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteEnrollment
    @EnrollmentID INT,
    @ActorUserID  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @StudentNo NVARCHAR(20);
    DECLARE @TermName NVARCHAR(100);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @StudentNo = s.StudentNo,
            @TermName = CONCAT(t.SchoolYear, ' - ', sem.SemesterName)
        FROM dbo.Enrollments e WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.Students s       ON s.StudentID = e.StudentID
        INNER JOIN dbo.AcademicTerms t  ON t.TermID = e.TermID
        INNER JOIN dbo.Semesters sem    ON sem.SemesterID = t.SemesterID
        WHERE e.EnrollmentID = @EnrollmentID;

        IF @StudentNo IS NULL
            THROW 50000, 'Enrollment not found.', 1;

        DELETE FROM dbo.Enrollments WHERE EnrollmentID = @EnrollmentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'Enrollment', @EnrollmentID,
                CONCAT('Deleted enrollment for ', @StudentNo, ' in ', @TermName));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_DeleteEnrollmentSubject
    @EnrollmentSubjectID INT,
    @ActorUserID         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @ActorUserID AND Role = 'Admin' AND IsActive = 1)
        THROW 50000, 'Only an active administrator can delete records.', 1;

    DECLARE @EnrollmentID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @EnrollmentID = EnrollmentID
        FROM dbo.EnrollmentSubjects WITH (UPDLOCK, HOLDLOCK)
        WHERE EnrollmentSubjectID = @EnrollmentSubjectID;

        IF @EnrollmentID IS NULL
            THROW 50000, 'Enrollment subject not found.', 1;

        DELETE FROM dbo.EnrollmentSubjects
        WHERE EnrollmentSubjectID = @EnrollmentSubjectID;

        EXEC dbo.sp_RecalculateEnrollmentUnits @EnrollmentID = @EnrollmentID;

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, EntityID, Description)
        VALUES (@ActorUserID, 'DELETE', 'EnrollmentSubject', @EnrollmentSubjectID,
                CONCAT('Deleted subject from enrollment ', @EnrollmentID));

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetAppSettings
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SettingKey, SettingValue
    FROM dbo.AppSettings
    ORDER BY SettingKey;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UpdateAppSettings
    @InstitutionName    NVARCHAR(150),
    @InstitutionAddress NVARCHAR(255) = NULL,
    @ContactEmail       NVARCHAR(100) = NULL,
    @ContactPhone       NVARCHAR(20) = NULL,
    @DefaultPageSize    INT = 20,
    @Theme              NVARCHAR(10) = N'Light',
    @ActorUserID        INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ActorUserID IS NULL
       OR NOT EXISTS
       (
           SELECT 1
           FROM dbo.Users
           WHERE UserID = @ActorUserID
             AND Role = 'Admin'
             AND IsActive = 1
       )
        THROW 50000, 'Only an active administrator can update settings.', 1;

    SET @InstitutionName    = NULLIF(LTRIM(RTRIM(@InstitutionName)), '');
    SET @InstitutionAddress = NULLIF(LTRIM(RTRIM(@InstitutionAddress)), '');
    SET @ContactEmail       = NULLIF(LTRIM(RTRIM(@ContactEmail)), '');
    SET @ContactPhone       = NULLIF(LTRIM(RTRIM(@ContactPhone)), '');

    IF @InstitutionName IS NULL
        THROW 50000, 'Institution name is required.', 1;

    IF @DefaultPageSize IS NULL OR @DefaultPageSize < 5 OR @DefaultPageSize > 100
        THROW 50000, 'Default page size must be between 5 and 100.', 1;

    SET @Theme = NULLIF(LTRIM(RTRIM(@Theme)), '');
    IF @Theme IS NULL OR @Theme NOT IN ('Light', 'Dark')
        THROW 50000, 'Theme must be Light or Dark.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        MERGE dbo.AppSettings AS target
        USING
        (
            VALUES
                (N'InstitutionName', @InstitutionName),
                (N'InstitutionAddress', @InstitutionAddress),
                (N'ContactEmail', @ContactEmail),
                (N'ContactPhone', @ContactPhone),
                (N'DefaultPageSize', CAST(@DefaultPageSize AS NVARCHAR(10))),
                (N'Theme', @Theme)
        ) AS source (SettingKey, SettingValue)
        ON target.SettingKey = source.SettingKey
        WHEN MATCHED THEN
            UPDATE SET SettingValue = source.SettingValue
        WHEN NOT MATCHED THEN
            INSERT (SettingKey, SettingValue)
            VALUES (source.SettingKey, source.SettingValue);

        INSERT dbo.ActionLog (UserID, ActionType, EntityType, Description)
        VALUES (@ActorUserID, 'UPDATE', 'Settings', 'Updated application settings.');

        COMMIT TRANSACTION;
        SELECT 'Success' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_GetActionLog
    @Limit      INT = 100,
    @ActionType NVARCHAR(30) = NULL,
    @UserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Limit < 1 SET @Limit = 100;
    IF @Limit > 1000 SET @Limit = 1000;

    SELECT TOP (@Limit)
        al.LogID,
        al.UserID,
        u.Username,
        u.FullName AS UserName,
        al.ActionType,
        al.EntityType,
        al.EntityID,
        al.Description,
        al.ActionDate
    FROM dbo.ActionLog al
    LEFT JOIN dbo.Users u ON u.UserID = al.UserID
    WHERE (@ActionType IS NULL OR al.ActionType = @ActionType)
      AND (@UserID IS NULL OR al.UserID = @UserID)
    ORDER BY al.ActionDate DESC, al.LogID DESC;
END
GO

PRINT 'All stored procedures created successfully.';
GO
