# UniChrist — Frontend Test & Verification Report (Phase 1)

**Verification Target:** Canonical ASP.NET Core 8.0 MVC Application (`UniChristBackend`) + Exported Static Preview (`unichrist-web/public`)  
**Latest Verified Build & E2E Run:** 2026-12-12 (against `http://127.0.0.1:5000`)

---

## 1. Build & Static Export Verification

| Check | Command | Observed Result |
| :--- | :--- | :--- |
| .NET 8 Build | `dotnet build UniChristBackend/UniChristBackend.csproj` | **PASSED** (`0` Error(s)) |
| Static Preview Export | `python3 scripts/export_static_preview.py --base-url http://127.0.0.1:5000` | **PASSED** (`93` canonical MVC pages exported, `0` `href="#"`, `0` `__RequestVerificationToken`) |

---

## 2. Playwright E2E Suite Results

**Command:** `BASE_URL=http://127.0.0.1:5000 npm test` (`tests/verify_unichrist_e2e.js`)  
**Exact Output:**
> `PASS: 62 public routes, 2 404s, 6 Mega Menus + Escape, Programme Finder, Search ?q=BCA, 4 RBAC redirects, cross-role isolation, Student/Faculty/HOD/Admin E2E workflows, 8 viewports, 0 console errors, 20 full-page catalogue screenshots saved.`

### Coverage Summary
- **Public Routes:** 62 routes verified returning HTTP 200 with expected content; 2 invalid slugs verified returning HTTP 404.
- **Navigation & Accessibility:** All 6 Mega Menus (`About`, `Academics`, `Admissions`, `Research`, `Campus Life`, `Placements`) + `Escape` key dismissal verified.
- **Public Interactions:** Programme Finder filtering and Site Search (`?q=BCA`) verified.
- **Security & RBAC:** 4 unauthenticated portal redirects and cross-role isolation verified.
- **Workspace Workflows:** Student, Faculty, HOD, and Admin E2E workflows executed with `0` console errors.
- **Responsive Viewports:** Tested across 8 viewports (`320px`, `360px`, `390px`, `768px`, `1024px`, `1280px`, `1440px`, `1920px`).
- **Visual QA Catalogue:** 20 full-page screenshots saved in `tests/screenshots/catalogue/` and catalogued in [VISUAL_QA_CATALOGUE.md](file:///home/mayankr/Documents/Course%20Projects/UniChrist/docs/frontend/VISUAL_QA_CATALOGUE.md).

---

## 3. Observed Limitations (Honest Scope)
- **Server-Rendered Dashboard KPIs in Offline Preview:** In `faculty-dashboard-desktop.png`, `hod-dashboard-desktop.png`, and `admin-dashboard-desktop.png`, server-side EF Core KPI counters display `0` when running without a live seeded MySQL 8.0 database (Phase 2 scope).
- **Live Vercel Deployment:** Localhost MVC + static export (`93` pages) were verified locally; live Vercel (`https://unichrist.vercel.app/`) will reflect these changes only after user-approved `git push`.
