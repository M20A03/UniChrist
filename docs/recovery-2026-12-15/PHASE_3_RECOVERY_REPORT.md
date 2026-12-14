# Phase 3 partial recovery
Draft PR #1. No deployment. All candidate changes unverified.
| Failure | Source finding / candidate action | Remaining |
|---|---|---|
| HOD login | Existing role redirect and department-linked provisioning | Account verification |
| Admin login | Existing opt-in bootstrap and role guard | Account verification |
| Invalid credentials | Candidate generic message and HTTP status | Browser test |
| Student role isolation | Existing role guards; candidate API 401/403 | Direct endpoint and ownership audit |
| Profile | Read-only view; candidate own-phone edit | Persistence |
| Menus | Combined menu; candidate outlet selection | Browser test |
| Food images/prices | Price model exists, no image field; candidate labels project prices | Verified menu sources |
| Cart | Quantity-only form; candidate cart controls | Checkout test |
| Token | Existing transaction derives token from PK | Constraint/concurrency verification |
| History | Existing user-scoped query; candidate detail view | Persistence |
| Cancellation | Existing ownership/status check; candidate cancel action | Stock restoration |
| Stock | Existing validation and concurrency check; candidate unavailable display | Concurrent checkout |
| Parking booking | Student page intentionally read-only | Reservation model/workflow |
| Vehicle details | Staff-only form | Student form |
| Conflict prevention | Existing gate occupancy, not reservation | Time-range concurrency |
| History/cancellation | Gate log only | Student-owned bookings |
Changed StudentControllers.cs, Profile.cshtml, Cafeteria.cshtml, Program.cs, PublicControllers.cs. No schema change or runtime verification.