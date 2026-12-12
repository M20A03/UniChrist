# UniChrist 2.0 — Interconnected User Flow Map
1. **Admissions Journey**: `/` -> `/academics` -> `/academics/programme/BCA` -> `/admissions` -> `/contact`
2. **Public Search & Recovery**: Header Search -> `/search?q=...` -> Programme/Campus link (or `/Home/NotFoundPage` on 404)
3. **Student Faculty Lookup**: `/student/dashboard` -> `/student/timetable` -> Search/Day/Time -> Live Status & Room
4. **Student Leave Request -> Faculty Review**: `/student/forms` (Submit Yellow/Blue Form) -> `UniChristDemoStore` -> `/faculty/requests` (Approve/Reject) -> Updated status visible in `/student/forms`
5. **Cafeteria Order**: `/student/cafeteria` -> Select Vendor & Item -> Place Order -> Token & Order History
6. **Grievance -> HOD SLA Escalation**: `/student/grievance` -> `/faculty/grievances` -> `/hod/approvals` (Run SLA Cursor) -> `/admin/logs`
7. **Library & Bookstore**: `/student/library` (OPAC Search) | `/student/bookstore` (Filter -> Reserve Copy -> Reservation History)
8. **Lost & Found**: `/student/lostfound` -> Report Item / Search -> Submit Ownership Claim -> Updated Claim Status
9. **Faculty Teaching Workflow**: `/faculty/timetable` -> `/faculty/attendance` (Register & Demo Save) & `/faculty/marks` (Component Validation & Demo Save)
10. **Admin Governance**: `/admin/dashboard` -> `/admin/users` (Search, Filter, Add User Preview Modal) -> `/admin/bookings` -> `/admin/logs`
