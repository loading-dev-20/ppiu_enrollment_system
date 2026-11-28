/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 01 - TABLES, KEYS, CONSTRAINTS, AND INDEXES
   ------------------------------------------------------------
   Run after 00_ResetDatabase.sql.

   Design notes:
     - Programs are degree programs (e.g., BSIT).
     - Subjects belong to a program (NULL = shared/general subject),
       a year level, and a semester.
     - Sections are actual class offerings for a term.
     - Students enroll in a term through Enrollments, then choose
       Sections through EnrollmentSubjects.
     - Users support Admin, Registrar, Instructor, and Student roles.
     - Passwords are stored as PBKDF2 strings in the format:
           v1$iterations$base64Salt$base64Hash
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

/* ------------------------------------------------------------
   1. LOOKUP TABLES
   ------------------------------------------------------------ */

CREATE TABLE dbo.Semesters
(
    SemesterID   INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Semesters PRIMARY KEY,
    SemesterName NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_Semesters_Name UNIQUE,
    SortOrder    INT NOT NULL
        CONSTRAINT DF_Semesters_SortOrder DEFAULT (0)
);
GO

CREATE TABLE dbo.YearLevels
(
    YearLevelID   INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_YearLevels PRIMARY KEY,
    YearLevelName NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_YearLevels_Name UNIQUE,
    SortOrder     INT NOT NULL
        CONSTRAINT DF_YearLevels_SortOrder DEFAULT (0)
);
GO

CREATE TABLE dbo.StudentStatuses
(
    StudentStatusID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_StudentStatuses PRIMARY KEY,
    StatusName      NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_StudentStatuses_Name UNIQUE,
    SortOrder       INT NOT NULL
        CONSTRAINT DF_StudentStatuses_SortOrder DEFAULT (0)
);
GO

CREATE TABLE dbo.EnrollmentStatuses
(
    EnrollmentStatusID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_EnrollmentStatuses PRIMARY KEY,
    StatusName         NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_EnrollmentStatuses_Name UNIQUE,
    SortOrder          INT NOT NULL
        CONSTRAINT DF_EnrollmentStatuses_SortOrder DEFAULT (0)
);
GO


/* ------------------------------------------------------------
   2. ACADEMIC SETUP
   ------------------------------------------------------------ */

CREATE TABLE dbo.Programs
(
    ProgramID       INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Programs PRIMARY KEY,
    ProgramCode     NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_Programs_Code UNIQUE,
    ProgramName     NVARCHAR(150) NOT NULL,
    Department      NVARCHAR(100) NULL,
    YearsToComplete TINYINT NOT NULL
        CONSTRAINT DF_Programs_Years DEFAULT (4)
        CONSTRAINT CK_Programs_Years CHECK (YearsToComplete BETWEEN 1 AND 6),
    IsActive        BIT NOT NULL
        CONSTRAINT DF_Programs_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(0) NOT NULL
        CONSTRAINT DF_Programs_CreatedAt DEFAULT (SYSDATETIME())
);
GO

CREATE TABLE dbo.AcademicTerms
(
    TermID     INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_AcademicTerms PRIMARY KEY,
    SchoolYear NVARCHAR(9) NOT NULL,
    SemesterID INT NOT NULL,
    StartDate  DATE NOT NULL,
    EndDate    DATE NOT NULL,
    IsActive   BIT NOT NULL
        CONSTRAINT DF_AcademicTerms_IsActive DEFAULT (0),
    CreatedAt  DATETIME2(0) NOT NULL
        CONSTRAINT DF_AcademicTerms_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_AcademicTerms_Semesters
        FOREIGN KEY (SemesterID) REFERENCES dbo.Semesters(SemesterID),
    CONSTRAINT UQ_AcademicTerms_Year_Semester
        UNIQUE (SchoolYear, SemesterID),
    CONSTRAINT CK_AcademicTerms_Dates
        CHECK (EndDate > StartDate)
);
GO

-- Only one academic term may be active at a time.
CREATE UNIQUE INDEX UX_AcademicTerms_OneActive
    ON dbo.AcademicTerms (IsActive)
    WHERE IsActive = 1;
GO


/* ------------------------------------------------------------
   3. PEOPLE
   ------------------------------------------------------------ */

