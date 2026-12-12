# UniChrist — Visual QA Screenshot Catalogue (Phase 1)

**Captured Against:** Active local ASP.NET Core MVC server (`http://127.0.0.1:5000`) via Playwright (`tests/verify_unichrist_e2e.js`)  
**Total Catalogue Screenshots:** 20 full-page captures (`tests/screenshots/catalogue/`)  
**Viewports Tested Across Suite:** `320px`, `360px`, `390px`, `768px`, `1024px`, `1280px`, `1440px`, `1920px` (`0` horizontal overflow, `0` console errors)

---

## 1. Public Institutional Website (9 Captures)

| Page / Route | Viewport | Screenshot File | Visual QA Notes |
| :--- | :--- | :--- | :--- |
| Home (`/`) | Desktop (`1440px`) | [public-home-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-home-desktop.png) | Institutional hero, 6-school index, programme discovery, editorial bands. |
| Home (`/`) | Mobile (`390px`) | [public-home-mobile-390.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-home-mobile-390.png) | Inspected: stacked responsive sections, readable typography, zero overflow. |
| About Governance (`/about/governance`) | Desktop (`1440px`) | [public-about-governance-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-about-governance-desktop.png) | Dedicated governance layout and statutory body structure. |
| Programme Finder (`/academics/programmes`) | Desktop (`1440px`) | [public-programme-finder-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-programme-finder-desktop.png) | Interactive level/school/keyword filtering across BYC programmes. |
| Admissions Process (`/admissions/process`) | Desktop (`1440px`) | [public-admissions-process-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-admissions-process-desktop.png) | Dedicated step-by-step admissions timeline and guidelines. |
| Research Publications (`/research/publications`) | Desktop (`1440px`) | [public-research-publications-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-research-publications-desktop.png) | Inspected: searchable publication library with school/year filters and metadata. |
| Placements Recruitment (`/placements/recruitment`) | Desktop (`1440px`) | [public-placements-recruitment-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-placements-recruitment-desktop.png) | Inspected: dedicated interactive recruitment timeline & eligibility bands. |
| Campus Gallery (`/campus-life/gallery`) | Desktop (`1440px`) | [public-campus-gallery-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-campus-gallery-desktop.png) | Inspected: editorial photography layout with authentic BYC campus assets. |
| Contact (`/contact`) | Desktop (`1440px`) | [public-contact-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/public-contact-desktop.png) | Searchable BYC office directory, metro directions, and visitor enquiry form. |

---

## 2. Student Portal (5 Captures)

| Page / Route | Viewport | Screenshot File | Visual QA Notes |
| :--- | :--- | :--- | :--- |
| Student Dashboard (`/student/dashboard`) | Desktop (`1440px`) | [student-dashboard-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/student-dashboard-desktop.png) | Inspected: personalized greeting, attendance bar, today's schedule, notifications, service shortcuts. |
| Student Dashboard (`/student/dashboard`) | Mobile (`390px`) | [student-dashboard-mobile-390.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/student-dashboard-mobile-390.png) | Mobile drawer navigation and responsive KPI/schedule cards. |
| Attendance (`/student/attendance`) | Desktop (`1440px`) | [student-attendance-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/student-attendance-desktop.png) | Inspected: subject-wise attendance progress tracks and 85% margin calculator. |
| Clubs (`/student/campus/clubs`) | Desktop (`1440px`) | [student-clubs-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/student-clubs-desktop.png) | Inspected: club profile view and application status tracker. |
| Campus Map (`/student/campus/map`) | Desktop (`1440px`) | [student-map-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/student-map-desktop.png) | Interactive block and room locator. |

---

## 3. Faculty, HOD & Admin Portals (6 Captures)

| Page / Route | Viewport | Screenshot File | Visual QA Notes |
| :--- | :--- | :--- | :--- |
| Faculty Dashboard (`/faculty/dashboard`) | Desktop (`1440px`) | [faculty-dashboard-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/faculty-dashboard-desktop.png) | Inspected: clean layout with `DEMO-FAC-001` identity; server KPIs show `0` without live seeded MySQL. |
| Faculty Timetable (`/faculty/dashboard/timetable`) | Desktop (`1440px`) | [faculty-timetable-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/faculty-timetable-desktop.png) | Teaching timetable and slot structure. |
| HOD Dashboard (`/hod/dashboard`) | Desktop (`1440px`) | [hod-dashboard-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/hod-dashboard-desktop.png) | Inspected: clean layout with `DEMO-HOD-001` identity; server KPIs show `0` without live seeded MySQL. |
| HOD Faculty (`/hod/dashboard/faculty`) | Desktop (`1440px`) | [hod-faculty-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/hod-faculty-desktop.png) | Departmental faculty and workload view. |
| Admin Dashboard (`/admin/dashboard`) | Desktop (`1440px`) | [admin-dashboard-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/admin-dashboard-desktop.png) | Inspected: clean layout with `Demo System Administrator` identity; server KPIs show `0` without live seeded MySQL. |
| Admin Approvals (`/admin/dashboard/approvals`) | Desktop (`1440px`) | [admin-approvals-desktop.png](file:///home/mayankr/Documents/Course%20Projects/UniChrist/tests/screenshots/catalogue/admin-approvals-desktop.png) | Role-gated approvals and XSS-hardened dynamic rendering. |
