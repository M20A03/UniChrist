# UniChrist 2.0 — Phase 2 Backend Integration Map

| Frontend Page | User Action | Expected Backend Operation | Expected Data | Integration Status |
|---|---|---|---|---|
| `/Account/Login` | Submit credentials | `AccountController.Login` (PBKDF2 + Cookie) | ClaimsPrincipal + Role redirect | Implemented (Needs MySQL) |
| `/student/timetable` | Filter day/time/search | `IFacultyLocationService` (`sp_GetFacultyCurrentLocation`) | `List<FacultyLiveLocationDto>` | Implemented |
| `/student/cafeteria` | Place order | `ICafeteriaService.PlaceOrderAsync` | `OrderResponseDto` + Token | Implemented |
| `/student/grievance` | Lodge ticket | `IGrievanceService.LodgeGrievanceAsync` | `ticketId` + Audit Log | Implemented |
| `/student/parking` | Toggle/occupy slot | `IParkingService.ToggleSlotAsync` | `ParkingSlot` + `ParkingLog` | Implemented |
| `/student/library` | Search books | `UniChristDbContext.LibraryBooks` | `List<LibraryBook>` | Implemented |
| `/student/forms` | Submit Yellow/Blue Form | Phase 2: `FormsController.Submit` | `FormSubmission` row | Frontend Demo (`UniChristDemoStore`) |
| `/student/bookstore` | Reserve manual | Phase 2: `BookstoreController.Reserve` | `BookstoreReservation` row | Frontend Demo (`UniChristDemoStore`) |
| `/student/medical` | Book appointment | Phase 2: `MedicalController.Book` | `MedicalAppointment` row | Frontend Demo (`UniChristDemoStore`) |
| `/student/lostfound` | Report / Claim item | Phase 2: `LostFoundController.Claim` | `LostFoundItem` row | Frontend Demo (`UniChristDemoStore`) |
| `/student/events` & `/clubs` | Register / Apply | Phase 2: `EventsController` / `ClubsController` | Registration / Membership row | Frontend Demo (`UniChristDemoStore`) |
| `/faculty/attendance` & `/marks` | Save register / CIA | Phase 2: `FacultyGradingController` | `AttendanceLog` / `CiaScore` rows | Frontend Demo (Validation ready) |
| `/hod/approvals` | Run SLA Cursor | `IGrievanceService.RunOverdueEscalationCursorAsync` | Escalated count | Implemented |
| `/admin/users` | Add/toggle user | Phase 2: `AdminUsersController` | `User` + `Role` update | Read wired; Add is Preview |
