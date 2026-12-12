# UniChrist 2.0 — Public Navigation, About & Academics UI/UX Audit & Specification

**Scope**: `_PublicLayout.cshtml`, `About/Index.cshtml`, `Academics/Index.cshtml`  
**Standards Applied**: `AGENTS.md`, `.agents/rules/frontend-standards.md`, `taste-skill`, `impeccable-ui`  
**Design Tokens**: Navy `#0B2343` | Academic Blue `#164B82` | Heritage Gold `#C5A059` | Warm Ivory `#F6F5F1` | White `#FFFFFF` | Text `#182230` / `#475569` | Border `#E2E8F0`  
**Typography**: `Source Serif 4` (editorial headings) + `Inter` (UI, navigation, forms, tables)

---

## 1. Exact Defects in Current Implementation

### 1.1 `UniChristBackend/Views/Shared/_PublicLayout.cshtml`
1. **Duplicate `<h1>` Hierarchy Defect (Line 49)**: `<h1 class="christ-title">CHRIST</h1>` sits inside `<header>`, competing with each page's `<h1 class="editorial-title">`. Must be `<span class="christ-title">` so every page has exactly one semantic `<h1>`.
2. **Flat Single-Level Navigation (Lines 74–84)**: 9 flat `<a>` links with no dropdown/mega-menu structure, leaving `/about/history`, `/about/vision-mission`, `/about/leadership`, `/academics/schools`, and `/academics/departments` unreachable from global navigation.
3. **Inline Style Proliferation (Lines 35, 45, 55–60, 72–74, 86–87, 98–133)**: Heavy inline `style="..."` blocks prevent clean `:focus-visible` rings, responsive overrides, and reduced-motion rules in `unichrist-ui.css`.
4. **CLS Risk on Brand Crest (Line 46)**: `<img src="~/images/christ_official_emblem.png" ... />` lacks explicit `width` and `height` attributes.
5. **Mobile Navigation & Touch Targets (Lines 65–67, 138–152)**:
   - Toggles `nav.style.display` via inline JS rather than a CSS class (`is-open`) + `aria-expanded`.
   - No `Escape` key handler to close the mobile menu and return focus to `#pubNavToggle`.
   - Nav items lack enforced `min-height: 44px; min-width: 44px` touch targets on mobile (`<= 960px`).
6. **Footer Heading & Contrast Defects (Lines 98–134)**:
   - Uses `<h4>` directly under `<footer>` (skipping `<h2>`/`<h3>`).
   - `#64748B` text on `#07172C` background (lines 103, 130) yields ~3.4:1 contrast, failing WCAG AA. Must be `#CBD5E1` or `#94A3B8` (>= 4.5:1).
7. **Missing `aria-current="page"`**: Active nav items apply `.active` visually without `aria-current="page"`.

### 1.2 `UniChristBackend/Views/About/Index.cshtml`
1. **Title–Content Mismatch (Line 3)**: `ViewData["Title"]` is `"About & University Leadership"`, yet zero leadership profiles or links to `/about/leadership` exist on the page.
2. **No Sub-Page Wayfinding**: Combines Heritage, Vision, and Campus overview into one prose block with no secondary navigation or cards linking to `/about/history`, `/about/vision-mission`, and `/about/leadership`.
3. **CLS Risk on Campus Aerial Image (Line 40)**: `<img src="~/images/prompt_campus_aerial.jpg" ... />` lacks explicit `width`/`height` or `aspect-ratio` reservation.
4. **Static Contact Metadata (Lines 53–54)**: Telephone and email are plain text instead of `tel:` and `mailto:` links.

### 1.3 `UniChristBackend/Views/Academics/Index.cshtml`
1. **Non-Interactive Programme Pills (Lines 26–31, 49–53, 71–74, 92–95)**: Programmes render as static `<div class="prog-pill">` elements instead of `<a>` links to `/academics/programme/{code}` (e.g., `/academics/programme/BCA`), despite `AcademicsController.Programme(string? code)` already existing.
2. **Generic School Card Footers (Lines 33–36, 55–58, 76–79, 97–100)**: Every school card links only to `/admissions` instead of dedicated `/academics/schools` and `/academics/departments` views.
3. **Accessibility & Taste Defects**:
   - Decorative icons (`fa-building-columns`, `fa-briefcase`, `fa-chart-line`, `fa-brain`) lack `aria-hidden="true"`.
   - `fa-brain` on Humanities (line 98) violates `taste-skill` anti-cliché rules; replace with an editorial/academic icon (`fa-book-open`) or omit decorative heading icons.

