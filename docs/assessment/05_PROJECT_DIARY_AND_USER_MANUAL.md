# UniChrist 2.0 — Project Diary, Deployment Guide & User Manual

## 1. Engineering Project Diary (Recorded Session)
| Date | Session Focus | Files Modified / Created | Database & Security Work | Problems & Resolutions |
|---|---|---|---|---|
| 2026-12-12 | Code Audit & Bloat Removal | Removed 22 redundant `unichrist-web/*.py` patch scripts, `logo_data_uri.txt`, root duplicate `index.html`. | Audited `localhost` and `href="#"` references across all views. | Eliminated duplicate HTML generation scripts that risked overwriting edits. |
| 2026-12-12 | Security & Auth Hardening | `PasswordService.cs`, `Program.cs`, `DbInitializer.cs`, `AuthApiController.cs`, `PublicControllers.cs`, `Account/Login.cshtml` | Replaced plaintext password checks with PBKDF2 (`PasswordHasher<User>`); added Cookie Auth + `[Authorize(Roles=...)]` for Student, Faculty, HOD, Admin; restricted CORS. | Localhost fallback removed from `Program.cs`; Swagger gated to `Development`. |
| 2026-12-12 | MySQL Stored Procedures, Triggers, Views & Cursor | `UniChrist_Procedures_Triggers_Views.sql` | Added `sp_GetFacultyCurrentLocation`, `sp_LodgeGrievanceTicket`, `sp_UpdateParkingOccupancy`, `sp_EscalateOverdueGrievancesCursor`, `vw_CafeteriaLiveQueue`, `vw_ActiveGrievancesSLA`, and 3 integrity triggers. | Unified MySQL 8.0+ as canonical DBMS. |
| 2026-12-12 | 4 Critical Modules & 5 Workspaces | `Services/*.cs`, `Areas/Student`, `Areas/Faculty`, `Areas/HOD`, `Areas/Admin`, `Views/*` | Wired C# services to ADO.NET SPs + EF Core transactions. Built 52 total Razor Views. | Eliminated fake JS `catch` fallbacks in `site.js`. |
| 2026-12-12 | QA & Academic Documentation | `UniChristBackend.Tests/`, `tests/verify_unichrist_e2e.js`, `docs/assessment/*` | Authored 30 xUnit test cases and Playwright responsive script. | `dotnet` and `mysql` are not installed on current CachyOS host; documented as `PENDING_EXECUTION`. |

## 2. Deployment Guide
1. **Database**: Provision MySQL 8.0+ and run `UniChrist_MySQL_Schema.sql` followed by `UniChrist_Procedures_Triggers_Views.sql`.
2. **Configuration**: Set `UNICHRIST_CONNECTION_STRING` (or `MYSQL_URL` on Railway) and `ASPNETCORE_ENVIRONMENT=Production`.
3. **Run**: `dotnet restore && dotnet build && dotnet run --project UniChristBackend`.

## 3. User Manual Summary
- **Public Portal (`/`)**: Open to all visitors; browse Admissions, Academics, Research, Campus Life, Placements, News, Contact.
- **Sign In (`/Account/Login`)**: Enter Register Number / University Email and password; system redirects automatically based on role.
- **Student Portal (`/student/dashboard`)**: Access Faculty Location (`/student/timetable`), Smart Cafeteria (`/student/cafeteria`), Grievances (`/student/grievance`), Smart Parking (`/student/parking`), Library OPAC (`/student/library`), Attendance Calculator (`/student/attendance`).
- **Faculty Portal (`/faculty/dashboard`)**: View timetable, set availability overrides (`/faculty/location`), and resolve grievances (`/faculty/grievances`).
- **HOD Portal (`/hod/dashboard`)**: Review department faculty workload and execute 48h SLA cursor escalation (`/hod/approvals`).
- **Admin Portal (`/admin/dashboard`)**: Inspect users/roles, bookings, and audit logs.
