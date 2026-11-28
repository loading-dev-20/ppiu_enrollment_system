# Enrollments Page — Requirements and Implementation

**Status:** Implemented on 2026-11-28 from the existing database procedures.
**Project:** PPIU Enrollment System (WinForms, .NET 10, SQL Server LocalDB)
**Mockup:** None supplied; default layout implemented.
**Last updated:** 2026-11-28

---

## 1. Purpose

Provide a page where staff can view student enrollments and manage the enrollment workflow: create a pending enrollment, add or drop subjects, submit it, drop it, or complete it. The page opens from the **Enrollments** item in the existing dashboard shell.

## 2. Scope

### In scope

- Enrollment list with search, term/status filters, and pagination.
- Create a new pending enrollment for an active student and academic term.
- View/manage enrollment details and subject records.
- Add an available section subject to a pending/enrolled enrollment.
- Drop an individual subject.
- Submit a pending enrollment.
- Drop a pending/enrolled enrollment.
- Complete an enrolled enrollment.
- Loading, empty, error, and success states.
- Role-aware behavior using the signed-in user.

### Out of scope

- Editing enrollment term or student after creation.
- Reopening dropped/completed enrollments.
- Grade entry or grade changes; grades are read-only here.
- Bulk enrollment.
- Attendance, billing, or academic-term maintenance.
- Hard-deleting enrollment records from the UI.
- Database schema or stored-procedure changes.

## 3. Roles

| Action | Admin | Registrar |
|---|---|---|
| View/search/filter enrollments | Yes | Yes |
| View enrollment details | Yes | Yes |
| Create enrollment | Yes | Yes |
| Add/drop subjects | Yes | Yes |
| Submit/drop/complete enrollment | Yes | Yes |
| Change grades | No (Grades page later) | No (Grades page later) |

Both roles pass the current `UserAccount.UserId` as `@ActorUserID` to write procedures.

## 4. Layout

- Page title **Enrollments** and subtitle “Manage student enrollments.”
- Primary **New Enrollment** action and **Refresh**.
- Search box: Student No or student name.
- Term and Status filters plus Search/Reset.
- Enrollment grid:
  - Student No
  - Student Name
  - Program
  - Term
  - Enrollment Date
  - Status
  - Units
- **Manage Enrollment** action for the selected row; double-click also opens it.
- Result count and Previous/Next pagination; default page size 20.
- Empty state, loading state, inline error with Retry, and success message.

## 5. New Enrollment

- Modal dialog: active Student, Academic Term.
- Default term: the active term; all terms are available.
- Only students with `Active` status are listed.
- Creates a `Pending` enrollment using `sp_CreateEnrollment`.
- After creation, the page refreshes and opens **Manage Enrollment** so subjects can be added immediately.
- Duplicate student+term enrollments are rejected by the database and shown inline.

## 6. Manage Enrollment

Profile:

- Student No, Student Name
- Program, Enrollment Date
- Term
- Status, Total Units
- Remarks

Subject grid:

- Section, Subject Code, Subject Title, Units, Instructor, Status, Grade.
- Grade is read-only here.

Actions:

- **Add Subject** — pending/enrolled only; chooses from active sections in the same term that have free capacity and are not already used.
- **Drop Subject** — selected enrolled subject; requires confirmation; calls `sp_RemoveEnrollmentSubject`.
- **Submit** — pending only; requires at least one enrolled subject; calls `sp_SubmitEnrollment`.
- **Drop Enrollment** — pending/enrolled only; requires confirmation; calls `sp_DropEnrollment`.
- **Complete** — enrolled only; requires confirmation; calls `sp_CompleteEnrollment`.
- **Close** — closes the dialog and refreshes the list if anything changed.

Status transitions:

- Pending → Enrolled via Submit.
- Pending/Enrolled → Dropped via Drop Enrollment.
- Enrolled → Completed via Complete.
- Dropped/Completed are terminal in this version.
- Dropping an enrollment marks its enrolled subjects as Dropped.

## 7. Subject rules

- Section must be active and belong to the enrollment term.
- Section capacity and duplicate section/subject checks are enforced by `sp_AddEnrollmentSubject`.
- UI prefilters full sections and already-used sections/subjects; the database remains the final authority.
- Dropped subjects are excluded from total units by the existing recalculation procedure.

## 8. Database contract

Uses existing procedures only:

- `sp_GetEnrollments`
- `sp_GetEnrollmentByID`
- `sp_CreateEnrollment`
- `sp_AddEnrollmentSubject`
- `sp_RemoveEnrollmentSubject`
- `sp_SubmitEnrollment`
- `sp_DropEnrollment`
- `sp_CompleteEnrollment`
- `sp_GetSections`
- `sp_GetAcademicTerms`
- `sp_GetLookups` (Enrollment Statuses)
- `sp_GetStudents` (active student picker)
- `sp_GetStudentEnrollments` (already used by Student Details)

No schema or stored-procedure changes were made.

## 9. Automation IDs

- Page: `enrollmentsPage`, `lblEnrollmentsTitle`, `lblEnrollmentsSubtitle`.
- Toolbar: `txtEnrollmentSearch`, `cboTermFilter`, `cboEnrollmentStatusFilter`, `btnEnrollmentSearch`, `btnEnrollmentReset`, `btnNewEnrollment`, `btnRefreshEnrollments`.
- Grid/paging: `dgvEnrollments`, `lblEnrollmentCount`, `btnPrevEnrollmentPage`, `btnNextEnrollmentPage`, `lblEnrollmentPageInfo`.
- Row action: `btnManageEnrollment`.
- New form: `dlgNewEnrollment`, `cboEnrollmentStudent`, `cboEnrollmentTerm`, `btnCreateEnrollment`, `btnCancelEnrollment`, `lblEnrollmentFormError`.
- Manage form: `dlgManageEnrollment`, `dgvEnrollmentSubjects`, `btnAddSubject`, `btnDropSubject`, `btnSubmitEnrollment`, `btnDropEnrollment`, `btnCompleteEnrollment`, `btnCloseEnrollment`, `lblEnrollmentMessage`.
- Add Subject: `dlgAddEnrollmentSubject`, `dgvAvailableSections`, `btnAddSelectedSubject`, `btnCancelSubject`, `lblNoSections`.

## 10. Defaults and limitations

- Default list filters: All Terms, All Statuses.
- New Enrollment defaults to the active term, but allows any existing term.
- The active-student picker loads up to 200 students (the current database has three); a searchable student picker is a future improvement.
- No program/year filter on the enrollment list because the existing `sp_GetEnrollments` does not accept those filters.
- No grade editing on this page.
- No enrollment term/student editing after creation.
- No bulk actions.
