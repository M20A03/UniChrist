# Requirements Traceability Matrix

| SRS / User Req | Description | Implementation Artifact | Test Case / Verification |
|---|---|---|---|
| `FR-01` / `REQ-019` | Auth & 7 RBAC Roles | `AccountController`, `PasswordService.cs`, `[Authorize]` | `TC-01` to `TC-08` (xUnit) |
| `FR-02`, `FR-03` / `REQ-006` | Faculty Timetable & Schedule Location | `FacultyLocationService.cs`, `sp_GetFacultyCurrentLocation`, `Timetable.cshtml` | `TC-09` to `TC-14` (xUnit) |
| `FR-04` / `REQ-005` | Smart Cafeteria Pre-Order & Stock | `CafeteriaService.cs`, `sp_PlaceCafeteriaOrder`, `Cafeteria.cshtml` | `TC-15` to `TC-20` (xUnit) |
| `FR-05`..`FR-14` | Remaining 8 SRS Modules | `Bookstore.cshtml`, `Medical.cshtml`, `LostFound.cshtml`, `Library.cshtml`, `Parking.cshtml`, `Events.cshtml`, `Clubs.cshtml`, `Resources.cshtml`, `Map.cshtml` | `TC-27` to `TC-30` (Parking) + `verify_unichrist_e2e.js` |
| `FR-12` / `REQ-015..018` | Grievance Lifecycle & SLA Cursor | `GrievanceService.cs`, `sp_LodgeGrievanceTicket`, `sp_EscalateOverdueGrievancesCursor` | `TC-21` to `TC-26` (xUnit) |
| `REQ-001`..`REQ-013` | Phase 1 Institutional Frontend & Zero Dead Links | `unichrist-ui.css`, `unichrist-store.js`, 65 `.cshtml` views | Python static audit (0 `href="#"`) + `verify_unichrist_e2e.js` |
| `REQ-020`, `REQ-021` | Testing & Academic Deliverables | `UniChristBackend.Tests/`, `docs/assessment/*`, `docs/frontend/*` | `PENDING_EXECUTION` on `.NET 8` + `MySQL` host |


## Certification checkpoint — 15 December 2026
Main recovery merged; Android SDK correction passed. Web/backend post-merge CI and Android test APK are green on their respective commits. See `docs/certification/FINAL_RELEASE_CERTIFICATE.md` and original acceptance matrix. Full release remains BLOCKED: production revision, backup/restore, authorized accounts, verified campus content, and complete acceptance/security/UI/performance evidence. Final certification workflow reuses all four CI suites and fails closed on incomplete independent evidence. Do not start Phase 4 or represent a test APK as a production distribution.