CREATE TABLE dbo.Students
(
    StudentID       INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Students PRIMARY KEY,
    StudentNo       NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_Students_StudentNo UNIQUE,
    StudentIdNumber NVARCHAR(30) NULL,
    FirstName       NVARCHAR(50) NOT NULL,
    MiddleName      NVARCHAR(50) NULL,
    LastName        NVARCHAR(50) NOT NULL,
    Sex             CHAR(1) NOT NULL
        CONSTRAINT CK_Students_Sex CHECK (Sex IN ('M', 'F')),
    BirthDate       DATE NULL,
    Address         NVARCHAR(255) NULL,
    ContactNo       NVARCHAR(20) NULL,
    Email           NVARCHAR(100) NULL,
    ProgramID       INT NOT NULL,
    YearLevelID     INT NOT NULL,
    StudentStatusID INT NOT NULL,
    DateAdmitted    DATE NOT NULL
        CONSTRAINT DF_Students_DateAdmitted DEFAULT (CAST(SYSDATETIME() AS DATE)),
    CreatedAt       DATETIME2(0) NOT NULL
        CONSTRAINT DF_Students_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt       DATETIME2(0) NULL,
    CONSTRAINT FK_Students_Programs
        FOREIGN KEY (ProgramID) REFERENCES dbo.Programs(ProgramID),
    CONSTRAINT FK_Students_YearLevels
        FOREIGN KEY (YearLevelID) REFERENCES dbo.YearLevels(YearLevelID),
    CONSTRAINT FK_Students_StudentStatuses
        FOREIGN KEY (StudentStatusID) REFERENCES dbo.StudentStatuses(StudentStatusID)
);
GO

CREATE INDEX IX_Students_ProgramID       ON dbo.Students(ProgramID);
CREATE INDEX IX_Students_YearLevelID     ON dbo.Students(YearLevelID);
CREATE INDEX IX_Students_StudentStatusID ON dbo.Students(StudentStatusID);
CREATE INDEX IX_Students_Name            ON dbo.Students(LastName, FirstName);
CREATE UNIQUE INDEX UX_Students_StudentIdNumber
    ON dbo.Students(StudentIdNumber)
    WHERE StudentIdNumber IS NOT NULL;
GO

CREATE TABLE dbo.Instructors
(
    InstructorID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Instructors PRIMARY KEY,
    EmployeeNo   NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_Instructors_EmployeeNo UNIQUE,
    FirstName    NVARCHAR(50) NOT NULL,
    MiddleName   NVARCHAR(50) NULL,
    LastName     NVARCHAR(50) NOT NULL,
    Email        NVARCHAR(100) NULL,
    ContactNo    NVARCHAR(20) NULL,
    Department   NVARCHAR(100) NULL,
    IsActive     BIT NOT NULL
        CONSTRAINT DF_Instructors_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0) NOT NULL
        CONSTRAINT DF_Instructors_CreatedAt DEFAULT (SYSDATETIME())
);
GO


/* ------------------------------------------------------------
   4. SUBJECTS AND SECTIONS
   ------------------------------------------------------------ */

CREATE TABLE dbo.Subjects
(
    SubjectID    INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Subjects PRIMARY KEY,
    SubjectCode  NVARCHAR(20) NOT NULL
        CONSTRAINT UQ_Subjects_Code UNIQUE,
    SubjectTitle NVARCHAR(150) NOT NULL,
    Units        DECIMAL(4,1) NOT NULL
        CONSTRAINT DF_Subjects_Units DEFAULT (3.0)
        CONSTRAINT CK_Subjects_Units CHECK (Units > 0 AND Units <= 12),
    LectureHours DECIMAL(4,1) NOT NULL
        CONSTRAINT DF_Subjects_LectureHours DEFAULT (0)
        CONSTRAINT CK_Subjects_LectureHours CHECK (LectureHours >= 0),
    LabHours     DECIMAL(4,1) NOT NULL
        CONSTRAINT DF_Subjects_LabHours DEFAULT (0)
        CONSTRAINT CK_Subjects_LabHours CHECK (LabHours >= 0),
    ProgramID    INT NULL,              -- NULL = shared/general education subject
    YearLevelID  INT NOT NULL,
    SemesterID   INT NOT NULL,
    IsActive     BIT NOT NULL
        CONSTRAINT DF_Subjects_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0) NOT NULL
        CONSTRAINT DF_Subjects_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Subjects_Programs
        FOREIGN KEY (ProgramID) REFERENCES dbo.Programs(ProgramID),
    CONSTRAINT FK_Subjects_YearLevels
        FOREIGN KEY (YearLevelID) REFERENCES dbo.YearLevels(YearLevelID),
    CONSTRAINT FK_Subjects_Semesters
        FOREIGN KEY (SemesterID) REFERENCES dbo.Semesters(SemesterID)
);
GO

CREATE INDEX IX_Subjects_ProgramID   ON dbo.Subjects(ProgramID);
CREATE INDEX IX_Subjects_YearLevelID ON dbo.Subjects(YearLevelID);
CREATE INDEX IX_Subjects_SemesterID  ON dbo.Subjects(SemesterID);
GO

