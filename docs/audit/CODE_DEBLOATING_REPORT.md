# Measured code reduction

Scope: tracked C#, Razor, HTML, CSS and JS under UniChristBackend, unichrist-web/public and client/src; excludes tests, reports, binaries, lockfiles and mobile app. Git tree byte counts at baseline vs 4950585.

| Metric | Before | After | Change |
|---|---:|---:|---:|
| Source files |343|342|-1 net (2 removed, 1 added)|
| Source bytes |4559557|4531977|-27580 (0.60%)|
| Six changed source files, lines incl blank lines |1303|1102|-201|
| Cafeteria service lines |181|168|-13|
| Parking service lines |127|99|-28|
| Grievance service lines |220|164|-56|
| Faculty service lines |214|178|-36|
| PublicControllers lines |478|442|-36|
| Canonical login view lines |83|51|-32|

Removed 24,463 bytes of exact duplicate CSS. Added CurrentAccountAuthorization.cs for necessary security. Homepage no longer loads 13,299-byte demo-store JS resource; this is a removed uncompressed source request, not measured network transfer savings. The script remains available to previews that need it. Other mirrored files retained because separate deployables depend on them. No minification or artificial line reduction. Dependency and whole-repo dead-code inventory not exhaustive.

Code revision 49505855565c45d083ba1020d6133ced58e5e79e (baseline d832a1032f84f32883cff0edeaa0aed5c4b408de). MySQL matrix [49382271575](https://github.com/M20A03/UniChrist/actions/runs/49382271575): success, 1 integration + 30 service tests per database version, 62 executions passed as confirmed in logs. Canonical Release build passed; duplicate CSS reference guard passed. Browser workflow [49382271682](https://github.com/M20A03/UniChrist/actions/runs/49382271682): in_progress. Read-only production audit [49382271505](https://github.com/M20A03/UniChrist/actions/runs/49382271505): success. Railway deployment b6955b00-6fe5-40c2-a725-110f5bd28cb8: SUCCESS; Vercel commit status success. Public production audit from prior baseline [49371500987](https://github.com/M20A03/UniChrist/actions/runs/49371500987) passed 270 renders and six probes; it is not proof of authenticated production behavior.
