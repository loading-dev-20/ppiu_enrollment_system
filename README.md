# PPIU Enrollment System

A Windows Forms student enrollment management system for Phnom Penh International University.

It provides a dashboard and Admin/Registrar workflows for:

- Students and student IDs
- Enrollments, subjects, and enrollment status changes
- Programs
- Subjects
- Sections and section schedules
- Instructors
- Academic terms
- Reports: activity log, enrollment summary, and class roster
- Users and roles
- Institution and application settings
- Light and Dark themes

The application uses **.NET 10 WinForms**, **SQL Server LocalDB**, and **Microsoft.Data.SqlClient**.

---

## Prerequisites

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express LocalDB (installed with SQL Server Express or Visual Studio)
- Visual Studio with the **.NET desktop development** workload, or the `dotnet` CLI
- `sqlcmd` or SQL Server Management Studio for the database scripts

The solution contains an `.slnx` file. Open it with a recent Visual Studio version, or open `PPIU_Enrollment_System/PPIU_Enrollment_System.csproj` directly.

---

## Fresh setup

### 1. Clone

```powershell
git clone https://github.com/loading-dev-20/ppiu_enrollment_system.git
cd ppiu_enrollment_system
```

### 2. Create the database

The following scripts create and seed a fresh LocalDB database. **Script 00 drops the existing `PPIUEnrollmentDB` database** and should only be used for a fresh setup.

Run from the repository root:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\00_ResetDatabase.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\01_Tables.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\02_StoredProcedures.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\03_SeedData.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\04_Verify.sql"
```

Alternatively, open each script in SQL Server Management Studio and run them in that order.

The helper script `scripts/setup-database.ps1` performs the same fresh setup:

```powershell
.\scripts\setup-database.ps1 -Reset
```

If PowerShell blocks local scripts, run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\setup-database.ps1 -Reset
```

### 3. Build and run

```powershell
dotnet restore
dotnet build PPIU_Enrollment_System.slnx
dotnet run --project PPIU_Enrollment_System\PPIU_Enrollment_System.csproj
```

Or open `PPIU_Enrollment_System.slnx` in Visual Studio and press **F5**.

### 4. Sign in

Fresh seed accounts:

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin@123` |
| Registrar | `registrar` | `Registrar@123` |

Change these passwords after the first setup. The Admin account can manage users and reset passwords from the **Users** page.

---

## Connection string

The default connection is in `PPIU_Enrollment_System/App.config`:

```xml
<add name="PPIUEnrollmentDB"
     connectionString="Server=(localdb)\MSSQLLocalDB;Database=PPIUEnrollmentDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=10;"
     providerName="Microsoft.Data.SqlClient" />
```

If your SQL Server instance has a different name, update `Server=` in this file and rerun the database scripts against that server.

---

## Existing database upgrades

Fresh installs already include the current schema. For an older database, run the migrations in order:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\05_AddStudentIdNumber.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\06_AddAppSettings.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\02_StoredProcedures.sql"
```

Then run `04_Verify.sql` to inspect the seeded records.

---

## Project layout

```text
Database/                       SQL schema, procedures, seed, verification, migrations
Docs/                           Feature requirements and the Admin SQL Cookbook
PPIU_Enrollment_System/         WinForms application
  Data/                         Database access, models, password hashing, preferences
  *.Designer.cs                 Designer-based forms and shared controls
  ThemeManager.cs               Light/Dark theme application
  App.config                    LocalDB connection string
scripts/setup-database.ps1      Fresh database setup helper
```

---

## Useful documentation

- `Docs/Database/AdminSQLCookbook.md` — SQL commands for adding, editing, deleting, and cleaning up data without the app
- `Docs/Students/requirement.md` — Students page behavior
- `Docs/Enrollments/requirement.md` — Enrollments page behavior

---

## Security notes

- The seed passwords are intentionally simple for local development. Change them.
- Do not commit a GitHub personal access token, database passwords, or production connection strings.
- Remember Me stores only the username in `%LOCALAPPDATA%\PPIUEnrollmentSystem\remembered-login.txt`.
- Theme and institution settings are stored in `dbo.AppSettings`.
- Admin Delete actions are permanent and enforce database dependency checks.

---

## Troubleshooting

### LocalDB is not installed

Install SQL Server Express LocalDB, then run the scripts again. Verify with:

```powershell
sqllocaldb info
```

### `Cannot open database "PPIUEnrollmentDB"`

Run `Database/00_ResetDatabase.sql` through `04_Verify.sql` in order, or check the `Server=` value in `App.config`.

### `dotnet` cannot find the .NET 10 SDK

Install the .NET 10 SDK from Microsoft and verify:

```powershell
dotnet --list-sdks
```

### Visual Studio cannot open `.slnx`

Open `PPIU_Enrollment_System/PPIU_Enrollment_System.csproj` directly, or update Visual Studio to a version that supports `.slnx`.

### The database shows old columns or missing settings

For an existing database, run the upgrade scripts in the **Existing database upgrades** section.