CREATE TABLE dbo.Sections
(
    SectionID    INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Sections PRIMARY KEY,
    SectionCode  NVARCHAR(30) NOT NULL,
    SubjectID    INT NOT NULL,
    TermID       INT NOT NULL,
    InstructorID INT NULL,
    Capacity     INT NOT NULL
        CONSTRAINT DF_Sections_Capacity DEFAULT (40)
        CONSTRAINT CK_Sections_Capacity CHECK (Capacity > 0),
    IsActive     BIT NOT NULL
        CONSTRAINT DF_Sections_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0) NOT NULL
        CONSTRAINT DF_Sections_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Sections_Subjects
        FOREIGN KEY (SubjectID) REFERENCES dbo.Subjects(SubjectID),
    CONSTRAINT FK_Sections_AcademicTerms
        FOREIGN KEY (TermID) REFERENCES dbo.AcademicTerms(TermID),
    CONSTRAINT FK_Sections_Instructors
        FOREIGN KEY (InstructorID) REFERENCES dbo.Instructors(InstructorID),
    CONSTRAINT UQ_Sections_Term_Code
        UNIQUE (TermID, SectionCode)
);
GO

CREATE INDEX IX_Sections_SubjectID    ON dbo.Sections(SubjectID);
CREATE INDEX IX_Sections_TermID       ON dbo.Sections(TermID);
CREATE INDEX IX_Sections_InstructorID ON dbo.Sections(InstructorID);
GO

CREATE TABLE dbo.SectionSchedules
(
    ScheduleID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_SectionSchedules PRIMARY KEY,
    SectionID  INT NOT NULL,
    DayOfWeek  TINYINT NOT NULL,        -- 1 = Monday ... 7 = Sunday
    StartTime  TIME(0) NOT NULL,
    EndTime    TIME(0) NOT NULL,
    Room       NVARCHAR(30) NULL,
    CONSTRAINT FK_SectionSchedules_Sections
        FOREIGN KEY (SectionID) REFERENCES dbo.Sections(SectionID)
        ON DELETE CASCADE,
    CONSTRAINT CK_SectionSchedules_Day
        CHECK (DayOfWeek BETWEEN 1 AND 7),
    CONSTRAINT CK_SectionSchedules_Time
        CHECK (EndTime > StartTime)
);
GO

CREATE INDEX IX_SectionSchedules_SectionID ON dbo.SectionSchedules(SectionID);
GO


/* ------------------------------------------------------------
   5. USER ACCOUNTS
   ------------------------------------------------------------ */

CREATE TABLE dbo.Users
(
    UserID        INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Users PRIMARY KEY,
    Username      NVARCHAR(50) NOT NULL
        CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash  NVARCHAR(255) NOT NULL,   -- v1$iterations$salt$hash
    FullName      NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(100) NULL,
    Role          NVARCHAR(20) NOT NULL,
    StudentID     INT NULL,
    InstructorID  INT NULL,
    IsActive      BIT NOT NULL
        CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt     DATETIME2(0) NOT NULL
        CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
    LastLoginDate DATETIME2(0) NULL,
    CONSTRAINT FK_Users_Students
        FOREIGN KEY (StudentID) REFERENCES dbo.Students(StudentID),
    CONSTRAINT FK_Users_Instructors
        FOREIGN KEY (InstructorID) REFERENCES dbo.Instructors(InstructorID),
    CONSTRAINT CK_Users_Role
        CHECK (Role IN ('Admin', 'Registrar', 'Instructor', 'Student')),
    CONSTRAINT CK_Users_RoleLinks
        CHECK
        (
            (Role = 'Student'    AND StudentID IS NOT NULL AND InstructorID IS NULL)
            OR
            (Role = 'Instructor' AND InstructorID IS NOT NULL AND StudentID IS NULL)
            OR
            (Role IN ('Admin', 'Registrar') AND StudentID IS NULL AND InstructorID IS NULL)
        )
);
GO

CREATE INDEX IX_Users_StudentID    ON dbo.Users(StudentID);
CREATE INDEX IX_Users_InstructorID ON dbo.Users(InstructorID);
GO


/* ------------------------------------------------------------
   6. ENROLLMENT
   ------------------------------------------------------------ */

