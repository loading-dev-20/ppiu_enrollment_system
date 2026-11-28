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
- SQL Server Express LocalDB (installed with SQL Server Express or the Visual Studio **Data storage and processing** workload)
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

The app expects a SQL Server LocalDB database named `PPIUEnrollmentDB` and connects using **Windows Authentication**. No database username or password is required.

The scripts are in the `Database` folder and must be executed **in order**. Running only some of them leaves the application with missing tables, stored procedures, or seed data.

> **⚠ Warning: script 00 is destructive.** `00_ResetDatabase.sql` switches the existing database to single-user mode, disconnects active connections, drops `PPIUEnrollmentDB`, and creates a new empty database. Every table, procedure, and record in it is permanently deleted. Use it only for a fresh setup. If you already have data, make a backup first or use the [Existing database upgrades](#existing-database-upgrades) section instead.

Before starting:

- Close the PPIU Enrollment System application if it is running.
- Close SSMS query windows that are connected to `PPIUEnrollmentDB`.
- Open PowerShell at the repository root — the folder containing `PPIU_Enrollment_System.slnx`.
- Make sure the database scripts and the app use the same SQL Server instance.

#### 2.1 Check LocalDB and `sqlcmd`

Run these commands from PowerShell:

```powershell
sqllocaldb info
Get-Command sqlcmd
```

- `MSSQLLocalDB` should appear in the LocalDB list. LocalDB normally starts automatically, but you can start it explicitly:
  ```powershell
  sqllocaldb start MSSQLLocalDB
  ```
- `Get-Command sqlcmd` should return the path to `SQLCMD.EXE`. If it is not found, install the SQL Server command-line tools, or run the scripts with SQL Server Management Studio (SSMS) instead.

#### 2.2 What each script does

| Order | Script | What it does |
|---|---|---|
| 1 | `00_ResetDatabase.sql` | Drops the existing `PPIUEnrollmentDB` and creates a new empty database. It also enables `READ_COMMITTED_SNAPSHOT`, sets recovery to `SIMPLE`, and disables `AUTO_CLOSE`. **This permanently deletes existing local data.** |
| 2 | `01_Tables.sql` | Creates the 16 application tables, primary and foreign keys, constraints, indexes, and the student-number sequence. |
| 3 | `02_StoredProcedures.sql` | Creates or updates every stored procedure used by the app: login, students, enrollments, academic setup, reports, settings, and Admin deletes. |
| 4 | `03_SeedData.sql` | Inserts lookup values, the 2026–2027 academic terms, BSIT/BSCS programs, instructors, subjects, sections and schedules, three sample students, the `admin` and `registrar` accounts, and a sample enrollment. Re-running it is safe, but it does not overwrite rows that were edited later. |
| 5 | `04_Verify.sql` | Read-only verification. It prints database information, object and row counts, the active academic term, login accounts, programs, subjects, sections, sample students and enrollments, dashboard statistics, and recent activity log entries. It is not required for the app to run, but it is useful for confirming a successful setup. |

`05_AddStudentIdNumber.sql` and `06_AddAppSettings.sql` are upgrade scripts for older databases. The fresh-install schema already includes the Student ID column and the `AppSettings` table, so these two scripts are not part of a fresh setup.

#### 2.3 Run the scripts with `sqlcmd` (recommended)

Each command uses:

- `-S` — SQL Server instance. The default is the LocalDB instance `(localdb)\MSSQLLocalDB`.
- `-E` — Windows Authentication.
- `-b` — stop and return a non-zero exit code if a SQL error occurs.
- `-i` — the input script file.

Run the following commands **one at a time**, from the repository root. Continue only after the current command finishes successfully:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\00_ResetDatabase.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\01_Tables.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\02_StoredProcedures.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\03_SeedData.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "Database\04_Verify.sql"
```

Expected results:

1. `00_ResetDatabase.sql` prints `Dropping existing PPIUEnrollmentDB...` when the database already exists, then `Creating PPIUEnrollmentDB...` and `PPIUEnrollmentDB is ready.` On the very first run, the “Dropping” message is skipped.
2. `01_Tables.sql`, `02_StoredProcedures.sql`, and `03_SeedData.sql` finish without `Msg ... Level 16` errors.
3. `04_Verify.sql` displays multiple result grids, including a database summary, table counts, active academic term, and the seeded login accounts.

If any command reports an error, stop and fix that error before running the next script. Do not continue with a partially created database.

If your SQL Server uses a different instance name, replace the `-S` value in **every** command and update `Server=` in `PPIU_Enrollment_System/App.config`. For example, for SQL Server Express:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -b -i "Database\00_ResetDatabase.sql"
```

The app uses `Integrated Security=True`, so keep using `-E` for Windows Authentication. Do not configure a SQL login only for the setup scripts unless the application connection string is changed to use the same login.

#### 2.4 Run the scripts with SQL Server Management Studio

1. Open SSMS.
2. In **Connect to Server**, enter `(localdb)\MSSQLLocalDB` as the server name and choose **Windows Authentication**.
3. If LocalDB is not listed in the server dropdown, type `(localdb)\MSSQLLocalDB` manually.
4. Open each file from the `Database` folder with **File → Open → File**, and press **F5** to execute them in this order:
   `00_ResetDatabase.sql` → `01_Tables.sql` → `02_StoredProcedures.sql` → `03_SeedData.sql` → `04_Verify.sql`.
5. Check the **Messages** tab after each script. `04_Verify.sql` also produces result grids.
6. Close query windows connected to `PPIUEnrollmentDB` before running script 00. The script switches to `master`, but open connections can still prevent the database from being dropped.

Do not run `00_ResetDatabase.sql` a second time unless you intentionally want to erase the database and start over.

#### 2.5 Use the setup helper script

The `scripts/setup-database.ps1` helper performs the same fresh setup automatically. It checks that `sqlcmd` is available, requires the `-Reset` flag, runs scripts 00 through 04, and stops if a script fails:

```powershell
.\scripts\setup-database.ps1 -Reset
```

For a different SQL Server instance:

```powershell
.\scripts\setup-database.ps1 -Server ".\SQLEXPRESS" -Reset
```

If PowerShell blocks local scripts, run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\setup-database.ps1 -Reset
```

The helper script still deletes and recreates the database. It does not perform upgrades on an existing database.

#### 2.6 Confirm the setup

After script 00 through 04 have completed, verify the database from PowerShell:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d PPIUEnrollmentDB -Q "SELECT DB_NAME() AS DatabaseName; SELECT COUNT(*) AS TableCount FROM sys.tables;"
```

The result should show `DatabaseName = PPIUEnrollmentDB` and `TableCount = 16`. You can also check the seeded accounts:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d PPIUEnrollmentDB -Q "SELECT Username, Role, IsActive FROM dbo.Users ORDER BY Username;"
```

The result should include `admin` and `registrar`. In SSMS, the database should now appear under **Databases → PPIUEnrollmentDB → Tables**.

Finally, confirm that `PPIU_Enrollment_System/App.config` points to the same server and database:

```xml
<add name="PPIUEnrollmentDB"
     connectionString="Server=(localdb)\MSSQLLocalDB;Database=PPIUEnrollmentDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=10;"
     providerName="Microsoft.Data.SqlClient" />
```

If you used a different instance, update `Server=` before launching the app.

#### 2.7 Common fresh-setup errors

- **`sqlcmd` is not recognized** — Install SQL Server command-line tools, or use the SSMS method above.
- **`A network-related or instance-specific error`** — LocalDB may not be installed or running. Run `sqllocaldb info` and `sqllocaldb start MSSQLLocalDB`.
- **`Cannot open database "PPIUEnrollmentDB"`** — You skipped one of scripts 00–03, ran them against a different instance, or the app connection string points to another server.
- **`Login failed for user`** — Use `-E` for Windows Authentication. The application uses integrated security, not a SQL username/password.
- **`Cannot drop database ... because it is currently in use`** — Close the app and any SSMS query windows connected to `PPIUEnrollmentDB`, then rerun script 00. The script uses `SINGLE_USER` with `ROLLBACK IMMEDIATE`, but external connections can still interfere.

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
