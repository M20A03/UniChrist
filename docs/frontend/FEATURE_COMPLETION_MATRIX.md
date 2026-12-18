# UniChrist 2.0 — Feature Completion Matrix (7-State Taxonomy)

**Allowed States**: `Not Started` | `Design Implemented` | `Interaction Implemented` | `Browser Tested` | `Visual QA Passed` | `Backend Integration Pending` | `Fully Integrated`

> [!NOTE]
> Verified on `.NET 8.0.428` SDK + Playwright Chromium at `http://127.0.0.1:5000`: `62 public routes, 2 404s, 6 Mega Menus + Escape, Programme Finder, Search ?q=BCA, 4 RBAC redirects, cross-role isolation, Student/Faculty/HOD/Admin E2E workflows, 8 viewports, 0 console errors, 20 full-page catalogue screenshots saved.` Static export (`scripts/export_static_preview.py`) generated `93` canonical pages with `0` `href="#"` and `0` `__RequestVerificationToken`. Phase 2 MySQL 8.0 and 9 integration jobs now pass on isolated CI; production database access and deployment remain blocked. The frontend browser suite passed Chromium, Firefox and WebKit on the prior tested revision; the newest reduced-motion assertion and live-recovery run are still pending.

| Feature / Module | Workspace | Current Status | Notes |
|---|---|---|---|
| Flagship Public Homepage (Hero, Finder, 6 Schools, News/Events) | Public | `Visual QA Passed` | Alternating editorial bands, Programme Finder, 6 BYC Schools, News/Events links |
| Accessible 6-Panel Mega Menu + Mobile Drawer | Public | `Visual QA Passed` | All 6 categories (`About`, `Academics`, `Admissions`, `Research`, `Campus Life`, `Placements`) + `Escape` |
| Dedicated About Subpages (`History`, `VisionMission`, `Leadership`, `Governance`, `Accreditation`, `YeshwanthpurCampus`) | Public | `Visual QA Passed` | Dedicated Razor views + breadcrumbs; Leadership marked Demo Directory |
| 6 Academic Schools, 6 Departments & 11 Unique Programme Pages + 404 | Public | `Visual QA Passed` | Dedicated `DepartmentDetails.cshtml`, UG/PG/Doctoral/Finder/Calendar; unknown slugs return `404` |
| Dedicated Research, Placements, Campus Life & Contact Subpages | Public | `Visual QA Passed` | Deleted generic `TopicDetail.cshtml`; 19 dedicated Razor views + searchable Contact directory |
| Admissions Journey (Distinct Views + `/admissions/apply` + `/admissions/enquiry`) | Public | `Visual QA Passed` | Distinct `Process`, `Eligibility`, `Fees`, `SelectionProcess`, `Faq`, `Enquiry` views |
| Unique News Articles, Events & Announcements | Public | `Browser Tested` | Individual `/news/details/{slug}` & `/events/details/{slug}` |
| Global Public Search (`/search`) | Public | `Browser Tested` | Supports `?q=`/`?cat=` URL params on both MVC and static Vercel preview |
| Student Dashboard, Attendance, SGPA, Yellow/Blue Forms | Student | `Visual QA Passed` | Connected to `UniChristDemoStore`; `Backend Integration Pending` |
| 12 Core SRS Modules (4 DB-wired + 8 Demo-wired) | Student | `Browser Tested` | Bookstore & Cafeteria interactions tested; Phase 2 DB pending |
| Faculty Portal (Timetable, Overrides, Attendance, Marks, Requests) | Faculty | `Browser Tested` | Content & route verified; `Backend Integration Pending` |
| HOD Portal (Workload, Approvals, SLA Cursor, Analytics) | HOD | `Browser Tested` | Content & route verified; `Backend Integration Pending` |
| Admin Portal (Users, Bookings, Approvals, Audit Logs) | Admin | `Browser Tested` | Content & route verified; `Backend Integration Pending` |

| Seven-scene campus helix ribbon | Public | `Browser Tested` | Seven supplied scenes; four moving slices per photo; scroll-linked 3D; mobile static/snap fallback; reduced-motion reset. Targeted exported-MVC sub-suite passed Chromium, Firefox and WebKit at 390/700/1440 widths, including reduced-motion checks. |
| Seven-scene campus gallery zoom-parallax | Public | `Browser Tested` | Seven photo layers and depth sequence; desktop scroll progress; mobile grid; no wheel/touch interception. Targeted cross-browser export test pending. |
| Events 3D wheel carousel | Public | `Browser Tested` | Thirteen source-linked event records; search/schedule filters; scoped keyboard; mobile/tablet snap; local pointer tilt; confirmed venue labels and explicit unknowns. Targeted cross-browser export test pending. |
| Phase 3 academic-feed first-empty baseline | Student / Faculty | `Browser Tested` | Regression verifies that the first academic notification after an empty feed dispatches a refresh; Chromium, Firefox and WebKit browser checks passed. |
| Faculty attendance/marks → student live records | Student / Faculty | `Backend Integration Pending` | Synthetic two-student HTTP journey added for batch attendance, zero score, correction, invalid-score rejection and cross-student isolation; latest live-recovery run is queued/pending. |
