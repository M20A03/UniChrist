# UniChrist 2.0 — Complete Route Inventory
## Public Routes (`_PublicLayout.cshtml`)
- `/` (`Home/Index`) — Institutional Homepage
- `/about` (`About/Index`) — History, Vision & Mission, Leadership
- `/academics` (`Academics/Index`) — Academic Schools & Programmes
- `/academics/programme/{code}` (`Academics/Programme`) — Individual Programme Details
- `/admissions` (`Admissions/Index`) — Admissions Process, Eligibility, Fees
- `/research` (`Research/Index`) — Research Centres & PhD Cell
- `/campus-life` (`CampusLife/Index`) — Campus Life & Facilities
- `/placements` (`Home/Placements`) — Placements & Career Guidance
- `/news` (`News/Index`) & `/news/details/{id}` (`News/Details`) — News, Notices & Details
- `/contact` (`Contact/Index`) — Campus Contact & Directions
- `/search?q=...` (`Home/Search`) — Search Results
- `/Home/Privacy` — Privacy Policy & Prototype Disclosure
- `/Home/NotFoundPage` — HTTP 404 Page
- `/Account/Login`, `/Account/Logout`, `/Account/AccessDenied` — Authentication & RBAC

## Student Area (`/student/*`, `_StudentLayout.cshtml`)
`/student/dashboard`, `/student/attendance`, `/student/marks`, `/student/timetable`, `/student/forms`, `/student/resources`, `/student/examinations`, `/student/cafeteria`, `/student/bookstore`, `/student/library`, `/student/parking`, `/student/medical`, `/student/lostfound`, `/student/grievance`, `/student/events`, `/student/clubs`, `/student/map`, `/student/transit`, `/student/printing`, `/student/directory`, `/student/idcard`, `/student/profile`

## Faculty Area (`/faculty/*`, `_FacultyLayout.cshtml`)
`/faculty/dashboard`, `/faculty/timetable`, `/faculty/location`, `/faculty/attendance`, `/faculty/marks`, `/faculty/requests`, `/faculty/grievances`

## HOD Area (`/hod/*`, `_HodLayout.cshtml`)
`/hod/dashboard`, `/hod/faculty`, `/hod/approvals`, `/hod/analytics`

## Admin Area (`/admin/*`, `_AdminLayout.cshtml`)
`/admin/dashboard`, `/admin/users`, `/admin/approvals`, `/admin/bookings`, `/admin/logs`
