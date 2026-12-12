# User Requirements Register

| ID | Requirement | Source | Priority | Status | Acceptance Criteria |
|---|---|---|---|---|---|
| REQ-001 | Canonical frontend in ASP.NET Core MVC Razor Views | Master Prompt / Sprint 1–2 | High | Implemented | 65 `.cshtml` views under `UniChristBackend/Views` & `Areas` |
| REQ-002 | Institutional design system (`#0B2343`, `#164B82`, `#C5A059`, `#F6F5F1`, `Source Serif 4`, `Inter`) | `AGENTS.md` / Phase 1 | High | Implemented | `design-tokens.css` + `unichrist-ui.css`, zero neon/AI-slop |
| REQ-003 | Five isolated workspaces (Public, Student, Faculty, HOD, Admin) with no public role switchers | Master Prompt / Phase 1 | High | Implemented | 5 separate layouts; `[Authorize(Roles=...)]` on protected areas |
| REQ-004 | Complete Public Website (Home, About, Academics, Programme Details, Admissions, Research, Campus Life, Placements, News/Details, Contact, Search, 404, Privacy, Login) | Phase 1 Sec 7 | High | Implemented (Needs live QA) | All public routes render without dead links |
| REQ-005 | All 12 Core SRS Campus Modules (Cafeteria, Bookstore, Medical, Lost & Found, Library, Parking, Events, Clubs, Faculty Location, Grievances, Resources, Campus Map) | SRS PDF / Phase 1 Sec 9 | High | Implemented (4 DB-wired, 8 Demo-wired) | Complete interactive UIs + centralized `UniChristDemoStore` |
| REQ-006 | Schedule-based Faculty Location Engine (no hardware tracking) | SRS PDF Guide Note #1 | High | Implemented | `FacultyLocationService` + `sp_GetFacultyCurrentLocation` |
| REQ-007 | Yellow & Blue Leave Forms connected between Student and Faculty/HOD previews | Phase 1 / Sprint 2 | High | Implemented (Demo Store) | Submitting in `/student/forms` updates `/faculty/requests` & `/hod/analytics` |
| REQ-008 | Subject-wise SGPA Calculator with zero-credit validation | Phase 1 Sec 8 | Medium | Implemented | Validates credits >= 0, GP 0–10, rejects total credits = 0 |
| REQ-009 | Attendance Register & CIA Marks Entry workflows in Faculty Portal | Sprint 2 Priority 1 | High | Implemented (Demo Store) | Course -> Section -> Register/Marks validation & demo save |
| REQ-010 | HOD Department Analytics & SLA Cursor Escalation | Sprint 2 / Master Prompt | High | Implemented | Dept/course filter + `sp_EscalateOverdueGrievancesCursor` |
| REQ-011 | Admin User Management with search, role filter, Add-User preview modal | Sprint 2 Priority 1 | High | Implemented | Search, role filter, modal validation |
| REQ-012 | Zero `href="#"` dead links and zero `localhost` hardcodes in C# | Phase 1 Sec 15 | High | Verified (Static) | Python static audit: 0 `href="#"`, 0 `localhost` in `.cs` |
| REQ-013 | Responsive design (`320px` to `1920px`) with collapsible mobile sidebar drawer | Phase 1 Sec 16 | High | Implemented (Needs Playwright run) | `ucPortalSidebar` drawer + `responsive-portal.css` |
| REQ-014 | Canonical MySQL 8.0+ database (`unichrist_db`) with PK/FK/UNIQUE/CHECK constraints | Master Prompt Sec 8 | High | Implemented (Pending MySQL run) | `UniChrist_MySQL_Schema.sql` (Phase 2 execution) |
| REQ-015 | Stored Procedures (`sp_PlaceCafeteriaOrder`, `sp_GetFacultyCurrentLocation`, `sp_LodgeGrievanceTicket`, `sp_UpdateParkingOccupancy`) | Master Prompt Sec 8 | High | Implemented (Pending MySQL run) | `UniChrist_Procedures_Triggers_Views.sql` |
| REQ-016 | Database Triggers (Cafeteria stock, Grievance audit, Library inventory, Input validation) | Master Prompt Sec 8 | High | Implemented (Pending MySQL run) | 5 triggers defined in SQL script |
| REQ-017 | Analytical Views (`vw_LiveFacultyLocations`, `vw_CafeteriaLiveQueue`, `vw_ActiveGrievancesSLA`, `vw_ParkingOccupancySummary`, etc.) | Master Prompt Sec 8 | High | Implemented (Pending MySQL run) | 6 views defined in SQL script |
| REQ-018 | Meaningful MySQL Cursor (`sp_EscalateOverdueGrievancesCursor`) | Master Prompt Sec 8 | High | Implemented (Pending MySQL run) | Cursor escalates >48h open grievances |
| REQ-019 | PBKDF2 password hashing & Cookie-based RBAC authentication | Master Prompt Sec 10 | High | Implemented (Pending runtime test) | `PasswordService` + `AccountController` |
| REQ-020 | Automated testing: 30+ xUnit cases + Playwright E2E + 10-page QA report | Master Prompt Sec 11E | High | Authored (Pending execution) | `UniChristServiceTests.cs` + `verify_unichrist_e2e.js` |
| REQ-021 | Academic Deliverables (SRS, ERD, BCNF, COCOMO, FPA, PERT/Gantt, Diary, Viva, 3 PPTs) | Master Prompt Sec 11–12 | High | Authored in `docs/assessment/` | Needs live screenshots once app runs |
| REQ-022 | Permanent AI Memory & Context Engine | Memory Task | High | Implemented | `AGENTS.md`, `.agents/rules/*`, `memory/*`, `docs/requirements/*` |
