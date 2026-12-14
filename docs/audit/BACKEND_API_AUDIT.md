# API audit

22 declared HTTP operations across eight controllers, plus two health routes. Test matrix verifies 8 distinct API method/routes on c33fb60; additional parking toggle test on 388d23f passed. Remaining operations require endpoint-by-endpoint synthetic fixtures.

| Controller | Methods | Evidence / limitations |
|---|---:|---|
| AuthApi | 2 | Login positive/negative; demo-users not tested. |
| CafeteriaApi | 4 | Own/cross-user orders HTTP; service inventory concurrency tested; menu/create/status HTTP not fully tested. |
| FacultyApi | 3 | Service regression; endpoints not independently verified. |
| GrievanceApi | 4 | Service tests, department scope added; HTTP lifecycle pending. |
| InfrastructureApi | 1 | HTTP readiness response tested, removed fabricated telemetry. |
| LeaveRequestsApi | 4 | Submit, mine, review queue, review tested with synthetic bearer identities. |
| LibraryApi | 1 | Source review, HTTP query testing pending. |
| ParkingApi | 3 | Logs denied for student; toggle denial added; public slots and staff writes pending. |

Evidence baseline: browser reports [49368371918](https://github.com/M20A03/UniChrist/actions/runs/49368371918), 135 routes, 1,350 renders, 123 workflow checks, all passed. Local assets only; external network blocked. The latest pre-security cafeteria commit c33fb60 passed both [MySQL matrix](https://github.com/M20A03/UniChrist/actions/runs/49370182689) (31 tests per version) and [browser/build](https://github.com/M20A03/UniChrist/actions/runs/49370182733). Security commit 388d23f: MySQL matrix passed ([run](https://github.com/M20A03/UniChrist/actions/runs/49370746747)), browser/build passed ([run](https://github.com/M20A03/UniChrist/actions/runs/49370746590)).
