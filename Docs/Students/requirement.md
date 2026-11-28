# Students Page — Requirements

**Status:** Implemented from the requirement defaults on 2026-11-28, including the optional Admin-editable Student ID field. No PNG mockup was supplied; the page can be restyled when one is available.
**Project:** PPIU Enrollment System (WinForms, .NET 10, SQL Server LocalDB)
**Mockup:** None supplied; default layout implemented.
**Last updated:** 2026-11-28

---

## 1. Purpose

Provide a Students page where staff can find, review, add, and maintain student records in the existing `PPIUEnrollmentDB` database. The page opens from the **Students** item in the sidebar and reuses the existing dashboard shell.

## 2. Scope

### In scope

- Student list with search, filters, and pagination.
- View a student's profile and enrollment history (read-only history).
- Add a student.
- Edit a student.
- Change a student's status.
- Optional Student ID field, visible in the student list, Student Details, and Add/Edit; editable by Admin only.
- Empty, loading, error, and success states.
- Role-aware behavior using the signed-in user.

### Out of scope (for this page)

- Creating or editing enrollments. That belongs to the future Enrollments page.
- Grades, reports, academic-term maintenance, and user management.
- Hard-deleting students. The database has no delete procedure; use status changes instead.
- Student portal account management.
- Photo, guardian, or other fields not present in the current schema.
- Any database schema or stored-procedure change without prior approval.

## 3. Navigation and page shell

- Clicking **Students** in the sidebar opens the Students page.
- The existing dark-red header, charcoal sidebar, PPIU branding, and Logout button remain visible.
- The sidebar **Students** item becomes active; **Dashboard** returns to the existing dashboard.
- Other sidebar items remain visual placeholders for later tasks.
- Implemented as a `UserControl` (`StudentsView`) hosted inside the existing dashboard content area, not a new top-level window.
- The current dashboard content is hidden while the Students page is shown and restored when returning to Dashboard.

## 4. Roles and permissions

The signed-in user is available as `UserAccount` (`UserId`, `Role`, `FullName`, `Email`). The current user's `UserId` must be passed to the write procedures as `@ActorUserID`.

### Implemented v1 matrix

| Action | Admin | Registrar |
|---|---|---|
| View/search/filter students | Yes | Yes |
| View student details and enrollment history | Yes | Yes |
| Add student | Yes | Yes |
| Edit student | Yes | Yes |
| Change student status | Yes | Yes |
| View Student ID | Yes | Yes |
| Edit Student ID | Yes | No (read-only) |
| Delete student | No (not supported) | No (not supported) |
| Create enrollment | No (future page) | No (future page) |

**Confirmed for this build:** Admin and Registrar share the permissions above. No UI role restriction was added.

## 5. Page layout (functional)

No PNG was supplied; the page uses a clean default layout consistent with the existing PPIU theme. The page provides:

- Page title **Students** and a short subtitle such as “Manage student records.”
- Primary **Add Student** action.
- **Refresh** action for the list.
- Search box and filters: Program, Year Level, Student Status.
- **Search** and **Reset** actions.
- Student data grid with the agreed columns.
- Pagination controls and a result count.
- Row actions: View, Edit, Change Status. An Enroll action is future/out of scope.
- Empty, loading, and error states.
- Add/Edit form (modal dialog) with an Admin-editable Student ID field.
- Student details view/panel (per mockup), including the Student ID.
- Change Status dialog/confirmation.

## 6. Student list

### Data source

Use `dbo.sp_GetStudents` with:

- `@Search` — matches Student No, Student ID, First Name, Last Name, or Email.
- `@ProgramID` — optional filter.
- `@YearLevelID` — optional filter.
- `@StudentStatusID` — optional filter.
- `@PageNumber` — starts at 1.
- `@PageSize` — default 20, maximum 200.

The procedure returns student rows plus `TotalCount` for pagination.

### Recommended columns

| Column | Source | Notes |
|---|---|---|
| Student No | `StudentNo` | Read-only; unique. |
| Student ID | `StudentIdNumber` | Optional; Admin-editable; blank when not set. |
| Full Name | `FullName` | First + optional Middle + Last. |
| Sex | `Sex` | Display `Male`/`Female`; optional column per mockup. |
| Email | `Email` | Optional. |
| Contact No | `ContactNo` | Optional. |
| Program | `ProgramCode` / `ProgramName` | Final display format per mockup. |
| Year Level | `YearLevelName` | |
| Status | `StatusName` | Badge recommended. |
| Date Admitted | `DateAdmitted` | `dd MMM yyyy`. |
| Actions | — | View, Edit, Change Status. |

