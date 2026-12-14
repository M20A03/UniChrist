# Phase 3 — real-time project activity delivery (15 December 2026 IST)

Runtime revision: 7e72b833d0e3534ab4ab13d0798dc98cca577170.

## Delivered
- Persistent account-scoped notifications, atomic with tracked application writes. Leave, dining, grievances, reservations, private medical requests, lost/found, library, print and academic updates. No copied free-text medical notes or scores in alerts.
- Private server-rendered inbox, individual and bulk read controls, paging; authenticated JSON endpoints for browser and bearer clients.
- Live workspace status on student, faculty, HOD, admin, vendor, security, medical and print desks. Visible-tab polling every 15 seconds, manual refresh, bounded retry, session expiry, safe text rendering, new-activity notice. Does not replace or reload active forms; detailed record pages may need reload.
- Deduplicated library due and overdue alerts, periodic bounded maintenance and expired sample PDF cleanup. Maintenance runs only while the backend is active, every 15 minutes; no delivery guarantee while hosting sleeps.
- Additive phase3_notifications table, no destructive live schema operation. Existing Phase 2 database preserved.

## Verified evidence
[MySQL and container checks](https://github.com/M20A03/UniChrist/actions/runs/49390728656): 31 tests per MySQL version (8/9), all passed, Docker build passed. Expanded integration covers rollback, cross-account denial, mark-as-read, reminder deduplication, queue scopes and MVC and bearer endpoints.
[Browser and Release checks](https://github.com/M20A03/UniChrist/actions/runs/49390728620): static-browser (firefox): success; static-browser (chromium): in_progress; static-browser (webkit): success; canonical-build: success. The browser-specific Phase 3 client test uses mocked HTTP responses; MySQL integration separately exercises the real endpoints. Not a full authenticated production browser acceptance test.
Railway deployment eb7a7a22-507a-4c47-8fe1-54239d5f8eb5: SUCCESS at reporting time.

## Personal acceptance sequence
1. If no project administrator exists, follow docs/backend/PHASE2_ROLLOUT.md to provision one securely. Do not use official university credentials or real personal records.
2. Create sample departments, timetable assignments, project students and staff in admin/setup and admin/users.
3. In separate browser profiles sign in as student and reviewer. Submit a leave request; approve it, check the notification and count on student screen, mark read, reload and confirm persistence.
4. Configure a sample outlet and vendor assignment. Order and advance preparation to ready; check student activity. Repeat using print quote, claim, library and academic workflows.
5. Disconnect/reconnect while editing a form and verify last-loaded state and draft retention. Sign out and verify old access is refused.
6. Test different student and department accounts for isolation. Verify live queue counts match their permitted records.

## Boundaries
Near-real-time polling, not WebSocket push or external email/SMS/push notifications. No native mobile client UI integration in this pass (bearer endpoint available). No backfill of historical events. No real payment, printer, official university accounts or clinical integration. Automatic reminders run with the application, not a separate paid service. Production account provisioning, live multi-role personal acceptance, verified backups/restore, complete security and performance assessment remain release gates.