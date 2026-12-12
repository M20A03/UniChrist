# Frontend Master Plan (Phase 1 — Canonical MVC)

- **Canonical Target**: ASP.NET Core MVC Razor Views (`UniChristBackend/Views/` & `UniChristBackend/Areas/*/Views/`).
- **5 Isolated Workspaces**:
  1. `Public` (`_PublicLayout.cshtml`): Institutional homepage, About, Academics, Programme Details, Admissions, Research, Campus Life, Placements, News/Details, Contact, Search, 404, Privacy, Login.
  2. `Student` (`_StudentLayout.cshtml`): Collapsible sidebar, Dashboard, Attendance & Margin Calculator, CIA Marks & SGPA Calculator, Yellow/Blue Forms, all 12 SRS modules, Retained Services Directory, Sample ID Card.
  3. `Faculty` (`_FacultyLayout.cshtml`): Dashboard, Timetable, Availability Overrides, Attendance Register, CIA Marks Entry, Student Leave Form Reviews, Grievance Queue.
  4. `HOD` (`_HodLayout.cshtml`): Department Dashboard, Faculty Workload, Approvals & SLA Cursor Escalation, Department Analytics & Leave Approvals.
  5. `Admin` (`_AdminLayout.cshtml`): System Dashboard, User & Role Management (Search, Filter, Add-User Preview Modal), Approvals, Bookings, Audit Logs.
- **Centralized Demo Adapter**: `wwwroot/js/unichrist-store.js` (`UniChristDemoStore`) synchronizes demonstration workflows across workspaces until Phase 2 DB persistence.