**Implemented v1 columns:** Student No, Student ID, Full Name, Email, Program (code), Year Level, Status, and Date Admitted. Sex and Contact No are shown in the details view. Row actions are provided by the View/Edit/Change Status action bar below the grid; double-clicking a row also opens details.

### Search, filters, and paging

- Search is triggered by the Search button and the Enter key.
- Filters combine with search using AND.
- Applying a new search or filter combination resets the page to 1; filters are applied with Search.
- Reset clears search and filters and reloads page 1.
- The list shows “Showing X–Y of N students” and Previous/Next controls.
- Default page size 20; no page-size selector in v1.
- The procedure currently sorts by `LastName`, `FirstName`, `StudentNo`. Column sorting is not supported by the procedure; if the mockup requires sortable columns, use client-side sorting on the current page or request a procedure change before implementing.
- The procedure searches Student No, Student ID, First Name, Last Name, and Email. Searching Middle Name or Contact No would require a procedure change; flag it if the mockup expects it.

### Row actions

- **View** — opens the student details view.
- **Edit** — opens the edit form for the selected student.
- **Change Status** — opens the status-change confirmation.
- **Enroll** — not implemented in v1; hide or disable it, or mark it as coming later. Do not create enrollment records from this page.
- No hard-delete action.

## 7. Add Student

### Fields

| Field | Database column | Required | Notes |
|---|---|---|---|
| Student No | `StudentNo` | Auto | Generated as `STU-YYYY-####` when left blank; unique. Read-only after creation. |
| Student ID | `StudentIdNumber` | No | Optional; unique when supplied; max 30. Editable by Admin only; Registrar sees it read-only. |
| First Name | `FirstName` | Yes | Max 50. |
| Middle Name | `MiddleName` | No | Max 50. |
| Last Name | `LastName` | Yes | Max 50. |
| Sex | `Sex` | Yes | `M` or `F`; display Male/Female. |
| Birth Date | `BirthDate` | No | Date; must not be in the future. |
| Address | `Address` | No | Max 255. |
| Contact No | `ContactNo` | No | Max 20. |
| Email | `Email` | No | Max 100; validate format if supplied. Not unique in the database. |
| Program | `ProgramID` | Yes | Dropdown from `sp_GetPrograms`. |
| Year Level | `YearLevelID` | Yes | Dropdown from `sp_GetLookups`. |
| Status | `StudentStatusID` | Yes | Default `Active`; dropdown from `sp_GetLookups`. |
| Date Admitted | `DateAdmitted` | Yes | Default today; not in the future recommended. |

`CreatedAt` and `UpdatedAt` are system-managed and not editable.

### Behavior

- Default status: Active.
- Default Date Admitted: today.
- Student No is displayed as “Auto-generated” until saved; after creation show the generated number.
- Student ID is optional, unique when supplied, and max 30 characters. Admin can set it; Registrar sees a read-only field.
- Save calls `dbo.sp_CreateStudent` with the current user's `UserId` as `@ActorUserID`. The procedure stores the Student ID only when the actor is an active Admin.
- On success: close the form, refresh page 1, and show a success message with the generated Student No.
- On failure: keep the form open, show a friendly validation/database message, and do not lose entered values.
- Cancel closes without saving.

## 8. Edit Student

- Load the selected student with `dbo.sp_GetStudentByID`.
- Pre-fill all editable fields.
- Student No is read-only; `sp_UpdateStudent` does not change it.
- Student ID is editable for Admin and read-only for Registrar. The procedure ignores ID changes from non-Admin actors and preserves the existing value.
- Save calls `dbo.sp_UpdateStudent` with the current user's `UserId` as `@ActorUserID`.
- On success: close the form, refresh the list and any open details view, and show a success message.
- On failure: keep the form open and show a friendly message.
- Cancel/Esc closes without saving.
- The Edit form may include Status. For status-only changes, prefer the dedicated Change Status action so the audit log records `STATUS_CHANGE`.

## 9. Student details

Read-only profile view for the selected student, using `dbo.sp_GetStudentByID`:

- Student No, Student ID, Full Name, Sex, Birth Date, Email, Contact No, Address.
- Program, Year Level, Status, Date Admitted.
- Created At / Updated At (optional).

Enrollment history, read-only, using `dbo.sp_GetStudentEnrollments`:

| Column | Source |
|---|---|
| Term | `TermName` |
| Enrollment Date | `EnrollmentDate` |
| Status | `StatusName` |
| Total Units | `TotalUnits` |
| Remarks | `Remarks` |

- Empty history: “No enrollments yet.”
- Details actions: Edit, Change Status, Close. No Enroll action in v1.
- Details open as a modal dialog.

