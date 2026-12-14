# Issue register — 16 tracked findings

Prioritize open high-severity items before production. Source findings are not equivalent to reproduced production exploitation. This is a partial audit.

### UC-01 — High
- Affected: CafeteriaService.PlaceOrderAsync
- Reproduction / evidence: Cross-outlet items accepted by the old service. In isolated test supply outlet B and item from A.
- Expected / remediation: Reject mismatched vendor IDs before any stock change.
- Result: c33fb60; MySQL 8/9 concurrent/order test passed.

### UC-02 — High
- Affected: CafeteriaEntities.cs; CafeteriaService.cs
- Reproduction / evidence: Two isolated accounts ordering final stock could both pass a stale stock check (lost update).
- Expected / remediation: Exactly one transaction succeeds, final stock zero, exactly one order persists.
- Result: c33fb60; concurrent fixture passed on MySQL 8 and 9. EF concurrency token; no schema migration.

### UC-03 — Medium
- Affected: InfrastructureApiController.cs; GET /api/InfrastructureApi/status
- Reproduction / evidence: Response contained static claims of Redis, security scanning, payments, tracing and other unverified systems.
- Expected / remediation: Return only measured database readiness; 503 on failure.
- Result: c33fb60; HTTP 200 integration assertion passed; failure simulation not run.

### UC-04 — High
- Affected: ParkingApiController.cs; StudentControllers.cs; POST parking toggle
- Reproduction / evidence: Authenticated student could change or release arbitrary parking slots; MVC controls were unrestricted by role.
- Expected / remediation: Only security staff/admin API can change occupancy; MVC student workspace read-only except admin.
- Result: 388d23f; student API denial assertion passed. MVC end-to-end pending.

### UC-05 — High
- Affected: StudentControllers.cs; Campus/Parking.cshtml
- Reproduction / evidence: Student parking page read gate logs and showed vehicle registration numbers from all slots.
- Expected / remediation: Student sees availability only, no gate log/registration data.
- Result: 388d23f; source patched; authenticated browser verification pending.

### UC-06 — High
- Affected: GrievanceService.cs; Faculty/HOD DashboardController.cs
- Reproduction / evidence: Staff MVC queries and mutations were not department-scoped. Isolated different-department reviewer must see no ticket and cannot edit.
- Expected / remediation: Use current faculty profile and active account department; admin retains campus-wide scope.
- Result: 388d23f; isolated scope assertions passed; real permission mapping and browser tests pending.

### UC-07 — High
- Affected: HOD DashboardController.cs; /hod/approvals/escalate
- Reproduction / evidence: HOD could trigger global ticket escalation across departments.
- Expected / remediation: Campus-wide escalation restricted to administrator; other reviewers see scoped queue.
- Result: 388d23f; direct MVC authorization test pending.

### UC-08 — Medium
- Affected: CafeteriaService.cs; GrievanceService.cs
- Reproduction / evidence: Raw exception messages could be shown to clients on failed order/ticket creation.
- Expected / remediation: Return generic safe errors instead of internal database exception strings.
- Result: c33fb60 and 388d23f; exceptional path tests pending.

### UC-09 — High
- Affected: CafeteriaService.cs; TokenNumber
- Reproduction / evidence: Token derived from daily count modulo 900; concurrent different-item orders may reuse a pickup token.
- Expected / remediation: Introduce unique, transaction-safe token allocation with additive schema and retry.
- Result: OPEN; no collision load test or migration applied.

### UC-10 — High
- Affected: Static Account/Login; canonical auth; deployment
- Reproduction / evidence: Vercel preview is not the authenticated ERP; actual login, account lifecycle and all-role browser workflows not validated.
- Expected / remediation: Explicit demo separation and verified canonical server entry; secure synthetic staging accounts.
- Result: OPEN; no real accounts or credentials provisioned.

### UC-11 — High
- Affected: ParkingService.cs; ToggleSlotAsync
- Reproduction / evidence: Repeated/concurrent occupancy writes can create multiple open logs; catch-all stored procedure fallback may retry a write.
- Expected / remediation: Idempotent state transitions and database concurrency constraints; test isolated simultaneous writes.
- Result: OPEN; staff-only boundary patched, transactional correctness not verified.