CREATE TABLE dbo.Enrollments
(
    EnrollmentID       INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Enrollments PRIMARY KEY,
    StudentID          INT NOT NULL,
    TermID             INT NOT NULL,
    EnrollmentDate     DATETIME2(0) NOT NULL
        CONSTRAINT DF_Enrollments_Date DEFAULT (SYSDATETIME()),
    EnrollmentStatusID INT NOT NULL,
    TotalUnits         DECIMAL(5,1) NOT NULL
        CONSTRAINT DF_Enrollments_TotalUnits DEFAULT (0),
    Remarks            NVARCHAR(255) NULL,
    CreatedByUserID    INT NULL,
    CreatedAt          DATETIME2(0) NOT NULL
        CONSTRAINT DF_Enrollments_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt          DATETIME2(0) NULL,
    CONSTRAINT FK_Enrollments_Students
        FOREIGN KEY (StudentID) REFERENCES dbo.Students(StudentID),
    CONSTRAINT FK_Enrollments_AcademicTerms
        FOREIGN KEY (TermID) REFERENCES dbo.AcademicTerms(TermID),
    CONSTRAINT FK_Enrollments_EnrollmentStatuses
        FOREIGN KEY (EnrollmentStatusID) REFERENCES dbo.EnrollmentStatuses(EnrollmentStatusID),
    CONSTRAINT FK_Enrollments_Users
        FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users(UserID),
    CONSTRAINT UQ_Enrollments_Student_Term
        UNIQUE (StudentID, TermID),
    CONSTRAINT CK_Enrollments_TotalUnits
        CHECK (TotalUnits >= 0)
);
GO

CREATE INDEX IX_Enrollments_StudentID          ON dbo.Enrollments(StudentID);
CREATE INDEX IX_Enrollments_TermID             ON dbo.Enrollments(TermID);
CREATE INDEX IX_Enrollments_EnrollmentStatusID ON dbo.Enrollments(EnrollmentStatusID);
CREATE INDEX IX_Enrollments_CreatedByUserID    ON dbo.Enrollments(CreatedByUserID);
GO

CREATE TABLE dbo.EnrollmentSubjects
(
    EnrollmentSubjectID INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_EnrollmentSubjects PRIMARY KEY,
    EnrollmentID        INT NOT NULL,
    SectionID           INT NOT NULL,
    Status              NVARCHAR(15) NOT NULL
        CONSTRAINT DF_EnrollmentSubjects_Status DEFAULT ('Enrolled'),
    Grade               DECIMAL(5,2) NULL,   -- supports 0-100 or 1.00-5.00 scales
    Remarks             NVARCHAR(255) NULL,
    CreatedAt           DATETIME2(0) NOT NULL
        CONSTRAINT DF_EnrollmentSubjects_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt           DATETIME2(0) NULL,
    CONSTRAINT FK_EnrollmentSubjects_Enrollments
        FOREIGN KEY (EnrollmentID) REFERENCES dbo.Enrollments(EnrollmentID)
        ON DELETE CASCADE,
    CONSTRAINT FK_EnrollmentSubjects_Sections
        FOREIGN KEY (SectionID) REFERENCES dbo.Sections(SectionID),
    CONSTRAINT CK_EnrollmentSubjects_Status
        CHECK (Status IN ('Enrolled', 'Dropped', 'Completed')),
    CONSTRAINT UQ_EnrollmentSubjects_Enrollment_Section
        UNIQUE (EnrollmentID, SectionID)
);
GO

CREATE INDEX IX_EnrollmentSubjects_SectionID ON dbo.EnrollmentSubjects(SectionID);
CREATE INDEX IX_EnrollmentSubjects_Status    ON dbo.EnrollmentSubjects(Status);
GO


/* ------------------------------------------------------------
   7. AUDIT LOG
   ------------------------------------------------------------ */

CREATE TABLE dbo.ActionLog
(
    LogID       INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_ActionLog PRIMARY KEY,
    UserID      INT NULL,
    ActionType  NVARCHAR(30) NOT NULL,
    EntityType  NVARCHAR(30) NULL,
    EntityID    INT NULL,
    Description NVARCHAR(500) NULL,
    ActionDate  DATETIME2(0) NOT NULL
        CONSTRAINT DF_ActionLog_ActionDate DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_ActionLog_Users
        FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
        ON DELETE SET NULL
);
GO

CREATE INDEX IX_ActionLog_ActionDate ON dbo.ActionLog(ActionDate DESC);
CREATE INDEX IX_ActionLog_UserID     ON dbo.ActionLog(UserID);
CREATE INDEX IX_ActionLog_ActionType ON dbo.ActionLog(ActionType);
GO


/* ------------------------------------------------------------
   8. APPLICATION SETTINGS
   ------------------------------------------------------------ */

CREATE TABLE dbo.AppSettings
(
    SettingKey   NVARCHAR(50) NOT NULL
        CONSTRAINT PK_AppSettings PRIMARY KEY,
    SettingValue NVARCHAR(255) NULL
);
GO


/* ------------------------------------------------------------
   9. STUDENT NUMBER SEQUENCE
   ------------------------------------------------------------ */

CREATE SEQUENCE dbo.StudentNoSequence
    AS INT
    START WITH 1
    INCREMENT BY 1;
GO

PRINT 'All tables, constraints, and indexes created successfully.';
GO