## 10. Change Status

- Show current status and a dropdown of Active, Inactive, Graduated, Dropped.
- Require a selection different from the current status.
- Confirm before saving.
- Call `dbo.sp_SetStudentStatus` with the current user's `UserId` as `@ActorUserID`.
- On success: refresh list/details, update the badge, show a success message, and let the dashboard activity log show the `STATUS_CHANGE` entry.
- No hard delete. Use Inactive, Dropped, or Graduated instead.
- If the mockup shows a Delete button, flag it before implementation; deleting requires a database change and approval.

## 11. Validation and business rules

- First Name and Last Name are required; trim whitespace; reject whitespace-only values.
- Sex must be `M` or `F`.
- Program, Year Level, and Status are required and must come from the existing lookups.
- Student No is unique; the database enforces this. Auto-generation is preferred.
- Email is optional and not unique; validate format only if provided.
- Student ID is optional and unique when supplied; enforce the 30-character limit. Only Admin may set or change it.
- Contact No is optional and not unique; enforce the 20-character database limit.
- Birth Date cannot be in the future.
- Date Admitted defaults to today; do not allow a future date unless the institution explicitly requires it.
- Respect database maximum lengths and show field-level errors.
- Handle SQL errors such as duplicate Student No or invalid lookup values with friendly messages; never show raw SQL exception text.
- No direct table updates from the UI; use the existing stored procedures.

## 12. Database contract (approved additions included)

| Procedure | Use |
|---|---|
| `dbo.sp_GetStudents` | Paginated list with search and filters. |
| `dbo.sp_GetStudentByID` | Load one student for details/edit; returns `StudentIdNumber`. |
| `dbo.sp_CreateStudent` | Insert a student; auto-generates Student No if blank; accepts optional `@StudentIdNumber`; logs `CREATE`. |
| `dbo.sp_UpdateStudent` | Update student fields; does not change Student No; accepts `@StudentIdNumber` for Admin; logs `UPDATE`. |
| `dbo.sp_SetStudentStatus` | Change status; logs `STATUS_CHANGE`. |
| `dbo.sp_GetStudentEnrollments` | Read-only enrollment history. |
| `dbo.sp_GetPrograms` | Program dropdown/filter; use `@IncludeInactive = 1` where existing records may reference inactive programs. |
| `dbo.sp_GetLookups` | Year Levels and Student Statuses for dropdowns/filters. |

Constraints and rules:

- `Students.StudentNo` is unique.
- `Students.StudentIdNumber` is optional `NVARCHAR(30)`, unique when not null via filtered index `UX_Students_StudentIdNumber`.
- `Students.ProgramID`, `YearLevelID`, and `StudentStatusID` are required foreign keys.
- Student statuses: Active, Inactive, Graduated, Dropped.
- Enrollment statuses (for history only): Pending, Enrolled, Dropped, Completed.
- There is no student delete procedure.
- There are no photo, guardian, or portal-account fields in `Students`.

Approved schema change: the optional `StudentIdNumber` column and its unique filtered index were added. `sp_CreateStudent` and `sp_UpdateStudent` apply the value only when `@ActorUserID` belongs to an active Admin; non-Admin updates preserve the existing value.

## 13. UX states and feedback

- **Loading:** show a loading message/overlay; disable conflicting actions; keep the shell responsive.
- **Empty:** “No students found.” with Add Student and Reset Filters actions.
- **Error:** inline error banner with a Retry action; preserve filters.
- **Success:** inline banner or toast; refresh the affected data.
- **Busy:** disable Save/Refresh while a database call is running; show a wait cursor if appropriate.
- **Confirmation:** the dedicated Change Status dialog requires an explicit Save; unsaved-change prompts are not part of v1.
- **No delete:** no destructive student deletion in v1.
- **Dates:** display as `dd MMM yyyy` unless the mockup specifies otherwise.
- **Sex:** display Male/Female while storing M/F.
- **Status:** use colored status text; colors follow the existing theme.
- **Keyboard:** Enter searches; Esc closes dialogs; Save is the default action in forms; logical tab order.
- **Layout:** content anchors/resizes with the 1280×700 shell; no clipped controls at the minimum size.

## 14. Accessibility and testability

Suggested AutomationIds for UI Automation and manual testing:

