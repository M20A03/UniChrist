# UniChrist 2.0 — Testing & QA Report

> [!IMPORTANT]
> **Environment Execution Disclosure**: On the current build workstation (CachyOS Linux), `dotnet` SDK, `mysql`/`mariadb`, and `node` are not installed. Therefore, automated `.NET` xUnit tests (`UniChristBackend.Tests/UniChristServiceTests.cs`) and Playwright E2E checks (`tests/verify_unichrist_e2e.js`) have been authored and static-audited, and are marked **PENDING_EXECUTION** until run on a machine with `.NET 8 SDK`, `MySQL 8.0+`, and `Node.js`. No test results have been fabricated.

## 1. Static Verification Executed in This Session
- **Razor Views Inventory**: 52 `.cshtml` files verified in `UniChristBackend/`.
- **Dead Link Audit (`href="#"`)**: 0 occurrences across all 52 Razor views.
- **Hardcoded `localhost` Audit in C#**: 0 occurrences across all `.cs` files.

## 2. 30-Case Test Matrix (`UniChristBackend.Tests/UniChristServiceTests.cs`)

| Test Case ID | Module | Scenario | Input | Expected Result | Actual Result | Status |
|---|---|---|---|---|---|---|
| TC-01 | Security / Auth | PBKDF2 password hash & verify | `"Password@123"` | Hash != plaintext; `VerifyPassword` returns `true` | Not yet executed (`dotnet` absent) | PENDING_EXECUTION |
| TC-02 | Security / Auth | Reject wrong password | `"WrongPassword!"` | `VerifyPassword` returns `false` | Not yet executed | PENDING_EXECUTION |
| TC-03 | Security / Auth | Reject empty password | `""` | `VerifyPassword` returns `false` | Not yet executed | PENDING_EXECUTION |
| TC-04 | Database Seeding | Seed all 7 RBAC roles | `DbInitializer.Initialize` | `ADMIN, HOD, FACULTY, STUDENT, VENDOR, MEDICAL_STAFF, SECURITY_STAFF` exist | Not yet executed | PENDING_EXECUTION |
| TC-05 | RBAC | Student dashboard authorization | Reflection on `Student.DashboardController` | `[Authorize(Roles = "STUDENT,ADMIN")]` present | Not yet executed | PENDING_EXECUTION |
| TC-06 | RBAC | Faculty dashboard authorization | Reflection on `Faculty.DashboardController` | `[Authorize(Roles = "FACULTY,HOD,ADMIN")]` present | Not yet executed | PENDING_EXECUTION |
| TC-07 | RBAC | HOD dashboard authorization | Reflection on `HOD.DashboardController` | `[Authorize(Roles = "HOD,ADMIN")]` present | Not yet executed | PENDING_EXECUTION |
| TC-08 | RBAC | Admin dashboard authorization | Reflection on `Admin.DashboardController` | `[Authorize(Roles = "ADMIN")]` present | Not yet executed | PENDING_EXECUTION |
| TC-09 | Faculty Location | Retrieve seeded faculty list | `day="MONDAY", time="09:00:00"` | Returns >= 3 faculty DTOs | Not yet executed | PENDING_EXECUTION |
| TC-10 | Faculty Location | Detect `IN_CLASS` during lecture | `day="MONDAY", time="10:00:00", search="Hemanth"` | Status `IN_CLASS`, location contains `405` | Not yet executed | PENDING_EXECUTION |
| TC-11 | Faculty Location | Detect `AVAILABLE` outside lecture | `day="SUNDAY", time="10:00:00", search="Hemanth"` | Status `AVAILABLE` | Not yet executed | PENDING_EXECUTION |
| TC-12 | Faculty Location | Search filter returns empty for unknown | `search="NonExistentDept"` | Empty list | Not yet executed | PENDING_EXECUTION |
| TC-13 | Faculty Location | Override precedence over timetable | `AddOverrideAsync(IN_MEETING)` | Live status reflects `IN_MEETING` | Not yet executed | PENDING_EXECUTION |
| TC-14 | Faculty Location | Retrieve faculty weekly timetable | `GetFacultyTimetableAsync(id)` | Non-empty timetable list | Not yet executed | PENDING_EXECUTION |
| TC-15 | Smart Cafeteria | Retrieve open vendors and items | `GetMenuAsync()` | >= 2 open vendors returned | Not yet executed | PENDING_EXECUTION |
| TC-16 | Smart Cafeteria | Place order & decrement stock | `Quantity = 2` | Order saved, token 101–999, stock reduced by 2 | Not yet executed | PENDING_EXECUTION |
| TC-17 | Smart Cafeteria | Reject empty cart | `Items = []` | `Success = false`, error mentions empty cart | Not yet executed | PENDING_EXECUTION |
| TC-18 | Smart Cafeteria | Reject insufficient stock | `Quantity = Stock + 10` | `Success = false`, error mentions insufficient stock | Not yet executed | PENDING_EXECUTION |
| TC-19 | Smart Cafeteria | Reject zero quantity | `Quantity = 0` | `Success = false` | Not yet executed | PENDING_EXECUTION |
| TC-20 | Smart Cafeteria | Update order status | `UpdateOrderStatusAsync(id, "READY")` | `OrderStatus == "READY"` | Not yet executed | PENDING_EXECUTION |
| TC-21 | Grievance | Lodge ticket & create audit log | Valid subject & description | Ticket created + `PENDING` audit log | Not yet executed | PENDING_EXECUTION |
| TC-22 | Grievance | Reject blank subject | `TicketSubject = "   "` | `Success = false` | Not yet executed | PENDING_EXECUTION |
| TC-23 | Grievance | Update status & set `ResolvedAt` | `NewStatus = "RESOLVED"` | Status `RESOLVED`, `ResolvedAt` non-null | Not yet executed | PENDING_EXECUTION |
| TC-24 | Grievance | Unknown ticket returns not found | `ticketId = 99999` | `Success = false` | Not yet executed | PENDING_EXECUTION |
| TC-25 | Grievance | Filter grievances by status | `status = "IN_PROGRESS"` | All returned rows have `IN_PROGRESS` | Not yet executed | PENDING_EXECUTION |
| TC-26 | Grievance Cursor | Escalate >48h overdue pending tickets | Ticket age 72h, `MEDIUM` | Escalated count = 1, priority raised to `HIGH` | Not yet executed | PENDING_EXECUTION |
| TC-27 | Smart Parking | List seeded parking slots | `GetSlotsAsync()` | >= 4 slots returned | Not yet executed | PENDING_EXECUTION |
| TC-28 | Smart Parking | Occupy slot & open parking log | `IsOccupied = true, reg="ka04ab1234"` | Slot occupied, reg uppercased, active log created | Not yet executed | PENDING_EXECUTION |
| TC-29 | Smart Parking | Release slot & close parking log | `IsOccupied = false` | Slot vacant, `ExitTimestamp` populated | Not yet executed | PENDING_EXECUTION |
| TC-30 | Smart Parking | Reject invalid slot ID | `SlotId = 99999` | `Success = false` | Not yet executed | PENDING_EXECUTION |

## 3. Commands to Execute Full Verification
```bash
# 1. Load MySQL Schema, Procedures, Triggers, Views & Cursor
mysql -u root -p < UniChristBackend/Database/UniChrist_MySQL_Schema.sql
mysql -u root -p unichrist_db < UniChristBackend/Database/UniChrist_Procedures_Triggers_Views.sql

# 2. Run 30 xUnit Automated Tests
dotnet test UniChristBackend.Tests/UniChristBackend.Tests.csproj

# 3. Start ASP.NET Core Server & Run Playwright Responsive/RBAC E2E Suite
dotnet run --project UniChristBackend
BASE_URL=http://127.0.0.1:5000 node tests/verify_unichrist_e2e.js
```
