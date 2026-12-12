# UniChrist 2.0 — Feature Completion Matrix (7-State Taxonomy)

**Allowed States**: `Not Started` | `Design Implemented` | `Interaction Implemented` | `Browser Tested` | `Visual QA Passed` | `Backend Integration Pending` | `Fully Integrated`

> [!NOTE]
> Because `dotnet`, `node`, and `mysql` are not installed on the current CachyOS Linux host (`ISS-001`), no feature is marked `Browser Tested` or `Visual QA Passed` yet.

| Feature / Module | Workspace | Current Status | Notes |
|---|---|---|---|
| Flagship Public Homepage (Hero, Finder, 6 Schools, News/Events) | Public | `Interaction Implemented` | Programme Finder, 6 BYC Schools, News/Events links |
| Accessible Mega Menu (`About` & `Academics`) + Mobile Drawer | Public | `Interaction Implemented` | ARIA, hover intent, arrow keys, Escape, 44px mobile targets |
| Dedicated About Subpages (`History`, `VisionMission`, `Leadership`) | Public | `Interaction Implemented` | Breadcrumbs + cross-links; Leadership marked Demo Directory |
| 6 Academic Schools & 11 Unique Programme Pages + 404 Handling | Public | `Interaction Implemented` | Unknown codes return HTTP 404 (`NotFoundPage`) |
| Admissions Journey & `/admissions/apply` Pathway | Public | `Interaction Implemented` | Non-official demo preview + official `christuniversity.in` link |
| Unique News Articles, Events & Announcements | Public | `Interaction Implemented` | Individual `/news/details/{slug}` & `/events/details/{slug}` |
| Global Public Search (`/search`) | Public | `Interaction Implemented` | Searches Programmes, Schools, News, Events, Admissions, Contact |
| Student Dashboard, Attendance, SGPA, Yellow/Blue Forms | Student | `Interaction Implemented` | Connected to `UniChristDemoStore`; `Backend Integration Pending` |
| 12 Core SRS Modules (4 DB-wired + 8 Demo-wired) | Student | `Interaction Implemented` | Cafeteria/Faculty/Grievance/Parking DB-wired; 8 via `UniChristDemoStore` |
| Faculty Portal (Timetable, Overrides, Attendance, Marks, Requests) | Faculty | `Interaction Implemented` | Validation & cross-workspace `UniChristDemoStore` sync |
| HOD Portal (Workload, Approvals, SLA Cursor, Analytics) | HOD | `Interaction Implemented` | Dept/course filter + Leave Form final approval |
| Admin Portal (Users, Bookings, Approvals, Audit Logs) | Admin | `Interaction Implemented` | Search, role filter, Add-User preview modal |
