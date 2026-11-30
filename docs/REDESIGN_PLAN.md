# UNICHRIST 2.0 — MASTER ARCHITECTURE & REDESIGN PLAN

## 1. Design System & Tokens
- **Typography**:
  - Headings: `Source Serif 4` & `Cinzel` (Editorial Institutional Serif).
  - Body & UI: `Inter` & `Plus Jakarta Sans` (Clean, highly legible sans-serif).
  - Scale: Hero (56–64px), Section Headings (28–36px), Subheadings (20–24px), Body (16px), Caption/Meta (13–14px). No unreadable 10px micro-text for crucial information.
- **Color Palette**:
  - Institutional Navy: `#0B2343` (Dominant institutional brand)
  - Academic Blue: `#164B82` (Interactive highlights)
  - Heritage Gold: `#C5A059` (Controlled accent for crests and badges)
  - Warm Ivory / Paper: `#F6F5F1` / `#FFFFFF` (Clean, content-first backgrounds)
  - Slate Borders: `#E2E8F0` / `#CBD5E1`
  - Text Hierarchy: Primary `#182230`, Secondary `#475569`, Muted `#64748B`.
- **Spacing & Grids**:
  - Max container width: `1320px` centered.
  - Consistent 8px baseline spacing (`8px`, `16px`, `24px`, `32px`, `48px`, `64px`).
  - Card border radius: `6px–8px` (eliminating rounded pill bubble aesthetics).

---

## 2. 3-Tier Independent User Workspaces

### Tier 1: Public University Portal (`/` or `#public`)
- **Target Audience**: Prospective students, parents, visiting academics, public stakeholders.
- **Key Sections**:
  1. Utility Navigation Bar (Students, Faculty, Alumni, Library, Contacts, Language, Accessibility).
  2. Institutional Brand Lockup (Official Gold Star-Candle Emblem + CHRIST Wordmark + Estd. 2022 BYC).
  3. Primary Navigation (About, Admissions, Academics, Research, Campus Life, Placements, Contact).
  4. Editorial Hero (Real aerial photography from prompt + Excellence and Service tagline).
  5. Verified Facts Counter (1969 University, 2022 BYC, NAAC A+, 6 Campuses, 30,000+ Students).
  6. Campus Facilities Mosaic (`prompt_academic_excellence.jpg`, `prompt_life_at_christ.jpg`, `prompt_campus_aerial.jpg`).
  7. Academic Schools Directory (Sciences, Business, Commerce).
  8. Verified Notices & Academic Calendar.
  9. Gateway to Authenticated Student Workspace.
  10. Institutional Footer with official address, grievance links, and prototype disclosures.

### Tier 2: Student ERP Workspace (`/student` or `#student`)
- **Target Audience**: Enrolled scholars.
- **Key Experience**:
  - Daily Timetable (Live schedule with room numbers and faculty).
  - Attendance Compliance Monitor (85% threshold with buffer calculator).
  - Marks & SGPA / CGPA Target Predictor.
  - Form Submissions (Yellow Medical Form & Blue Event Form with real file attachment upload).
  - Examination Desk (Hall Ticket & COE Grade Cards marked `SAMPLE - NOT VALID`).
  - Central Library OPAC & Campus Services.

### Tier 3: Faculty & Departmental Administration (`/admin` or `#admin`)
- **Target Audience**: Course instructors, HODs, campus administrators.
- **Key Experience**:
  - Department Class Registers.
  - Form Review & Verification Dashboard (Approve / Reject Blue & Yellow claims).
  - Room Allocation & Lecture Schedules.
  - Central Notice Publishing Desk.

---

## 3. Frontend Architecture Refactoring

1. **Eliminate Python Build Overwrite Hazard**:
   - Make `unichrist-web/public/index.html` the canonical frontend source.
   - Separate styles into clean semantic modules (`design-tokens.css`, `public-portal.css`, `student-workspace.css`).
2. **Deep-Link URL & Browser History Routing**:
   - Implement `window.location.hash` and HTML5 `history.pushState` routing so that clicking "Back" in browser navigates smoothly between pages.
   - Bookmarkable URLs for all 47 modules.
3. **Accessibility (WCAG 2.2 Level AA)**:
   - Ensure color contrast ratios $\ge 4.5:1$.
   - Interactive focus outlines (`:focus-visible`).
   - Remove `user-scalable=no` from viewport meta tag to enable pinch-to-zoom on mobile devices.
   - Full keyboard navigation (Tab, Enter, Escape).

---

## 4. Implementation Stages
- **Stage 1**: CSS Design Tokens & Stylesheet Modularization.
- **Stage 2**: Deep-Link History & Routing Engine.
- **Stage 3**: Refined Public Homepage & Navigation Menus.
- **Stage 4**: Refined Student Academic Workspace (ERP).
- **Stage 5**: Faculty & HOD Workflow Console.
- **Stage 6**: Verification, Automated Testing & Documentation.