### UC-12 — Medium
- Affected: GrievanceService.cs; stored procedure fallback
- Reproduction / evidence: Broad catch around stored procedure calls can fall back after an ambiguous write outcome.
- Expected / remediation: Only fall back for verified missing procedure; test error and retry behavior.
- Result: OPEN; original procedures not verified on Railway.

### UC-13 — Medium
- Affected: FacultyLocationService.cs
- Reproduction / evidence: Server local time and schedule-based availability may differ from campus time or actual physical presence.
- Expected / remediation: Explicit campus time zone and honest schedule-derived status; test date boundaries.
- Result: OPEN.

### UC-14 — High
- Affected: Program.cs; authentication lifecycle
- Reproduction / evidence: Cookie/bearer sessions may retain stale role/active status for routes without fresh validation.
- Expected / remediation: Central revocation/role policy and complete role matrix.
- Result: OPEN; login and selected API permissions tested.

### UC-15 — Medium
- Affected: Railway database backups
- Reproduction / evidence: Persistent volume exists but no backup schedule reported; disaster recovery unverified.
- Expected / remediation: Approved backup and restore test within hosting limits.
- Result: OPEN; no paid feature enabled.

### UC-16 — Medium
- Affected: Program.cs; readiness and public smoke
- Reproduction / evidence: Direct public HTTP requests from audit runner fail DNS resolution; deployment metadata is not external browser proof.
- Expected / remediation: Run read-only public smoke test from CI and verify deployed hash.
- Result: OPEN; Railway readiness passed for earlier deployment, latest fixes not yet deployed at audit snapshot.


## 15 December repair update (supersedes earlier OPEN labels where stated)

- UC-09: application-generated new token uniqueness tested on MySQL 8/9; existing history and DB constraint not migrated.
- UC-10: canonical project-only sign-in linked; synthetic MVC login/leave HTTP flow passes; full role/browser/production acceptance remains OPEN.
- UC-11: application parking transactional concurrency/idempotence test passes; legacy reconciliation and standalone SQL routine remain OPEN.
- UC-12: ambiguous grievance/parking procedure fallback removed from application; independent SQL routines and triggers must still be reviewed.
- UC-13: campus IST and honest schedule labels added; MySQL-specific date-boundary verification still pending.
- UC-14: active/role revalidation tests pass; per-session bearer revocation and password-change invalidation remain OPEN.
- UC-15: backup and restore not verified; no new paid resource.
- UC-16: prior production audit passed, new exact-revision post-deploy smoke remains pending unless explicitly confirmed.
- UC-17: cafeteria payment method/status transitions and cancellation/restock not validated; no actual payment provider.
- UC-18: HOD broader faculty listing and totals, complete role matrix, cookie logout CSRF, raw entity exposure need independent security review.
- UC-19: unfinished academic/campus workflows listed in MODULE_COMPLETION_MATRIX.md. Secure storage and institutional policies not supplied.
- UC-20: original SQL schema, triggers and stored procedures may diverge from EF-generated schema; no risky SQL applied.

Code revision 49505855565c45d083ba1020d6133ced58e5e79e (baseline d832a1032f84f32883cff0edeaa0aed5c4b408de). MySQL matrix [49382271575](https://github.com/M20A03/UniChrist/actions/runs/49382271575): success, 1 integration + 30 service tests per database version, 62 executions passed as confirmed in logs. Canonical Release build passed; duplicate CSS reference guard passed. Browser workflow [49382271682](https://github.com/M20A03/UniChrist/actions/runs/49382271682): in_progress. Read-only production audit [49382271505](https://github.com/M20A03/UniChrist/actions/runs/49382271505): success. Railway deployment b6955b00-6fe5-40c2-a725-110f5bd28cb8: SUCCESS; Vercel commit status success. Public production audit from prior baseline [49371500987](https://github.com/M20A03/UniChrist/actions/runs/49371500987) passed 270 renders and six probes; it is not proof of authenticated production behavior.
