using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace PPIU_Enrollment_System.Data;

internal static class Database
{
    private const string ConnectionStringName = "PPIUEnrollmentDB";

    private static string ConnectionString
    {
        get
        {
            var connectionString = ConfigurationManager.ConnectionStrings[ConnectionStringName]?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' was not found in App.config.");
            }

            return connectionString;
        }
    }

    public static async Task<UserAccount?> FindUserAsync(
        string usernameOrEmail,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetUserForLogin", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UsernameOrEmail", SqlDbType.NVarChar, 100).Value = usernameOrEmail;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new UserAccount(
            UserId: ReadInt32(reader, "UserID"),
            Username: ReadString(reader, "Username"),
            PasswordHash: ReadString(reader, "PasswordHash"),
            FullName: ReadString(reader, "FullName"),
            Email: ReadNullableString(reader, "Email"),
            Role: ReadString(reader, "Role"),
            IsActive: ReadBoolean(reader, "IsActive"),
            StudentId: ReadNullableInt32(reader, "StudentID"),
            InstructorId: ReadNullableInt32(reader, "InstructorID"),
            StudentNo: ReadNullableString(reader, "StudentNo"),
            StudentName: ReadNullableString(reader, "StudentName"),
            EmployeeNo: ReadNullableString(reader, "EmployeeNo"),
            InstructorName: ReadNullableString(reader, "InstructorName"));
    }

    public static async Task RecordLoginAsync(
        int? userId,
        string usernameOrEmail,
        bool success,
        string? message = null,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_RecordLogin", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserID", SqlDbType.Int).Value = (object?)userId ?? DBNull.Value;
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = usernameOrEmail;
        command.Parameters.Add("@Success", SqlDbType.Bit).Value = success;
        command.Parameters.Add("@Message", SqlDbType.NVarChar, 200).Value = (object?)message ?? DBNull.Value;

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public static async Task<DashboardStats> GetDashboardStatsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        int? termId;
        int totalStudents;
        int activeStudents;
        int activePrograms;
        int activeSubjects;
        int activeSections;
        int totalEnrollments;
        int enrolledCount;
        int pendingCount;

        await using (var command = new SqlCommand("dbo.sp_GetDashboardStats", connection)
        {
            CommandType = CommandType.StoredProcedure
        })
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken))
                throw new InvalidOperationException("Dashboard statistics were not returned.");

            termId = ReadNullableInt32(reader, "TermID");
            totalStudents = ReadInt32(reader, "TotalStudents");
            activeStudents = ReadInt32(reader, "ActiveStudents");
            activePrograms = ReadInt32(reader, "ActivePrograms");
            activeSubjects = ReadInt32(reader, "ActiveSubjects");
            activeSections = ReadInt32(reader, "ActiveSections");
            totalEnrollments = ReadInt32(reader, "TotalEnrollments");
            enrolledCount = ReadInt32(reader, "EnrolledCount");
            pendingCount = ReadInt32(reader, "PendingCount");
        }

        string? termName = null;

        if (termId is int activeTermId)
        {
            await using var termCommand = new SqlCommand("dbo.sp_GetAcademicTerms", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            termCommand.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = false;

            await using var termReader = await termCommand.ExecuteReaderAsync(cancellationToken);
            while (await termReader.ReadAsync(cancellationToken))
            {
                if (ReadInt32(termReader, "TermID") == activeTermId)
                {
                    termName = ReadString(termReader, "TermName");
                    break;
                }
            }
        }

        return new DashboardStats(
            TermId: termId,
            TermName: termName,
            TotalStudents: totalStudents,
            ActiveStudents: activeStudents,
            ActivePrograms: activePrograms,
            ActiveSubjects: activeSubjects,
            ActiveSections: activeSections,
            TotalEnrollments: totalEnrollments,
            EnrolledCount: enrolledCount,
            PendingCount: pendingCount);
    }

    public static async Task<IReadOnlyList<ActionLogEntry>> GetRecentActivityAsync(
        int limit = 8,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetActionLog", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Limit", SqlDbType.Int).Value = limit;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var entries = new List<ActionLogEntry>();

        while (await reader.ReadAsync(cancellationToken))
        {
            entries.Add(new ActionLogEntry(
                LogId: ReadInt32(reader, "LogID"),
                UserId: ReadNullableInt32(reader, "UserID"),
                Username: ReadNullableString(reader, "Username"),
                UserName: ReadNullableString(reader, "UserName"),
                ActionType: ReadNullableString(reader, "ActionType") ?? string.Empty,
                EntityType: ReadNullableString(reader, "EntityType"),
                EntityId: ReadNullableInt32(reader, "EntityID"),
                Description: ReadNullableString(reader, "Description"),
                ActionDate: reader.GetDateTime(reader.GetOrdinal("ActionDate"))));
        }

        return entries;
    }

    public static async Task<StudentListPage> GetStudentsAsync(
        string? search,
        int? programId,
        int? yearLevelId,
        int? studentStatusId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetStudents", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = DbValue(search);
        command.Parameters.Add("@ProgramID", SqlDbType.Int).Value = DbValue(programId);
        command.Parameters.Add("@YearLevelID", SqlDbType.Int).Value = DbValue(yearLevelId);
        command.Parameters.Add("@StudentStatusID", SqlDbType.Int).Value = DbValue(studentStatusId);
        command.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Math.Max(1, pageNumber);
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = Math.Clamp(pageSize, 1, 200);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var students = new List<StudentListItem>();
        var totalCount = 0;

        while (await reader.ReadAsync(cancellationToken))
        {
            totalCount = ReadInt32(reader, "TotalCount");
            students.Add(new StudentListItem(
                StudentId: ReadInt32(reader, "StudentID"),
                StudentNo: ReadString(reader, "StudentNo"),
                StudentIdNumber: ReadNullableString(reader, "StudentIdNumber"),
                FirstName: ReadString(reader, "FirstName"),
                MiddleName: ReadNullableString(reader, "MiddleName"),
                LastName: ReadString(reader, "LastName"),
                FullName: ReadString(reader, "FullName"),
                Sex: ReadString(reader, "Sex"),
                Email: ReadNullableString(reader, "Email"),
                ContactNo: ReadNullableString(reader, "ContactNo"),
                ProgramId: ReadInt32(reader, "ProgramID"),
                ProgramCode: ReadString(reader, "ProgramCode"),
                ProgramName: ReadString(reader, "ProgramName"),
                YearLevelId: ReadInt32(reader, "YearLevelID"),
                YearLevelName: ReadString(reader, "YearLevelName"),
                StudentStatusId: ReadInt32(reader, "StudentStatusID"),
                StatusName: ReadString(reader, "StatusName"),
                DateAdmitted: ReadDateTime(reader, "DateAdmitted"),
                TotalCount: totalCount));
        }

        return new StudentListPage(students, totalCount);
    }

    public static async Task<StudentDetails?> GetStudentByIdAsync(
        int studentId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetStudentByID", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new StudentDetails(
            StudentId: ReadInt32(reader, "StudentID"),
            StudentNo: ReadString(reader, "StudentNo"),
            StudentIdNumber: ReadNullableString(reader, "StudentIdNumber"),
            FirstName: ReadString(reader, "FirstName"),
            MiddleName: ReadNullableString(reader, "MiddleName"),
            LastName: ReadString(reader, "LastName"),
            FullName: ReadString(reader, "FullName"),
            Sex: ReadString(reader, "Sex"),
            BirthDate: ReadNullableDateTime(reader, "BirthDate"),
            Address: ReadNullableString(reader, "Address"),
            ContactNo: ReadNullableString(reader, "ContactNo"),
            Email: ReadNullableString(reader, "Email"),
            ProgramId: ReadInt32(reader, "ProgramID"),
            ProgramCode: ReadString(reader, "ProgramCode"),
            ProgramName: ReadString(reader, "ProgramName"),
            YearLevelId: ReadInt32(reader, "YearLevelID"),
            YearLevelName: ReadString(reader, "YearLevelName"),
            StudentStatusId: ReadInt32(reader, "StudentStatusID"),
            StatusName: ReadString(reader, "StatusName"),
            DateAdmitted: ReadDateTime(reader, "DateAdmitted"),
            CreatedAt: ReadDateTime(reader, "CreatedAt"),
            UpdatedAt: ReadNullableDateTime(reader, "UpdatedAt"));
    }

    public static async Task<IReadOnlyList<StudentEnrollment>> GetStudentEnrollmentsAsync(
        int studentId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetStudentEnrollments", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var enrollments = new List<StudentEnrollment>();

        while (await reader.ReadAsync(cancellationToken))
        {
            enrollments.Add(new StudentEnrollment(
                EnrollmentId: ReadInt32(reader, "EnrollmentID"),
                StudentId: ReadInt32(reader, "StudentID"),
                TermId: ReadInt32(reader, "TermID"),
                SchoolYear: ReadString(reader, "SchoolYear"),
                SemesterName: ReadString(reader, "SemesterName"),
                TermName: ReadString(reader, "TermName"),
                EnrollmentDate: ReadDateTime(reader, "EnrollmentDate"),
                EnrollmentStatusId: ReadInt32(reader, "EnrollmentStatusID"),
                StatusName: ReadString(reader, "StatusName"),
                TotalUnits: ReadDecimal(reader, "TotalUnits"),
                Remarks: ReadNullableString(reader, "Remarks"),
                CreatedAt: ReadDateTime(reader, "CreatedAt"),
                UpdatedAt: ReadNullableDateTime(reader, "UpdatedAt")));
        }

        return enrollments;
    }

    public static async Task<IReadOnlyList<ProgramLookup>> GetProgramsAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetPrograms", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var programs = new List<ProgramLookup>();

        while (await reader.ReadAsync(cancellationToken))
        {
            programs.Add(new ProgramLookup(
                ProgramId: ReadInt32(reader, "ProgramID"),
                ProgramCode: ReadString(reader, "ProgramCode"),
                ProgramName: ReadString(reader, "ProgramName"),
                Department: ReadNullableString(reader, "Department"),
                YearsToComplete: reader.GetByte(reader.GetOrdinal("YearsToComplete")),
                IsActive: ReadBoolean(reader, "IsActive")));
        }

        return programs;
    }

    public static async Task<StudentLookups> GetStudentLookupsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetLookups", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        await reader.NextResultAsync(cancellationToken);

        var yearLevels = new List<LookupOption>();
        while (await reader.ReadAsync(cancellationToken))
        {
            yearLevels.Add(new LookupOption(
                Id: ReadInt32(reader, "YearLevelID"),
                Name: ReadString(reader, "YearLevelName")));
        }

        await reader.NextResultAsync(cancellationToken);

        var statuses = new List<LookupOption>();
        while (await reader.ReadAsync(cancellationToken))
        {
            statuses.Add(new LookupOption(
                Id: ReadInt32(reader, "StudentStatusID"),
                Name: ReadString(reader, "StatusName")));
        }

        return new StudentLookups(yearLevels, statuses);
    }

    public static async Task<StudentCreateResult> CreateStudentAsync(
        string firstName,
        string? middleName,
        string lastName,
        string? studentIdNumber,
        string sex,
        DateTime? birthDate,
        string? address,
        string? contactNo,
        string? email,
        int programId,
        int yearLevelId,
        int studentStatusId,
        DateTime dateAdmitted,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_CreateStudent", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@StudentNo", SqlDbType.NVarChar, 20).Value = DBNull.Value;
        command.Parameters.Add("@StudentIdNumber", SqlDbType.NVarChar, 30).Value = DbValue(studentIdNumber);
        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
        command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = DbValue(middleName);
        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
        command.Parameters.Add("@Sex", SqlDbType.Char, 1).Value = sex;
        command.Parameters.Add("@BirthDate", SqlDbType.Date).Value = DbValue(birthDate);
        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = DbValue(address);
        command.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 20).Value = DbValue(contactNo);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = DbValue(email);
        command.Parameters.Add("@ProgramID", SqlDbType.Int).Value = programId;
        command.Parameters.Add("@YearLevelID", SqlDbType.Int).Value = yearLevelId;
        command.Parameters.Add("@StudentStatusID", SqlDbType.Int).Value = studentStatusId;
        command.Parameters.Add("@DateAdmitted", SqlDbType.Date).Value = dateAdmitted;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The student was not created.");

        return new StudentCreateResult(
            StudentId: ReadInt32(reader, "StudentID"),
            StudentNo: ReadString(reader, "StudentNo"),
            Result: ReadString(reader, "Result"));
    }

    public static async Task UpdateStudentAsync(
        int studentId,
        string firstName,
        string? middleName,
        string lastName,
        string? studentIdNumber,
        string sex,
        DateTime? birthDate,
        string? address,
        string? contactNo,
        string? email,
        int programId,
        int yearLevelId,
        int studentStatusId,
        DateTime dateAdmitted,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpdateStudent", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
        command.Parameters.Add("@StudentIdNumber", SqlDbType.NVarChar, 30).Value = DbValue(studentIdNumber);
        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
        command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = DbValue(middleName);
        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
        command.Parameters.Add("@Sex", SqlDbType.Char, 1).Value = sex;
        command.Parameters.Add("@BirthDate", SqlDbType.Date).Value = DbValue(birthDate);
        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = DbValue(address);
        command.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 20).Value = DbValue(contactNo);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = DbValue(email);
        command.Parameters.Add("@ProgramID", SqlDbType.Int).Value = programId;
        command.Parameters.Add("@YearLevelID", SqlDbType.Int).Value = yearLevelId;
        command.Parameters.Add("@StudentStatusID", SqlDbType.Int).Value = studentStatusId;
        command.Parameters.Add("@DateAdmitted", SqlDbType.Date).Value = dateAdmitted;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The student was not updated.");
    }

    public static async Task SetStudentStatusAsync(
        int studentId,
        int studentStatusId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_SetStudentStatus", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
        command.Parameters.Add("@StudentStatusID", SqlDbType.Int).Value = studentStatusId;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The student status was not updated.");
    }

    public static async Task<EnrollmentListPage> GetEnrollmentsAsync(
        string? search,
        int? termId,
        int? enrollmentStatusId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetEnrollments", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@TermID", SqlDbType.Int).Value = DbValue(termId);
        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = DBNull.Value;
        command.Parameters.Add("@EnrollmentStatusID", SqlDbType.Int).Value = DbValue(enrollmentStatusId);
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = DbValue(search);
        command.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Math.Max(1, pageNumber);
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = Math.Clamp(pageSize, 1, 200);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var enrollments = new List<EnrollmentListItem>();
        var totalCount = 0;

        while (await reader.ReadAsync(cancellationToken))
        {
            totalCount = ReadInt32(reader, "TotalCount");
            enrollments.Add(new EnrollmentListItem(
                EnrollmentId: ReadInt32(reader, "EnrollmentID"),
                StudentId: ReadInt32(reader, "StudentID"),
                StudentNo: ReadString(reader, "StudentNo"),
                StudentName: ReadString(reader, "StudentName"),
                ProgramId: ReadInt32(reader, "ProgramID"),
                ProgramCode: ReadString(reader, "ProgramCode"),
                ProgramName: ReadString(reader, "ProgramName"),
                TermId: ReadInt32(reader, "TermID"),
                SchoolYear: ReadString(reader, "SchoolYear"),
                SemesterName: ReadString(reader, "SemesterName"),
                TermName: ReadString(reader, "TermName"),
                EnrollmentDate: ReadDateTime(reader, "EnrollmentDate"),
                EnrollmentStatusId: ReadInt32(reader, "EnrollmentStatusID"),
                StatusName: ReadString(reader, "StatusName"),
                TotalUnits: ReadDecimal(reader, "TotalUnits"),
                TotalCount: totalCount));
        }

        return new EnrollmentListPage(enrollments, totalCount);
    }

    public static async Task<EnrollmentDetails?> GetEnrollmentByIdAsync(
        int enrollmentId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetEnrollmentByID", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@EnrollmentID", SqlDbType.Int).Value = enrollmentId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        var header = new EnrollmentHeader(
            EnrollmentId: ReadInt32(reader, "EnrollmentID"),
            StudentId: ReadInt32(reader, "StudentID"),
            StudentNo: ReadString(reader, "StudentNo"),
            StudentName: ReadString(reader, "StudentName"),
            ProgramId: ReadInt32(reader, "ProgramID"),
            ProgramCode: ReadString(reader, "ProgramCode"),
            ProgramName: ReadString(reader, "ProgramName"),
            TermId: ReadInt32(reader, "TermID"),
            SchoolYear: ReadString(reader, "SchoolYear"),
            SemesterName: ReadString(reader, "SemesterName"),
            TermName: ReadString(reader, "TermName"),
            EnrollmentDate: ReadDateTime(reader, "EnrollmentDate"),
            EnrollmentStatusId: ReadInt32(reader, "EnrollmentStatusID"),
            StatusName: ReadString(reader, "StatusName"),
            TotalUnits: ReadDecimal(reader, "TotalUnits"),
            Remarks: ReadNullableString(reader, "Remarks"),
            CreatedAt: ReadDateTime(reader, "CreatedAt"),
            UpdatedAt: ReadNullableDateTime(reader, "UpdatedAt"));

        await reader.NextResultAsync(cancellationToken);

        var subjects = new List<EnrollmentSubjectItem>();
        while (await reader.ReadAsync(cancellationToken))
        {
            subjects.Add(new EnrollmentSubjectItem(
                EnrollmentSubjectId: ReadInt32(reader, "EnrollmentSubjectID"),
                SectionId: ReadInt32(reader, "SectionID"),
                SectionCode: ReadString(reader, "SectionCode"),
                SubjectId: ReadInt32(reader, "SubjectID"),
                SubjectCode: ReadString(reader, "SubjectCode"),
                SubjectTitle: ReadString(reader, "SubjectTitle"),
                Units: ReadDecimal(reader, "Units"),
                InstructorId: ReadNullableInt32(reader, "InstructorID"),
                EmployeeNo: ReadNullableString(reader, "EmployeeNo"),
                InstructorName: ReadNullableString(reader, "InstructorName"),
                Status: ReadString(reader, "Status"),
                Grade: ReadNullableDecimal(reader, "Grade"),
                Remarks: ReadNullableString(reader, "Remarks"),
                CreatedAt: ReadDateTime(reader, "CreatedAt"),
                UpdatedAt: ReadNullableDateTime(reader, "UpdatedAt")));
        }

        return new EnrollmentDetails(header, subjects);
    }

    public static async Task<IReadOnlyList<AcademicTermOption>> GetAcademicTermsAsync(
        bool includeInactive = true,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetAcademicTerms", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var terms = new List<AcademicTermOption>();

        while (await reader.ReadAsync(cancellationToken))
        {
            terms.Add(new AcademicTermOption(
                TermId: ReadInt32(reader, "TermID"),
                SchoolYear: ReadString(reader, "SchoolYear"),
                SemesterId: ReadInt32(reader, "SemesterID"),
                SemesterName: ReadString(reader, "SemesterName"),
                StartDate: ReadDateTime(reader, "StartDate"),
                EndDate: ReadDateTime(reader, "EndDate"),
                IsActive: ReadBoolean(reader, "IsActive"),
                TermName: ReadString(reader, "TermName")));
        }

        return terms;
    }

    public static async Task<IReadOnlyList<LookupOption>> GetEnrollmentStatusesAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetLookups", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        await reader.NextResultAsync(cancellationToken);
        await reader.NextResultAsync(cancellationToken);
        await reader.NextResultAsync(cancellationToken);

        var statuses = new List<LookupOption>();
        while (await reader.ReadAsync(cancellationToken))
        {
            statuses.Add(new LookupOption(
                Id: ReadInt32(reader, "EnrollmentStatusID"),
                Name: ReadString(reader, "StatusName")));
        }

        return statuses;
    }

    public static async Task<IReadOnlyList<SectionOption>> GetSectionsAsync(
        int? termId = null,
        string? search = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetSections", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@TermID", SqlDbType.Int).Value = DbValue(termId);
        command.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = DbValue(search);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var sections = new List<SectionOption>();

        while (await reader.ReadAsync(cancellationToken))
        {
            sections.Add(new SectionOption(
                SectionId: ReadInt32(reader, "SectionID"),
                SectionCode: ReadString(reader, "SectionCode"),
                SubjectId: ReadInt32(reader, "SubjectID"),
                SubjectCode: ReadString(reader, "SubjectCode"),
                SubjectTitle: ReadString(reader, "SubjectTitle"),
                Units: ReadDecimal(reader, "Units"),
                TermId: ReadInt32(reader, "TermID"),
                SchoolYear: ReadString(reader, "SchoolYear"),
                SemesterName: ReadString(reader, "SemesterName"),
                InstructorId: ReadNullableInt32(reader, "InstructorID"),
                EmployeeNo: ReadNullableString(reader, "EmployeeNo"),
                InstructorName: ReadNullableString(reader, "InstructorName"),
                Capacity: ReadInt32(reader, "Capacity"),
                EnrolledCount: ReadInt32(reader, "EnrolledCount"),
                IsActive: ReadBoolean(reader, "IsActive")));
        }

        return sections;
    }

    public static async Task<int> CreateEnrollmentAsync(
        int studentId,
        int termId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_CreateEnrollment", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
        command.Parameters.Add("@TermID", SqlDbType.Int).Value = termId;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The enrollment was not created.");

        return ReadInt32(reader, "EnrollmentID");
    }

    public static async Task<int> AddEnrollmentSubjectAsync(
        int enrollmentId,
        int sectionId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_AddEnrollmentSubject", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@EnrollmentID", SqlDbType.Int).Value = enrollmentId;
        command.Parameters.Add("@SectionID", SqlDbType.Int).Value = sectionId;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The subject was not added.");

        return ReadInt32(reader, "EnrollmentSubjectID");
    }

    public static async Task RemoveEnrollmentSubjectAsync(
        int enrollmentSubjectId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_RemoveEnrollmentSubject", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@EnrollmentSubjectID", SqlDbType.Int).Value = enrollmentSubjectId;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The subject was not dropped.");
    }

    public static async Task SubmitEnrollmentAsync(
        int enrollmentId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await ExecuteEnrollmentActionAsync(
            "dbo.sp_SubmitEnrollment", enrollmentId, actorUserId, cancellationToken);
    }

    public static async Task DropEnrollmentAsync(
        int enrollmentId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await ExecuteEnrollmentActionAsync(
            "dbo.sp_DropEnrollment", enrollmentId, actorUserId, cancellationToken);
    }

    public static async Task CompleteEnrollmentAsync(
        int enrollmentId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await ExecuteEnrollmentActionAsync(
            "dbo.sp_CompleteEnrollment", enrollmentId, actorUserId, cancellationToken);
    }

    private static async Task ExecuteEnrollmentActionAsync(
        string procedureName,
        int enrollmentId,
        int? actorUserId,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@EnrollmentID", SqlDbType.Int).Value = enrollmentId;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The enrollment was not updated.");
    }

    public static async Task<IReadOnlyList<InstructorRecord>> GetInstructorsAsync(
        bool includeInactive = true,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetInstructors", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var instructors = new List<InstructorRecord>();

        while (await reader.ReadAsync(cancellationToken))
        {
            instructors.Add(new InstructorRecord(
                InstructorId: ReadInt32(reader, "InstructorID"),
                EmployeeNo: ReadString(reader, "EmployeeNo"),
                FirstName: ReadString(reader, "FirstName"),
                MiddleName: ReadNullableString(reader, "MiddleName"),
                LastName: ReadString(reader, "LastName"),
                FullName: ReadString(reader, "FullName"),
                Email: ReadNullableString(reader, "Email"),
                ContactNo: ReadNullableString(reader, "ContactNo"),
                Department: ReadNullableString(reader, "Department"),
                IsActive: ReadBoolean(reader, "IsActive"),
                CreatedAt: ReadDateTime(reader, "CreatedAt")));
        }

        return instructors;
    }

    public static async Task<int> UpsertInstructorAsync(
        int? instructorId,
        string employeeNo,
        string firstName,
        string? middleName,
        string lastName,
        string? email,
        string? contactNo,
        string? department,
        bool isActive,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpsertInstructor", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@InstructorID", SqlDbType.Int).Value = DbValue(instructorId);
        command.Parameters.Add("@EmployeeNo", SqlDbType.NVarChar, 20).Value = employeeNo;
        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = firstName;
        command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = DbValue(middleName);
        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = lastName;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = DbValue(email);
        command.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 20).Value = DbValue(contactNo);
        command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = DbValue(department);
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The instructor was not saved.");

        return ReadInt32(reader, "InstructorID");
    }

    public static async Task<IReadOnlyList<SubjectRecord>> GetSubjectsAsync(
        int? programId = null,
        int? yearLevelId = null,
        int? semesterId = null,
        bool includeInactive = true,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetSubjects", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@ProgramID", SqlDbType.Int).Value = DbValue(programId);
        command.Parameters.Add("@YearLevelID", SqlDbType.Int).Value = DbValue(yearLevelId);
        command.Parameters.Add("@SemesterID", SqlDbType.Int).Value = DbValue(semesterId);
        command.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = DbValue(search);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var subjects = new List<SubjectRecord>();

        while (await reader.ReadAsync(cancellationToken))
        {
            subjects.Add(new SubjectRecord(
                SubjectId: ReadInt32(reader, "SubjectID"),
                SubjectCode: ReadString(reader, "SubjectCode"),
                SubjectTitle: ReadString(reader, "SubjectTitle"),
                Units: ReadDecimal(reader, "Units"),
                LectureHours: ReadDecimal(reader, "LectureHours"),
                LabHours: ReadDecimal(reader, "LabHours"),
                ProgramId: ReadNullableInt32(reader, "ProgramID"),
                ProgramCode: ReadNullableString(reader, "ProgramCode"),
                ProgramName: ReadNullableString(reader, "ProgramName"),
                YearLevelId: ReadInt32(reader, "YearLevelID"),
                YearLevelName: ReadString(reader, "YearLevelName"),
                SemesterId: ReadInt32(reader, "SemesterID"),
                SemesterName: ReadString(reader, "SemesterName"),
                IsActive: ReadBoolean(reader, "IsActive"),
                CreatedAt: ReadDateTime(reader, "CreatedAt")));
        }

        return subjects;
    }

    public static async Task<int> UpsertSubjectAsync(
        int? subjectId,
        string subjectCode,
        string subjectTitle,
        decimal units,
        decimal lectureHours,
        decimal labHours,
        int? programId,
        int yearLevelId,
        int semesterId,
        bool isActive,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpsertSubject", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@SubjectID", SqlDbType.Int).Value = DbValue(subjectId);
        command.Parameters.Add("@SubjectCode", SqlDbType.NVarChar, 20).Value = subjectCode;
        command.Parameters.Add("@SubjectTitle", SqlDbType.NVarChar, 150).Value = subjectTitle;
        var unitsParameter = command.Parameters.Add("@Units", SqlDbType.Decimal);
        unitsParameter.Precision = 4;
        unitsParameter.Scale = 1;
        unitsParameter.Value = units;

        var lectureParameter = command.Parameters.Add("@LectureHours", SqlDbType.Decimal);
        lectureParameter.Precision = 4;
        lectureParameter.Scale = 1;
        lectureParameter.Value = lectureHours;

        var labParameter = command.Parameters.Add("@LabHours", SqlDbType.Decimal);
        labParameter.Precision = 4;
        labParameter.Scale = 1;
        labParameter.Value = labHours;
        command.Parameters.Add("@ProgramID", SqlDbType.Int).Value = DbValue(programId);
        command.Parameters.Add("@YearLevelID", SqlDbType.Int).Value = yearLevelId;
        command.Parameters.Add("@SemesterID", SqlDbType.Int).Value = semesterId;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The subject was not saved.");

        return ReadInt32(reader, "SubjectID");
    }

    public static async Task<int> UpsertProgramAsync(
        int? programId,
        string programCode,
        string programName,
        string? department,
        int yearsToComplete,
        bool isActive,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpsertProgram", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@ProgramID", SqlDbType.Int).Value = DbValue(programId);
        command.Parameters.Add("@ProgramCode", SqlDbType.NVarChar, 20).Value = programCode;
        command.Parameters.Add("@ProgramName", SqlDbType.NVarChar, 150).Value = programName;
        command.Parameters.Add("@Department", SqlDbType.NVarChar, 100).Value = DbValue(department);
        command.Parameters.Add("@YearsToComplete", SqlDbType.TinyInt).Value = yearsToComplete;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The program was not saved.");

        return ReadInt32(reader, "ProgramID");
    }

    public static async Task<int> UpsertAcademicTermAsync(
        int? termId,
        string schoolYear,
        int semesterId,
        DateTime startDate,
        DateTime endDate,
        bool isActive,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpsertAcademicTerm", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@TermID", SqlDbType.Int).Value = DbValue(termId);
        command.Parameters.Add("@SchoolYear", SqlDbType.NVarChar, 9).Value = schoolYear;
        command.Parameters.Add("@SemesterID", SqlDbType.Int).Value = semesterId;
        command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date;
        command.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate.Date;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The academic term was not saved.");

        return ReadInt32(reader, "TermID");
    }

    public static async Task<int> UpsertSectionAsync(
        int? sectionId,
        string sectionCode,
        int subjectId,
        int termId,
        int? instructorId,
        int capacity,
        bool isActive,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpsertSection", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@SectionID", SqlDbType.Int).Value = DbValue(sectionId);
        command.Parameters.Add("@SectionCode", SqlDbType.NVarChar, 30).Value = sectionCode;
        command.Parameters.Add("@SubjectID", SqlDbType.Int).Value = subjectId;
        command.Parameters.Add("@TermID", SqlDbType.Int).Value = termId;
        command.Parameters.Add("@InstructorID", SqlDbType.Int).Value = DbValue(instructorId);
        command.Parameters.Add("@Capacity", SqlDbType.Int).Value = capacity;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The section was not saved.");

        return ReadInt32(reader, "SectionID");
    }

    public static async Task<IReadOnlyList<LookupOption>> GetSemestersAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetLookups", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var semesters = new List<LookupOption>();

        while (await reader.ReadAsync(cancellationToken))
        {
            semesters.Add(new LookupOption(
                Id: ReadInt32(reader, "SemesterID"),
                Name: ReadString(reader, "SemesterName")));
        }

        return semesters;
    }

    public static async Task<IReadOnlyList<SectionScheduleRecord>> GetSectionSchedulesAsync(
        int sectionId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetSectionSchedules", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@SectionID", SqlDbType.Int).Value = sectionId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var schedules = new List<SectionScheduleRecord>();

        while (await reader.ReadAsync(cancellationToken))
        {
            schedules.Add(new SectionScheduleRecord(
                ScheduleId: ReadInt32(reader, "ScheduleID"),
                SectionId: ReadInt32(reader, "SectionID"),
                DayOfWeek: ReadTinyInt(reader, "DayOfWeek"),
                DayName: ReadString(reader, "DayName"),
                StartTime: ReadTimeSpan(reader, "StartTime"),
                EndTime: ReadTimeSpan(reader, "EndTime"),
                Room: ReadNullableString(reader, "Room")));
        }

        return schedules;
    }

    public static async Task<int> AddSectionScheduleAsync(
        int sectionId,
        int dayOfWeek,
        TimeSpan startTime,
        TimeSpan endTime,
        string? room,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_AddSectionSchedule", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@SectionID", SqlDbType.Int).Value = sectionId;
        command.Parameters.Add("@DayOfWeek", SqlDbType.TinyInt).Value = dayOfWeek;
        command.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime;
        command.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime;
        command.Parameters.Add("@Room", SqlDbType.NVarChar, 30).Value = DbValue(room);
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The schedule was not added.");

        return ReadInt32(reader, "ScheduleID");
    }

    public static async Task DeleteSectionScheduleAsync(
        int scheduleId,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_DeleteSectionSchedule", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@ScheduleID", SqlDbType.Int).Value = scheduleId;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The schedule was not deleted.");
    }

    public static async Task<IReadOnlyList<UserListRecord>> GetUsersAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetUsers", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var users = new List<UserListRecord>();

        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(new UserListRecord(
                UserId: ReadInt32(reader, "UserID"),
                Username: ReadString(reader, "Username"),
                FullName: ReadString(reader, "FullName"),
                Email: ReadNullableString(reader, "Email"),
                Role: ReadString(reader, "Role"),
                IsActive: ReadBoolean(reader, "IsActive"),
                StudentId: ReadNullableInt32(reader, "StudentID"),
                StudentNo: ReadNullableString(reader, "StudentNo"),
                StudentName: ReadNullableString(reader, "StudentName"),
                InstructorId: ReadNullableInt32(reader, "InstructorID"),
                EmployeeNo: ReadNullableString(reader, "EmployeeNo"),
                InstructorName: ReadNullableString(reader, "InstructorName"),
                CreatedAt: ReadDateTime(reader, "CreatedAt"),
                LastLoginDate: ReadNullableDateTime(reader, "LastLoginDate")));
        }

        return users;
    }

    public static async Task<int> UpsertUserAsync(
        int? userId,
        string username,
        string? passwordHash,
        string fullName,
        string? email,
        string role,
        int? studentId,
        int? instructorId,
        bool isActive,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpsertUser", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = DbValue(userId);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = DbValue(passwordHash);
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = DbValue(email);
        command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
        command.Parameters.Add("@StudentID", SqlDbType.Int).Value = DbValue(studentId);
        command.Parameters.Add("@InstructorID", SqlDbType.Int).Value = DbValue(instructorId);
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The user was not saved.");

        return ReadInt32(reader, "UserID");
    }

    public static async Task AdminResetPasswordAsync(
        int userId,
        string passwordHash,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_AdminResetPassword", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@NewPasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The password was not reset.");
    }

    public static async Task<AppSettingsRecord> GetAppSettingsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetAppSettings", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        while (await reader.ReadAsync(cancellationToken))
        {
            values[ReadString(reader, "SettingKey")] =
                ReadNullableString(reader, "SettingValue");
        }

        var pageSize = 20;
        if (values.TryGetValue("DefaultPageSize", out var pageSizeText) &&
            int.TryParse(pageSizeText, out var parsedPageSize))
        {
            pageSize = Math.Clamp(parsedPageSize, 5, 100);
        }

        return new AppSettingsRecord(
            InstitutionName: values.TryGetValue("InstitutionName", out var name) &&
                             !string.IsNullOrWhiteSpace(name)
                ? name
                : "PPIU",
            InstitutionAddress: values.GetValueOrDefault("InstitutionAddress"),
            ContactEmail: values.GetValueOrDefault("ContactEmail"),
            ContactPhone: values.GetValueOrDefault("ContactPhone"),
            DefaultPageSize: pageSize,
            Theme: string.Equals(
                values.GetValueOrDefault("Theme"),
                "Dark",
                StringComparison.OrdinalIgnoreCase)
                ? "Dark"
                : "Light");
    }

    public static async Task UpdateAppSettingsAsync(
        string institutionName,
        string? institutionAddress,
        string? contactEmail,
        string? contactPhone,
        int defaultPageSize,
        string theme,
        int? actorUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_UpdateAppSettings", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@InstitutionName", SqlDbType.NVarChar, 150).Value = institutionName;
        command.Parameters.Add("@InstitutionAddress", SqlDbType.NVarChar, 255).Value = DbValue(institutionAddress);
        command.Parameters.Add("@ContactEmail", SqlDbType.NVarChar, 100).Value = DbValue(contactEmail);
        command.Parameters.Add("@ContactPhone", SqlDbType.NVarChar, 20).Value = DbValue(contactPhone);
        command.Parameters.Add("@DefaultPageSize", SqlDbType.Int).Value = defaultPageSize;
        command.Parameters.Add("@Theme", SqlDbType.NVarChar, 10).Value = theme;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The settings were not updated.");
    }

    public static async Task<IReadOnlyList<ClassRosterItem>> GetClassRosterAsync(
        int sectionId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand("dbo.sp_GetClassRoster", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@SectionID", SqlDbType.Int).Value = sectionId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var roster = new List<ClassRosterItem>();

        while (await reader.ReadAsync(cancellationToken))
        {
            roster.Add(new ClassRosterItem(
                StudentId: ReadInt32(reader, "StudentID"),
                StudentNo: ReadString(reader, "StudentNo"),
                StudentName: ReadString(reader, "StudentName"),
                ProgramCode: ReadString(reader, "ProgramCode"),
                YearLevelName: ReadString(reader, "YearLevelName"),
                Status: ReadString(reader, "Status"),
                Grade: ReadNullableDecimal(reader, "Grade")));
        }

        return roster;
    }

    public static Task DeleteProgramAsync(int programId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteProgram", "@ProgramID", programId, actorUserId, cancellationToken);

    public static Task DeleteAcademicTermAsync(int termId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteAcademicTerm", "@TermID", termId, actorUserId, cancellationToken);

    public static Task DeleteInstructorAsync(int instructorId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteInstructor", "@InstructorID", instructorId, actorUserId, cancellationToken);

    public static Task DeleteSubjectAsync(int subjectId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteSubject", "@SubjectID", subjectId, actorUserId, cancellationToken);

    public static Task DeleteSectionAsync(int sectionId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteSection", "@SectionID", sectionId, actorUserId, cancellationToken);

    public static Task DeleteStudentAsync(int studentId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteStudent", "@StudentID", studentId, actorUserId, cancellationToken);

    public static Task DeleteUserAsync(int userId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteUser", "@UserID", userId, actorUserId, cancellationToken);

    public static Task DeleteEnrollmentAsync(int enrollmentId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteEnrollment", "@EnrollmentID", enrollmentId, actorUserId, cancellationToken);

    public static Task DeleteEnrollmentSubjectAsync(int enrollmentSubjectId, int? actorUserId, CancellationToken cancellationToken = default) =>
        ExecuteDeleteAsync("dbo.sp_DeleteEnrollmentSubject", "@EnrollmentSubjectID", enrollmentSubjectId, actorUserId, cancellationToken);

    private static async Task ExecuteDeleteAsync(
        string procedureName,
        string idParameterName,
        int id,
        int? actorUserId,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add(idParameterName, SqlDbType.Int).Value = id;
        command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value = DbValue(actorUserId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("The record was not deleted.");
    }

    private static int ReadInt32(SqlDataReader reader, string columnName) =>
        reader.GetInt32(reader.GetOrdinal(columnName));

    private static int ReadTinyInt(SqlDataReader reader, string columnName) =>
        reader.GetByte(reader.GetOrdinal(columnName));

    private static string ReadString(SqlDataReader reader, string columnName) =>
        reader.GetString(reader.GetOrdinal(columnName));

    private static bool ReadBoolean(SqlDataReader reader, string columnName) =>
        reader.GetBoolean(reader.GetOrdinal(columnName));

    private static int? ReadNullableInt32(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    private static string? ReadNullableString(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static DateTime ReadDateTime(SqlDataReader reader, string columnName) =>
        reader.GetDateTime(reader.GetOrdinal(columnName));

    private static DateTime? ReadNullableDateTime(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }

    private static TimeSpan ReadTimeSpan(SqlDataReader reader, string columnName) =>
        reader.GetTimeSpan(reader.GetOrdinal(columnName));

    private static decimal ReadDecimal(SqlDataReader reader, string columnName) =>
        reader.GetDecimal(reader.GetOrdinal(columnName));

    private static decimal? ReadNullableDecimal(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);
    }

    private static object DbValue(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static object DbValue(int? value) =>
        value.HasValue ? value.Value : DBNull.Value;

    private static object DbValue(DateTime? value) =>
        value.HasValue ? value.Value : DBNull.Value;
}

internal sealed record DashboardStats(
    int? TermId,
    string? TermName,
    int TotalStudents,
    int ActiveStudents,
    int ActivePrograms,
    int ActiveSubjects,
    int ActiveSections,
    int TotalEnrollments,
    int EnrolledCount,
    int PendingCount);

internal sealed record ActionLogEntry(
    int LogId,
    int? UserId,
    string? Username,
    string? UserName,
    string ActionType,
    string? EntityType,
    int? EntityId,
    string? Description,
    DateTime ActionDate);
