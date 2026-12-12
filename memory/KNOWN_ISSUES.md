# Known Issues & Blockers

| ID | Category | Description | Severity | Status |
|---|---|---|---|---|
| ISS-001 | Runtime Blocker | `dotnet` SDK, `mysql`/`mariadb`, and `node`/`npm` are not installed on the current CachyOS Linux host, blocking local `dotnet build`, `dotnet test`, MySQL execution, and Playwright runs. | High | Open (Host Environment) |
| ISS-002 | Deployment Inconsistency | `vercel.json` serves the legacy static `unichrist-web/public/` snapshot at `https://unichrist.vercel.app/`, whereas the canonical app is ASP.NET Core MVC (`UniChristBackend/`). | Medium | Documented (Requires Phase 2 / Deployment decision) |
| ISS-003 | Partial Backend Wiring | 8 of 12 SRS modules (Bookstore, Medical, Lost & Found, Events, Clubs, Academic Resources, plus Yellow/Blue Forms & Faculty Attendance/Marks) currently use `UniChristDemoStore` (`localStorage`) in Phase 1 and await Phase 2 MySQL persistence. | Medium | Expected (Phase 1 Scope) |
| ISS-004 | Visual QA Pending | Playwright desktop & mobile screenshots (`320px–1920px`) have not yet been captured or visually inspected due to `ISS-001`. | Medium | Pending Execution |
| ISS-005 | Schema Count Conflict | `Assessment-1_Synopsis_SRS_UniChrist.pdf` lists 18 core tables; `DBMS_CIA1_DatabaseDesign_Team12_UniChrist.pdf` lists 34 tables; `UniChristDbContext` currently has 20 `DbSet`s. Needs reconciliation in Phase 2. | Low | Documented |
