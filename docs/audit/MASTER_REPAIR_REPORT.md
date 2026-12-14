# UniChrist repair pass — 15 December 2026

Code revision 49505855565c45d083ba1020d6133ced58e5e79e (baseline d832a1032f84f32883cff0edeaa0aed5c4b408de). MySQL matrix [49382271575](https://github.com/M20A03/UniChrist/actions/runs/49382271575): success, 1 integration + 30 service tests per database version, 62 executions passed as confirmed in logs. Canonical Release build passed; duplicate CSS reference guard passed. Browser workflow [49382271682](https://github.com/M20A03/UniChrist/actions/runs/49382271682): in_progress. Read-only production audit [49382271505](https://github.com/M20A03/UniChrist/actions/runs/49382271505): success. Railway deployment b6955b00-6fe5-40c2-a725-110f5bd28cb8: SUCCESS; Vercel commit status success. Public production audit from prior baseline [49371500987](https://github.com/M20A03/UniChrist/actions/runs/49371500987) passed 270 renders and six probes; it is not proof of authenticated production behavior.

## Implemented
- Transaction-safe new cafeteria tokens (order PK + 1000; legacy tokens not rewritten), eliminate duplicate cart validation, stock concurrency, order detail insert before inventory decrement.
- Parking single EF transactional write path, optimistic concurrency for occupancy and registration, idempotent repeat requests, validate registration, refuse conflicting active logs.
- Current account role/active state validation for cookie and bearer; remove offline fixture bypass; preserve MVC 400 and GET status codes; no-store auth responses.
- Real MVC cookie, anti-CSRF, student submission, faculty approval and student status HTTP tests with isolated accounts. Role/deactivation checks, distinct concurrent token tests, parking concurrent allocation tests on MySQL 8 and 9.
- Faculty schedule read consolidated to EF, IST calculation and override validation; no claim of physical presence. Grievance write path consolidated; status and priority validation; prevent urgent priority downgrade. Academic SQL scripts preserved, not applied to production.
- Remove two exact duplicate stylesheet files and homepage demo-store request; credential-free static preview links to project account sign-in on Railway; exporter refuses unsafe credential-form export. Expanded Chromium widths to nine.

## Limits
Not complete production certification. Actual source changes pushed to main for CI because local GitHub DNS/.NET SDK unavailable. No production writes, DB reset, migration, new paid service or real student accounts. New application service behavior must not be inferred to repair historical data or standalone SQL procedure behavior. Further module development and tests required.
