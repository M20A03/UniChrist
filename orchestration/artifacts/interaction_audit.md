# UniChrist 2.0 — Interaction & Route Audit (`TASK-102`)

**Scope Inspected**:
- `UniChristBackend/Controllers/PublicControllers.cs`
- `UniChristBackend/Areas/Student/Controllers/StudentControllers.cs`
- `UniChristBackend/Areas/Faculty/Controllers/DashboardController.cs`
- `UniChristBackend/Areas/HOD/Controllers/DashboardController.cs`
- `UniChristBackend/Areas/Admin/Controllers/AdminControllers.cs`
- `UniChristBackend/Program.cs`
- `UniChristBackend/Views/Shared/_StudentLayout.cshtml`
- `UniChristBackend/Views/Shared/_PublicLayout.cshtml`
- `UniChristBackend/Views/Shared/_Layout.cshtml`
- `UniChristBackend/wwwroot/js/unichrist-store.js`
- `UniChristBackend/wwwroot/js/site.js`
- All `65` Razor views (`UniChristBackend/**/*.cshtml`)

---

## 1. Automated Python Route & Markup Audit Summary

| Check | Result | Details |
| :--- | :--- | :--- |
| Total `.cshtml` files scanned | `65` | Public, Shared, Student, Faculty, HOD, Admin |
| Unique `href="/..."` targets | `53` | `52` valid controller routes, `1` environment-dependent (`/swagger`) |
| Dead `href="#"` links | `0` | Pass (zero dead hash links) |
| Broken `<form action="/...">` | `0` | All `18` forms resolve; all `7` `POST` forms have antiforgery tokens |
| Missing `.cshtml` views for actions | `0` | Every `View()` action has a matching `.cshtml` file |
| Unwired `<button>` elements | `0` | All non-submit buttons have `id`, `onclick`, `data-*`, or `uc-*` hooks |

---

## 2. Broken Routes & Environment-Dependent Links

1. **`/swagger` in `UniChristBackend/Views/Shared/_Layout.cshtml:24`** (Severity: Medium)
   - `_Layout.cshtml` renders `<a href="/swagger" target="_blank" ...>OPENAPI / SWAGGER UI</a>`.
   - In `UniChristBackend/Program.cs:122-130`, `app.UseSwagger()` and `app.UseSwaggerUI(...)` are registered **only** inside `if (app.Environment.IsDevelopment())`. In Production, `/swagger` returns `404` and has no MVC controller route.

---

## 3. Missing Controller Actions / Unwired Handlers

1. **Unwired `404` status-code handler (`PublicControllers.cs:28-33` & `Program.cs:132-136`)** (Severity: Low)
   - `HomeController.NotFoundPage()` (`[HttpGet("/Home/NotFoundPage")]`) is defined in `PublicControllers.cs`, but `Program.cs` only configures `app.UseExceptionHandler("/Home/Error")` in non-development mode and does not wire `app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage")`.
2. **Unused `LogoutPost` action (`PublicControllers.cs:186-192`)** (Severity: Info)
   - `AccountController` defines `[HttpPost] LogoutPost()`, while `_StudentLayout.cshtml:88` (and the other workspace layouts) use `<a href="/Account/Logout">` (`[HttpGet] Logout()`). Both work, though `POST` logout is standard for CSRF protection.

---

## 4. Disconnected or Subtle Interaction Observations

1. **Student Sidebar Omissions for `/student/transit` and `/student/printing` (`_StudentLayout.cshtml` vs `StudentControllers.cs:215-220`)** (Severity: Low)
   - `CampusController` in `StudentControllers.cs` defines `[HttpGet("/student/transit")]` and `[HttpGet("/student/printing")]`.
   - Both routes are linked from `Areas/Student/Views/Campus/Directory.cshtml:25-26`, so they are reachable, but neither appears in the `_StudentLayout.cshtml` sidebar (`12 Campus Services` / `Account & Directory`).
2. **Legacy `site.js` Loaded in `_StudentLayout.cshtml:99`** (Severity: Info)
   - `_StudentLayout.cshtml` loads both `~/js/unichrist-store.js` and `~/js/site.js`.
   - On `DOMContentLoaded` (`site.js:359-365`), `site.js` invokes `fetchFaculty()`, `fetchCafeteria()`, `fetchGrievances()`, `fetchParking()`, and `searchLibrary()`. These safely early-return when legacy `_Layout.cshtml` DOM IDs (`facultyTableBody`, etc.) are absent, so they do not throw errors, though `site.js` is unnecessary on Razor pages using `UniChristDemoStore`.
   - Additionally, `site.js:347` calls `fetch('/api/v1/omniroute/chat', ...)` inside `queryOmniRoute()`, which is only wired to `_Layout.cshtml` and falls back to a static string on error.
3. **Frontend Demo State Isolation (`unichrist-store.js`)** (Severity: Info — Expected for Phase 1)
   - `UniChristDemoStore` (`localStorage` key `unichrist_demo_state_v2`) powers client-side demonstration workflows (forms, cafeteria cart, bookstore reservations, medical appointments, lost & found, events, clubs, resources, print jobs, notifications) independently of MySQL, while `Cafeteria`, `Grievance`, and `Parking` also have `POST` MVC actions in `StudentControllers.cs`.

---

## 5. Verified `href="/..."` Route Inventory (All 53 Targets)

- **Public Routes (`PublicControllers.cs`)**: `/`, `/about`, `/academics`, `/academics/programme/BCA`, `/admissions`, `/research`, `/campus-life`, `/placements`, `/news`, `/contact`, `/search`, `/Home/Privacy`, `/Account/Login`, `/Account/Logout`
- **Student Area (`StudentControllers.cs`)**: `/student/dashboard`, `/student/attendance`, `/student/marks`, `/student/timetable`, `/student/forms`, `/student/resources`, `/student/examinations`, `/student/cafeteria`, `/student/bookstore`, `/student/library`, `/student/parking`, `/student/medical`, `/student/lostfound`, `/student/grievance`, `/student/events`, `/student/clubs`, `/student/map`, `/student/directory`, `/student/idcard`, `/student/profile`, `/student/transit`, `/student/printing`
- **Faculty Area (`Areas/Faculty/Controllers/DashboardController.cs`)**: `/faculty/dashboard`, `/faculty/timetable`, `/faculty/location`, `/faculty/attendance`, `/faculty/marks`, `/faculty/requests`, `/faculty/grievances`
- **HOD Area (`Areas/HOD/Controllers/DashboardController.cs`)**: `/hod/dashboard`, `/hod/faculty`, `/hod/approvals`, `/hod/analytics`
- **Admin Area (`Areas/Admin/Controllers/AdminControllers.cs`)**: `/admin/dashboard`, `/admin/users`, `/admin/approvals`, `/admin/bookings`, `/admin/logs`
- **Environment-Dependent**: `/swagger` (`Views/Shared/_Layout.cshtml:24` — Development only)
