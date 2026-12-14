# Release checklist — HOLD for real university data

- [x] Baseline 135 static routes and prior 270 live renders accounted for
- [x] Canonical Release build and duplicate CSS reference guard on repair revision
- [x] MySQL 8/9 isolated integration and 30 service tests per version passed
- [x] Synthetic MVC cookie and antiforgery workflow tested
- [x] Stock/parking/token concurrency cases exercised
- [x] 2 exact duplicate files removed, measured source reduction documented
- [ ] Expanded browser regression passed
- [x] Exact repair revision deployed on Railway
- [x] Vercel deployment status successful
- [ ] Exact deployed revision post-release HTTP and authenticated browser tests
- [ ] Full API/role matrix, all P0/P1 and all module workflows
- [ ] Safe migrations, procedure compatibility, backups and recovery
- [ ] Secure file storage and retention, real role assignment
- [ ] Lighthouse and comparable real-user performance, accessibility, physical devices

Code revision 49505855565c45d083ba1020d6133ced58e5e79e (baseline d832a1032f84f32883cff0edeaa0aed5c4b408de). MySQL matrix [49382271575](https://github.com/M20A03/UniChrist/actions/runs/49382271575): success, 1 integration + 30 service tests per database version, 62 executions passed as confirmed in logs. Canonical Release build passed; duplicate CSS reference guard passed. Browser workflow [49382271682](https://github.com/M20A03/UniChrist/actions/runs/49382271682): in_progress. Read-only production audit [49382271505](https://github.com/M20A03/UniChrist/actions/runs/49382271505): success. Railway deployment b6955b00-6fe5-40c2-a725-110f5bd28cb8: SUCCESS; Vercel commit status success. Public production audit from prior baseline [49371500987](https://github.com/M20A03/UniChrist/actions/runs/49371500987) passed 270 renders and six probes; it is not proof of authenticated production behavior.
