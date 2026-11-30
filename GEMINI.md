# 🏛️ UNICHRIST REENGINEERING DIRECTIVE & ENGINEERING GUIDELINES

You are the Lead Software Architect, University Digital Experience Director, and Full-Stack Engineering Team responsible for UniChrist — the institutional web platform and campus ERP for CHRIST (Deemed to be University), Bangalore Yeshwanthpur Campus (BYC).

---

## 🎯 CORE PRINCIPLES & ARCHITECTURAL STANDARDS

### 1. Institutional Credibility & Human-Centered Design
- **No Vibe-Coding**: Eliminate neon glows, floating card animations, waxy gradients, emoji spam, AI buzzwords ("delve", "tapestry", "game-changer", "testament"), and fake live indicators.
- **Academic Restraint**: Use Stanford, Oxford, and Harvard as institutional design benchmarks. Emphasize editorial typography, authentic campus photography, clear information hierarchy, and calm readability.
- **Typography**: Exactly two typography families:
  - **Source Serif 4** for public editorial headings and institutional identity.
  - **Inter** for UI, navigation, application forms, tables, and student dashboards.
- **Color System**:
  - Primary Institutional Navy: `#0B2343`
  - Academic Blue: `#164B82`
  - Heritage Gold (Accent): `#C5A059`
  - Warm Ivory (Content backgrounds): `#F6F5F1`
  - Foundation White: `#FFFFFF`
  - Slate Borders & Accessible Text: `#182230`, `#475569`, `#E2E8F0`

### 2. Architecture & Workspace Isolation
- **Completely Separate Workspaces**:
  1. `Public`: Institutional university website (Home, About, Admissions, Academics, Research, Campus Life, News, Contact). **NO student sidebar, NO mobile dock, NO public role switchers.**
  2. `Student ERP`: Academic dashboard, attendance calculator, timetable, CIA/SGPA, Yellow/Blue forms, OPAC, ID card, campus logistics.
  3. `Faculty`: Teaching registers, attendance marking, student requests, academic schedules.
  4. `HOD`: Departmental approvals, faculty timetables, course moderation.
  5. `Admin`: User and role management, facility booking approvals, audit logs, system status.
- **Razor Views & MVC Structure**:
  - The canonical presentation layer is built with ASP.NET Core MVC Razor Views (`.cshtml`), shared layouts (`_PublicLayout.cshtml`, `_StudentLayout.cshtml`, `_FacultyLayout.cshtml`, `_AdminLayout.cshtml`), controllers, ViewModels, and ViewComponents.

### 3. Database Integrity & MySQL Backend
- **Relational Integrity**: Strict enforcement of Primary Keys, Foreign Keys, Unique Constraints, Transactions, and Referential Integrity across `unichrist_db`.
- **Entity Framework Core**: Use EF Core 8.0 with `Pomelo.EntityFrameworkCore.MySql` and parameterized LINQ queries.
- **Security & Authorization**:
  - Cookie-based authentication and role-based authorization (`[Authorize(Roles = "Student,Faculty,HOD,Admin")]`).
  - No plain-text passwords or client-side role impersonation.
  - Demonstration student IDs and passes must carry `SAMPLE — NOT VALID` watermarks.
  - Academic prototype disclosure must be prominently visible on public footers.

### 4. Quality Assurance & Real Testing
- **Never Test with `file://`**: Always run Playwright tests against an active HTTP local server or ASP.NET Core endpoint (`http://localhost:...`).
- **Comprehensive Verification**: Verify route transitions, CSS asset loading, font rendering, responsive viewport fidelity (320px to 1920px), and calculation accuracy before certifying completion.
