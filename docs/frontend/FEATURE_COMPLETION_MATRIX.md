# UniChrist 2.0 — Feature Completion Matrix (7-State Taxonomy)

**Allowed States**: `Not Started` | `Design Implemented` | `Interaction Implemented` | `Browser Tested` | `Visual QA Passed` | `Backend Integration Pending` | `Fully Integrated`

> [!NOTE]
> Verified on `.NET 8.0.428` SDK + Playwright Chromium (`1255`) at `http://127.0.0.1:5000` (`31` public routes, `2` invalid-slug `404`s, `4` RBAC redirects, cross-role isolation, `4` role workspaces, `19` student routes, `8` viewports `320px–1920px`, `0` console errors) and visually inspected across `5` desktop/mobile screenshots (`Independent Critic: PASS`). `mysql` server persistence remains `Backend Integration Pending` until Phase 2.

| Feature / Module | Workspace | Current Status | Notes |
|---|---|---|---|
| Flagship Public Homepage (Hero, Finder, 6 Schools, News/Events) | Public | `Visual QA Passed` | Programme Finder, 6 BYC Schools, News/Events links, 1-row mobile header |
| Accessible Mega Menu (`About` & `Academics`) + Mobile Drawer | Public | `Visual QA Passed` | ARIA, hover intent, arrow keys, `Escape`, 44px mobile targets |
| Dedicated About Subpages (`History`, `VisionMission`, `Leadership`) | Public | `Browser Tested` | Breadcrumbs + cross-links; Leadership marked Demo Directory |
| 6 Academic Schools, 6 Departments & 11 Unique Programme Pages + 404 | Public | `Visual QA Passed` | Dedicated `DepartmentDetails.cshtml`; unknown slugs return HTTP `404` |
| Admissions Journey (5 Distinct Views + `/admissions/apply`) | Public | `Browser Tested` | Distinct `Process`, `Eligibility`, `Fees`, `SelectionProcess`, `Faq` views |
| Unique News Articles, Events & Announcements | Public | `Browser Tested` | Individual `/news/details/{slug}` & `/events/details/{slug}` |
| Global Public Search (`/search`) | Public | `Browser Tested` | Supports `?q=`/`?cat=` URL params on both MVC and static Vercel preview |
| Student Dashboard, Attendance, SGPA, Yellow/Blue Forms | Student | `Visual QA Passed` | Connected to `UniChristDemoStore`; `Backend Integration Pending` |
| 12 Core SRS Modules (4 DB-wired + 8 Demo-wired) | Student | `Browser Tested` | Bookstore & Cafeteria interactions tested; Phase 2 DB pending |
| Faculty Portal (Timetable, Overrides, Attendance, Marks, Requests) | Faculty | `Browser Tested` | Content & route verified; `Backend Integration Pending` |
| HOD Portal (Workload, Approvals, SLA Cursor, Analytics) | HOD | `Browser Tested` | Content & route verified; `Backend Integration Pending` |
| Admin Portal (Users, Bookings, Approvals, Audit Logs) | Admin | `Browser Tested` | Content & route verified; `Backend Integration Pending` |