---

## 2. Accessible Mega Menu Specification (`_PublicLayout.cshtml`)

### 2.1 Information Architecture (Top-Level & Panels)
- **Home** (`/`) — Direct link (no panel)
- **About** (Mega Menu trigger `aria-controls="mega-about"`)
  - Column 1 — *Institution*: [University Overview](/about), [History & Heritage (Estd. 1969)](/about/history), [Vision, Mission & Core Values](/about/vision-mission)
  - Column 2 — *Governance*: [University Leadership & Administration](/about/leadership), [NAAC 'A+' Accreditation](/about#accreditation), [Contact & Campus Directory](/contact)
  - Column 3 — *Featured Highlight*: BYC Campus Snapshot card (Nagasandra, Tumkur Road, Estd. 2022) + link to `/campus-life`
- **Academics** (Mega Menu trigger `aria-controls="mega-academics"`)
  - Column 1 — *Academic Structure*: [Academic Overview](/academics), [Schools of Study](/academics/schools), [Academic Departments](/academics/departments)
  - Column 2 — *Flagship Programmes*: [BCA](/academics/programme/BCA), [BSc Data Science](/academics/programme/BSCDS), [BBA Honours](/academics/programme/BBA), [BCom Finance](/academics/programme/BCOM), [MCA](/academics/programme/MCA), [MBA](/academics/programme/MBA)
  - Column 3 — *Academic Support*: [Admissions 2026](/admissions), [Research & Doctoral Cell](/research)
- **Admissions** (`/admissions`), **Research** (`/research`), **Campus Life** (`/campus-life`), **Placements** (`/placements`), **News & Events** (`/news`), **Contact** (`/contact`) — Direct links.

### 2.2 HTML & ARIA Contract
- Top-level mega menu triggers use `<button type="button" class="pub-nav-trigger" aria-expanded="false" aria-controls="mega-{id}">` paired with a fallback overview link inside the panel (never `href="#"`).
- Panel container: `<div id="mega-{id}" class="mega-menu-panel" role="region" aria-label="{Section} submenu" hidden>`.
- Active route sets `aria-current="page"` on the matching link.
- Panels are `position: absolute; left: 0; right: 0; top: 100%; z-index: 40;` under `#pubNavBar` so opening a panel causes **zero CLS**.

### 2.3 Interaction & Keyboard Rules
| Input | Behaviour |
|---|---|
| **Hover (Desktop `> 960px`)** | `mouseenter` opens panel with 120ms intent delay; `mouseleave` closes after 180ms grace period so diagonal cursor movement does not flicker. |
| **Click / Tap** | Toggles `aria-expanded` and `hidden`; clicking another trigger closes the previous panel; clicking outside closes all open panels. |
| **`Escape` Key** | Closes any open mega menu panel (or mobile drawer) and returns focus to its invoking `<button>`. |
| **Keyboard Navigation** | `Enter` / `Space` / `ArrowDown` on trigger opens panel and moves focus to the first link inside; `ArrowUp` / `ArrowDown` or `Tab` moves through links; `ArrowLeft` / `ArrowRight` on top-level triggers moves between top-level items. |
| **Mobile (`<= 960px`)** | `#pubNavToggle` opens `#pubNavBar` (`.is-open` class). Mega menu triggers act as accordion toggles (`44px` min-height tap targets, `+`/`-` chevron indicator with `aria-hidden="true"`). |
| **Reduced Motion** | `@media (prefers-reduced-motion: reduce)` disables panel opacity/transform transitions. |

---

## 3. Dedicated Page Specifications

All 5 dedicated pages use `Layout = "_PublicLayout"`, a consistent breadcrumb trail (`Home > Section > Page`), `Source Serif 4` page `<h1>`, `Inter` body/UI, Warm Ivory `#F6F5F1` / White `#FFFFFF` alternating surfaces, and `DEMONSTRATION DATA` notices where sample figures appear.

### 3.1 `/about/history` (`AboutController.History`)
- **Purpose**: Chronicle CHRIST's evolution from 1969 to BYC 2022.
- **Layout**:
  1. Editorial Header + Breadcrumb (`Home / About / History & Heritage`).
  2. **Vertical Institutional Timeline** (2-column asymmetric layout on desktop: sticky year rail on left, editorial milestone cards on right — avoiding generic 3-card rows):
     - `1969`: Founding of Christ College by CMI Congregation & St. Kuriakose Elias Chavara's educational vision.
     - `2008`: Conferred Deemed to be University status by the Ministry of Education, Government of India.
     - `2016–2022`: NAAC 'A+' Accreditation & NIRF Top-100 Multidisciplinary recognition.
     - `2022`: Establishment of Bangalore Yeshwanthpur Campus (BYC) along the Nagasandra–Tumkur Road corridor.
  3. **Related Navigation Footer Strip**: Links to `/about/vision-mission` and `/about/leadership`.

### 3.2 `/about/vision-mission` (`AboutController.VisionMission`)
- **Purpose**: Present the University Motto, Vision, Mission, and Core Values.
- **Layout**:
  1. Editorial Header + Breadcrumb (`Home / About / Vision & Mission`).
  2. **Motto & Vision Callout Banner**: Navy `#0B2343` surface with Heritage Gold `#C5A059` left border rule, displaying *"Excellence and Service"* in `Source Serif 4`.
  3. **Vision & Mission Split Grid** (2-column, `1px solid #E2E8F0` bordered cards on `#FFFFFF`).
  4. **Five Core Values List**: Faith in God, Moral Uprightness, Love of Fellow Beings, Social Responsibility, Pursuit of Excellence — rendered as an editorial numbered index (`01`–`05`) with `Inter` descriptions.

### 3.3 `/about/leadership` (`AboutController.Leadership`)
- **Purpose**: Showcase University & BYC Campus governance without unverified personal claims (labelled `DEMONSTRATION DATA — SAMPLE DIRECTORY`).
- **Layout**:
  1. Editorial Header + Breadcrumb (`Home / About / Leadership`).
  2. **University Administration Tier** (Chancellor, Vice Chancellor, Pro-Vice Chancellor, Registrar) — structured horizontal profile cards with monogram/crest placeholder (`width`/`height` fixed, zero CLS), role badge, and institutional office contact.
  3. **Yeshwanthpur Campus (BYC) Directorate** (Campus Director, Deans of Sciences, Business, Commerce, Humanities) — clean 2-column directory table/cards with office block (`Block A / B / C`) and link to `/academics/schools`.

### 3.4 `/academics/schools` (`AcademicsController.Schools`)
- **Purpose**: Comprehensive directory of the 4 Academic Schools at BYC with direct programme navigation.
- **Layout**:
  1. Editorial Header + Breadcrumb (`Home / Academics / Schools`).
  2. **Filter Bar** (All Schools | Undergraduate | Postgraduate | Doctoral) — keyboard-accessible filter buttons (`aria-pressed`).
  3. **School Sections** (SCI, SBM, SCFA, SHPA): Each school displays its code badge, Dean's office location, overview prose, and **interactive programme links** (`<a href="/academics/programme/{CODE}">`) with degree level and duration metadata.
  4. **Cross-links**: Direct links to `/academics/departments` and `/admissions`.

### 3.5 `/academics/departments` (`AcademicsController.Departments`)
- **Purpose**: Operational department directory mapping departments to Schools, Campus Blocks, and Faculty/HOD workspaces.
- **Layout**:
  1. Editorial Header + Breadcrumb (`Home / Academics / Departments`).
  2. **Search & School Filter Controls** (client-side filter over department table/list, `44px` min-height inputs/buttons).
  3. **Structured Department Directory Table** (`<table class="uc-table">`, responsive horizontal scroll wrapper on mobile):
     - Columns: `Department`, `Parent School`, `Campus Block & Floor`, `Programmes Offered` (linked to `/academics/programme/{code}`), `Department Office Email` (`mailto:`).
  4. **Lab & Academic Commons Summary**: Concise factual callout for Block B Computing Labs, Block A Executive Center, and Central Library OPAC.
