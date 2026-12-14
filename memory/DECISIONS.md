# Architectural & Design Decisions Log

| ID | Decision | Reason | Source | Date | Impact | Validity |
|---|---|---|---|---|---|---|
| DEC-001 | ASP.NET Core MVC Razor Views (`UniChristBackend`) is the canonical frontend | Eliminates two diverging frontends (`unichrist-web/public/index.html` vs MVC) | User Phase 1 Prompt | 2026-12-12 | All new UI work goes into `UniChristBackend/Views` & `Areas` | Active |
| DEC-002 | MySQL 8.0+ (`unichrist_db`) is the canonical database | `UniChristBackend` uses `Pomelo.EntityFrameworkCore.MySql` and `MySqlConnector` | Master Prompt Sec 8 | 2026-12-12 | Resolves PostgreSQL vs MySQL script mismatch | Active |
| DEC-003 | Faculty location uses schedule matching (`FacultyTimetables` + `FacultyStatusOverrides`) instead of hardware sensors | Guide Dr Hemanth K S ruled physical biometric tracking impractical & privacy-invasive | SRS PDF Sec 2 & 9 | 2026-11 / 2026-12-12 | Clean, deterministic `sp_GetFacultyCurrentLocation` | Active |
| DEC-004 | Centralized `UniChristDemoStore` (`localStorage`) for Phase 1 frontend previews | Connects Student, Faculty, HOD, and Admin mock workflows without touching DB in Phase 1 | Sprint 2 Priority 2 | 2026-12-12 | Replaceable adapter ready for Phase 2 backend wiring | Active (Phase 1) |
| DEC-005 | Archive unrelated media-production rules (`master-directive.md`) to `docs/legacy_directives/` | Media rules (35mm grain, EBU R128 audio) conflicted with university ERP engineering | Memory Task Sec 5 | 2026-12-12 | Replaced with 4 modular `always_on` UniChrist rules | Active |
| DEC-006 | Keep Frontend Phase 1 strictly isolated from Backend/DB changes | User mandated completing and approving frontend before Phase 2 backend/DB execution | Phase 1 & Sprint 2 Prompts | 2026-12-12 | No schema/migration/service rewrites until user approves | Active |


## Certification checkpoint — 15 December 2026
Main recovery merged; Android SDK correction passed. Web/backend post-merge CI and Android test APK are green on their respective commits. See `docs/certification/FINAL_RELEASE_CERTIFICATE.md` and original acceptance matrix. Full release remains BLOCKED: production revision, backup/restore, authorized accounts, verified campus content, and complete acceptance/security/UI/performance evidence. Final certification workflow reuses all four CI suites and fails closed on incomplete independent evidence. Do not start Phase 4 or represent a test APK as a production distribution.
