# Known Issues & Blockers

| ID | Category | Description | Severity | Status |
|---|---|---|---|---|
| ISS-001 | Runtime Blocker | `.NET 8.0.428` SDK (`~/.dotnet`), `Node.js v26.15.0`, `npm`, and Playwright Chromium (`1255`) are installed and verified. Only `mysql`/`mariadb` server remains uninstalled on this CachyOS host for Phase 2 DB execution. | Medium | Partially Resolved (MySQL pending Phase 2) |
| ISS-002 | Deployment Lag | `unichrist-web/public/` has been updated locally with 55 static preview pages (`0` tokens, working `?q=` search, safe static login notice), while `https://unichrist.vercel.app/` still serves commit `7b05b0c` until pushed/deployed. | Low | Pending Push/Deploy |
| ISS-003 | Partial Backend Wiring | 8 of 12 SRS modules (Bookstore, Medical, Lost & Found, Events, Clubs, Academic Resources, plus Yellow/Blue Forms & Faculty Attendance/Marks) currently use `UniChristDemoStore` (`localStorage`) in Phase 1 and await Phase 2 MySQL persistence. | Medium | Expected (Phase 1 Scope) |
| ISS-004 | Visual QA | Captured and visually inspected 5 live desktop & mobile (`390px`) screenshots including the compact 1-row mobile utility header and `390px` Student Dashboard. | Medium | **Resolved** |
| ISS-005 | Schema Count Conflict | `Assessment-1_Synopsis_SRS_UniChrist.pdf` lists 18 core tables; `DBMS_CIA1_DatabaseDesign_Team12_UniChrist.pdf` lists 34 tables; `UniChristDbContext` currently has 20 `DbSet`s. Needs reconciliation in Phase 2. | Low | Documented |
