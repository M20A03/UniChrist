---
trigger: always_on
---

# UniChrist — Project Context & Architectural Boundaries

- **Project**: UniChrist — Integrated Campus Life & Location Services Management System for CHRIST (Deemed to be University), Bangalore Yeshwanthpur Campus (BYC), Course `BCA381-4` (Class `4BCA-B`, Guide: Dr Hemanth K S).
- **Canonical Stack**: ASP.NET Core 8.0 MVC (`UniChristBackend/`), Razor Views (`.cshtml`), MySQL 8.0+ (`unichrist_db`) via EF Core 8 (`Pomelo.EntityFrameworkCore.MySql`) and `MySqlConnector`.
- **Current Approved Phase**: **FRONTEND ONLY** (Phase 1). Do not redesign the MySQL schema, create migrations, rewrite backend services, or alter production authentication without explicit user approval.
- **Workspaces**: Five isolated workspaces — `Public`, `Student` (`/student/*`), `Faculty` (`/faculty/*`), `HOD` (`/hod/*`), and `Admin` (`/admin/*`). No public role switchers.
- **12 Core SRS Modules**: Smart Cafeteria, University Bookstore, Medical Room, Lost & Found, Library OPAC, Smart Parking, Campus Events, College Clubs, Faculty Timetable & Location (schedule-based, not hardware tracking), Grievance Management, Academic Resources, Campus Map.