- Page: `studentsPage`, `lblStudentsTitle`, `lblStudentsSubtitle`.
- Toolbar: `txtStudentSearch`, `cboProgramFilter`, `cboYearLevelFilter`, `cboStatusFilter`, `btnStudentSearch`, `btnStudentReset`, `btnAddStudent`, `btnRefreshStudents`.
- Grid/paging: `dgvStudents`, `lblStudentCount`, `btnPrevStudentPage`, `btnNextStudentPage`, `lblStudentPageInfo`.
- Row actions: `btnViewStudent`, `btnEditStudent`, `btnChangeStatus`.
- Student form: `dlgStudent`, `txtStudentNo`, `txtStudentIdNumber`, `txtFirstName`, `txtMiddleName`, `txtLastName`, `cboSex`, `dtpBirthDate`, `txtAddress`, `txtContactNo`, `txtEmail`, `cboProgram`, `cboYearLevel`, `cboStudentStatus`, `dtpDateAdmitted`, `btnSaveStudent`, `btnCancelStudent`, `lblStudentFormError`.
- Details: `studentDetailsPanel`, `dgvStudentEnrollments`, `btnCloseStudentDetails`.
- Status: `dlgChangeStatus`, `cboNewStudentStatus`, `btnConfirmStatusChange`, `btnCancelStatusChange`.

Use standard WinForms controls and accessible labels. The page should be testable without relying on screen coordinates.

## 15. Acceptance criteria

1. Students in the sidebar opens the page inside the existing shell; Students is active; Dashboard returns to the dashboard; other sidebar items remain placeholders.
2. The list loads the three seeded students with the agreed columns, including Student ID, total count, and pagination.
3. Search by Student No, Student ID, first name, last name, or email works; Program/Year Level/Status filters combine correctly; Reset clears them and returns to page 1.
4. Empty results show the empty state; database errors show a retryable error state.
5. Add Student validates required fields and formats, auto-generates a unique Student No, saves via `sp_CreateStudent`, refreshes the list, and writes a `CREATE` action log entry.
6. Edit Student pre-fills from `sp_GetStudentByID`, keeps Student No read-only, saves via `sp_UpdateStudent`, refreshes the list/details, and writes an `UPDATE` action log entry.
7. Student details shows the profile and enrollment history; no enrollment records can be created from this page.
8. Change Status requires confirmation, calls `sp_SetStudentStatus`, updates the list/details, and writes a `STATUS_CHANGE` action log entry.
9. No hard-delete action exists.
10. The current user's `UserId` is passed as `@ActorUserID`; role restrictions match the confirmed matrix.
11. Build completes with 0 warnings and 0 errors; login and dashboard behavior are unchanged.
12. The finished page uses the existing PPIU theme; no PNG mockup was supplied for pixel matching.
13. Admin can set or change the optional Student ID; Registrar sees it read-only; duplicate IDs are rejected.

## 16. Resolved defaults

The build used these defaults; revisit if a mockup or policy change requires different behavior.

1. **Roles:** Admin and Registrar both have full v1 page permissions.
2. **Add/Edit layout:** Modal dialogs (fixed size, centered on the dashboard).
3. **Grid columns/order:** Student No, Student ID, Full Name, Email, Program code, Year Level, Status, Date Admitted. Sex and Contact No are in Details.
4. **Search scope:** Student No, Student ID, First Name, Last Name, and Email, matching `sp_GetStudents`.
5. **Sorting:** Fixed procedure order; no sortable grid columns.
6. **Delete:** No hard delete; use status changes.
7. **Student No:** Auto-generated only; read-only in the UI.
8. **Unsupported fields:** Photo, guardian, and portal-account fields are omitted; no schema changes.
9. **Enroll action:** Not shown on this page; future Enrollments feature.
10. **Page size:** 20, with Previous/Next; no selector.
11. **Student ID:** Optional, unique when supplied, max 30; Admin-only editing; shown in the list, Details, and Add/Edit.

## 17. Mockup handoff (future)

- The implemented Students page is available from the sidebar and uses the existing shell with a 1060×628 content layout.
- If a PNG is supplied later (suggested name: `students-page.png`), compare it against the current schema and procedures and flag unsupported fields before changing code.
- Include the full page and any add/edit/details/status dialogs or panels in the mockup.
- No database change will be made for visual-only requests.

## 18. Implementation notes

- Reuse the existing `DashboardForm` shell and sidebar; the Students page should feel like part of the same app.
- Use ADO.NET with `Microsoft.Data.SqlClient` and the existing `App.config` connection string.
- Add read/write methods in the existing `Data/Database.cs` style; call stored procedures, not inline CRUD SQL.
- Pass `UserAccount.UserId` as `@ActorUserID` for create, update, and status changes.
- Keep the login and dashboard behavior unchanged.
- Built and tested with UI Automation against the IDs above.
- New code: `StudentsView` plus modal Add/Edit, Details, and Change Status dialogs. Approved changes: added `Students.StudentIdNumber` with a unique filtered index and updated the student procedures.
