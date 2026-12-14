# UniChrist — Primary Persistent Engineering Directives

## 1. Project Identity
- **Platform**: UniChrist — Integrated Campus Life & Location Services Management System
- **Institution**: CHRIST (Deemed to be University), Bangalore Yeshwanthpur Campus (BYC)
- **Course**: `BCA381-4` (DBMS Project, Class `4BCA-B`, Academic Year 2025–2029)
- **Guide**: Dr Hemanth K S | **Team**: Mayank Raj Gupta (`2543115`), Sonti Sri Lakshmi Aslesha (`2543140`), Aadiya Naresh (`2543163`)
- **Repository**: `https://github.com/M20A03/UniChrist`

## 2. Canonical Architecture & Current Phase
- **Canonical Frontend**: ASP.NET Core 8.0 MVC Razor Views (`UniChristBackend/Views/`, `UniChristBackend/Areas/*/Views/`), shared layouts (`_PublicLayout`, `_StudentLayout`, `_FacultyLayout`, `_HodLayout`, `_AdminLayout`), and `wwwroot/css/unichrist-ui.css`.
- **Backend & Database**: C# ASP.NET Core + EF Core 8 (`Pomelo.EntityFrameworkCore.MySql`) + MySQL 8.0+ (`unichrist_db`) with stored procedures, triggers, views, and cursors.
- **Current Approved Phase**: Phase 2 and Phase 3 recovery, explicitly authorized by the user. Preserve existing data; additive schema changes only unless separately approved. Never use real university credentials for testing.

## 3. Approved Design & Feature Preservation
- **Design System**: Navy `#0B2343`, Academic Blue `#164B82`, Heritage Gold `#C5A059`, Warm Ivory `#F6F5F1`, White `#FFFFFF`, Text `#182230` / `#475569`, Borders `#E2E8F0`.
- **Typography**: `Source Serif 4` (headings) + `Inter` (UI, forms, tables).
- **Five Isolated Workspaces**: `Public` (no role switchers), `Student`, `Faculty`, `HOD`, `Admin`.
- **12 Core SRS Modules**: Smart Cafeteria, Bookstore, Medical Room, Lost & Found, Library OPAC, Smart Parking, Campus Events, College Clubs, Faculty Timetable & Location (schedule-based), Grievance Management, Academic Resources, Campus Map — plus retained student ERP features.

## 4. Mandatory Documents to Read on Startup
1. `memory/PROJECT_CONTEXT.md`
2. `memory/USER_REQUIREMENTS.md`
3. `memory/DECISIONS.md`
4. `memory/PROGRESS.md`
5. `memory/KNOWN_ISSUES.md`
6. `memory/SESSION_HANDOFF.md`
7. Relevant files in `docs/requirements/` (`SRS.md`, `UNIVERSITY_RUBRIC.md`, `DATABASE_DESIGN.md`, `FRONTEND_MASTER_PLAN.md`, `REQUIREMENTS_TRACEABILITY.md`).

## 5. Testing, Security & Completion Criteria
- Never test with `file://`. Run Playwright against an active HTTP server across `320px–1920px`.
- Zero `href="#"` dead links; every button must perform a real action.
- Label demo/mock data clearly (`DEMONSTRATION DATA` / `SAMPLE — NOT VALID`).
- Never fabricate build, database, or test results. Update `memory/PROGRESS.md`, `memory/KNOWN_ISSUES.md`, and `memory/SESSION_HANDOFF.md` at the end of every task.


## 6. Mandatory four-part engineering loop
1. Context: read this file, the memory files and requirements; inspect runtime, branch, schema, deployment and current tests before modifying anything.
2. Execution: small, single-purpose modules; reuse existing services; preserve canonical MVC design and real server-side persistence.
3. Built-in critic: review correctness, concurrency and edge cases, authorization/ownership/secret handling, accessibility and visual craft. Record flaws, fix them and rerun affected tests; do not invent scores.
4. Exit condition: automated tests against a running HTTP app with isolated MySQL, release regression, deployment readiness and an evidence-based critic assessment of at least 9/10 in every dimension before declaring full completion. If credentials, backup, verified source content or runtime evidence are unavailable, record the blocker; never claim completion.
Game-specific A2A/tile rules do not apply to UniChrist. Do not redesign a functioning university architecture into a game protocol.


## Certification checkpoint — 15 December 2026
Main recovery merged; Android SDK correction passed. Web/backend post-merge CI and Android test APK are green on their respective commits. See `docs/certification/FINAL_RELEASE_CERTIFICATE.md` and original acceptance matrix. Full release remains BLOCKED: production revision, backup/restore, authorized accounts, verified campus content, and complete acceptance/security/UI/performance evidence. Final certification workflow reuses all four CI suites and fails closed on incomplete independent evidence. Do not start Phase 4 or represent a test APK as a production distribution.
