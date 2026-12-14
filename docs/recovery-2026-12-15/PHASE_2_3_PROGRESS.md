# Phase 2 and 3 recovery — current evidence

Baseline: user manual report 50 PASS / 16 FAIL / 18 PENDING. Do not overwrite that baseline with CI job counts.

Implemented on recovery branch:
- Student-owned contact editing, generic login errors, proper cookie API 401/403.
- Synthetic HOD provisioning, sign-in and department-scope regression tests; existing administrator bootstrap and sign-in tested in isolated CI.
- Department analytics and real leave review, replacing browser demonstration data.
- Hourly parking reservations (IST; up to 30 days), database unique indexes for slot/student/vehicle conflicts, cancellation/history, staff review and notifications. Gate occupancy remains separate.
- Outlet-specific menus, cart summary, pickup token/history/cancel, transactional checkout keys for web and supporting mobile model.
- Admin menu pricing/stock editing and bounded JPEG/PNG upload. Real campus menu data must be supplied and verified by an authorized operator; no invented official data.
- Admin-only database health, account search/edit/deactivation and department rename.
- Duplicate leave and identical print submission protection; additional regression tests.
- Additive tables only: phase3_parking_reservations, phase3_cafeteria_checkouts, phase3_cafeteria_photos.

## CI evidence
- Parking/HOD corrected commit b78fe0a: MySQL 8/9 and Docker workflow SUCCESS, https://github.com/M20A03/UniChrist/actions/runs/49415975815 .
- Checkout commit bacaf5e: MySQL workflow SUCCESS, https://github.com/M20A03/UniChrist/actions/runs/49416056635 .
- Menu/photo commit d3665df: MySQL workflow SUCCESS, https://github.com/M20A03/UniChrist/actions/runs/49416258280 . Direct photo-upload happy-path not yet independently tested.
- Admin/duplicate guards commit 17df715: canonical Release build job SUCCESS; full backend/browser runs in progress at last check: https://github.com/M20A03/UniChrist/actions/runs/49416409071 and https://github.com/M20A03/UniChrist/actions/runs/49416408854 .
- Added duplicate-submission tests b2d1fa7: https://github.com/M20A03/UniChrist/actions/runs/49416554668 in progress at last check.

## Remaining release gates
Confirm latest CI outcomes, test full MVC/browser user journeys, verify production MySQL tables and account provisioning, approved actual menu content, staging migrations/backup/rollback, and repeat all 84 original cases. No production connection values accessible through the Railway OAuth connector. Railway variable names include MYSQLHOST/MYSQLDATABASE/MYSQLUSER/MYSQLPASSWORD/MYSQLPORT, and Database__ApplyPhase2Additions, but their values are not verified. Do not expose secrets. No main merge, deployment, data reset or production changes performed.

Admin setup: if no admin exists, use the existing one-time bootstrap with privately set Railway Bootstrap__EnableProjectAdmin, Bootstrap__AdminIdentifier and Bootstrap__AdminPassword, after checking existing account state and backup. Never commit these values; disable the bootstrap and remove temporary secret after authorized provisioning. If an admin already exists, use the existing account or an authorized recovery process instead of creating a second administrator. Create HOD via /admin/users with department assignment. Verify admin database health at /admin/database-health after staged deployment.

Phase 2/3 acceptance remains incomplete until current CI and production-safe manual verification pass. This file supersedes earlier partial status descriptions, not historical evidence.
