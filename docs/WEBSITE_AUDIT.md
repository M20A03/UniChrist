# UNICHRIST 2.0 — COMPREHENSIVE REPOSITORY & ARCHITECTURE AUDIT

## 1. Executive Summary
- **Repository**: [M20A03/UniChrist](https://github.com/M20A03/UniChrist)
- **Live Deployment**: `https://unichrist.vercel.app` (Vercel Project ID: `prj_aGj23DgNBZFMc2bZvPN5ut1ARDfv`)
- **Active Git Branch**: `redesign/unichrist-v2`
- **Audit Date**: 2026-12-01

The repository currently combines a public university portal, student ERP (Knowledge Pro), faculty/HOD workflow system, and campus logistics. While feature-complete across 47 interactive modules, the initial implementation suffered from architectural monolithic coupling, client-side simulated authorization, and excessive inline styling.

---

## 2. Technical Inventory & File Mapping

### A. Frontend Architecture
| Path | Purpose | File Size / LOC | Current Defects / Bottlenecks |
| :--- | :--- | :--- | :--- |
| `unichrist-web/public/index.html` | Deployed Web Entrypoint | 834 KB (~3,500 LOC) | Monolithic file combining public site, student ERP, and admin tools into one DOM. Heavy base64 inlines. |
| `index.html` | Root Fallback Copy | 815 KB | Duplicate copy of `unichrist-web/public/index.html` creating potential synchronization drift. |
| `unichrist-web/public/css/byc-portal.css` | Stylesheet | ~1,400 LOC | Over-reliance on `!important`, mixture of old utility badges, need for structured CSS tokens. |
| `unichrist-web/public/images/` | Static Image Assets | 16 Assets | Includes official emblem, prompt-extracted aerial campus photos, and student campus shots. |
| `unichrist-web/build_portal.py` | Python HTML Generator | ~820 KB | Generation script that overwrote static manual edits. Must be preserved or isolated from production code. |

### B. Backend Architecture (`UniChristBackend/`)
- **Framework**: ASP.NET Core (.NET 8 targets, `global.json` references .NET 9 SDK).
- **ORM**: Entity Framework Core with MySQL connector (`Pomelo.EntityFrameworkCore.MySql`).
- **Endpoints**:
  - `AuthController.cs`: Handles credentials (needs secure PBKDF2/BCrypt hashing and non-mock JWT validation).
  - `StudentController.cs`: Student profile and academic records.
  - `AttendanceController.cs`: Attendance calculations and logs.
  - `FormsController.cs`: Blue and Yellow Form submissions and approval states.
  - `FacultyController.cs`: Faculty directory, schedules, and cabin locations.
  - `CafeteriaController.cs`, `ParkingController.cs`, `BookingController.cs`.

### C. Database Layer (`UniChrist_Database_Schema_and_Data.sql`)
- Comprehensive relational schema: Users, Roles, Students, Faculty, Courses, Attendance, CIA, Forms, Venues, Cafeteria, and Gate Logs.
- Fully compatible with MySQL 8.0+.

---

## 3. Critical Defects & Security Findings

1. **Client-Side Role Switching**:
   - The topbar previously exposed buttons allowing any anonymous visitor to switch to "HOD (Dr. Vinay M)" or "Admin" via client-side JavaScript.
   - **Remediation**: Decouple into three distinct experiences (`/`, `/student`, `/admin`) where privileged views require server-side session checks and display an unambiguous `DEMO — SIMULATED SESSION` badge when unauthenticated.

2. **Monolithic 834 KB DOM**:
   - All 47 pages were contained within one single HTML file loaded at initial visit.
   - **Remediation**: Modularize into clean component templates, establish clean hash/URL routing, and optimize critical path loading.

3. **Inappropriate Media Directive Instructions in AI Config**:
   - `AGENTS.md` and `GEMINI.md` contained 750+ movie trailer Foley/LUT instructions ("sub-bass braams", "35mm grain", "Arri Alexa") completely unrelated to university software engineering.
   - **Remediation**: Isolate these rules so the development pipeline focuses on institutional accessibility, security, and software architecture.

4. **Vibe-Coded Terminology**:
   - "Live Faculty Radar", "KP Rule Engine", "Lost & Found Vault", "COE Admittance Engine".
   - **Remediation**: Fully migrated to institutional academic vocabulary.

---

## 4. Preservation Matrix (47 Modules Verified)

All existing 47 modules must be strictly preserved during redesign:
1. `page-home`: Institutional Homepage
2. `page-student-dashboard`: Student KP Academic Workspace
3. `page-attendance`: 85% Compliance Tracker & Absence Margins
4. `page-marks`: CIA & SGPA / CGPA Target Calculator
5. `page-yellowblue`: Medical & Fest Duty Claim Workflow with Attachments
6. `page-freeroom`: Room Availability & Timetable
7. `page-ciadeadlines`: CIA Assessment Deadlines
8. `page-notespyq`: Notes, Records & Question Papers
9. `page-metrobus`: Nagasandra Metro & Shuttle Bus Schedule
10. `page-map`: Interactive BYC 3-Block Campus Map
11. `page-printqueue`: Central Xerox & Online Printing Queue
12. `page-hallbooking`: Auditorium & Seminar Hall Reservation
13. `page-sportsturf`: Football Turf & Badminton Court Booking
14. `page-pgfinder`: Verified Off-Campus Housing & PG Directory
15. `page-teammatch`: Academic & Project Teammate Finder
16. `page-medicalcchs`: Health Centre & CCHS Counselling
17. `page-csancc`: Centre for Social Action (CSA) & NCC
18. `page-marketplace`: Peer-to-Peer Student Marketplace
19. `page-feedues`: Academic Fee Structure & Receipts
20. `page-idcard`: Digital Student ID Card (Sample - Not Valid)
21. `page-clubs`: University Student Clubs (ACM, Natya, IEEE)
22. `page-events`: Campus Academic & Cultural Calendar
23. `page-stallbooking`: Fest & Food Stall Booking
24. `page-stationery`: Stationery & Lab Material Inventory
25. `page-christstore`: Official University Merchandise Desk
26. `page-lostfound`: Campus Lost and Found Desk
27. `page-incubation`: Innovation & Startup Incubation Hub
28. `page-faculty`: Faculty Directory & Office Hours
29. `page-library`: Knowledge Commons Central Library OPAC
30. `page-cafeteria`: Dining Menus & Cafeteria Queues
31. `page-hostel`: On-Campus Residence Information
32. `page-security`: Parking Slots & Gate Services
33. `page-grievance`: Confidential Student Grievance Redressal
34. `page-placements`: Career Guidance & Placement Records
35. `page-admissions`: Admissions Desk & Eligibility
36. `page-about`: University History & BYC Governance
37. `page-examinations`: Office of Examinations (COE)
38. `page-academics`: Academic Schools & Curriculum
39. `page-more`: Complete Services Index
40. `page-research`: Research Projects & Publications
41. `page-login`: Knowledge Pro Authentication Portal
42. `page-campuslife`: Student Life & Campus Tour
43. `page-news`: University Press & Notices
44. `page-contact`: Bangalore Yeshwanthpur Campus Contacts
45. `page-profile`: Student Profile & Academic Transcript
46. `page-notifications`: University Announcement Centre
47. `page-admin`: Departmental & HOD Management Console
