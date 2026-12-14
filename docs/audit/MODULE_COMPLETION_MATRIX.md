# Phase 2 module delivery
| Module | Implemented scope | Acceptance |
|---|---|---|
| Auth and admin | Project account setup, role/profile assignment, enable/disable | Isolated tests passed; production bootstrap needed |
| Reference data | Schools/departments, buildings/rooms, timetable, books, cafeteria items, parking and vendor assignments | Isolated MVC tests passed |
| Leave | Persistent student submission and faculty review | Isolated tests passed |
| Cafeteria | Multi-item orders, stock concurrency, vendor scope, status transitions and cancellation | Isolated tests passed |
| Parking | Allocation, release, security role desk | Isolated tests passed |
| Grievance | Department-scoped workflow | Existing regression suite passed |
| Bookstore | Project reservation and review | Isolated tests passed |
| Events and clubs | Project registration/application and capacity | Implemented; official openings not asserted |
| Medical | Appointment request and staff review | Isolated tests passed; clinical records excluded |
| Lost and found | Report moderation, private ownership claims | Isolated tests passed |
| Library | Request, issue, return, inventory and history | Isolated tests passed |
| Attendance and marks | Assigned faculty writes, student-scoped reads | Isolated tests passed |
| Printing | Private bounded PDF storage, quote/accept/complete/cancel | Isolated tests passed; no physical printer integration |
| Resources | Approved HTTPS resource links scoped to assigned class | Isolated tests passed |
| Notifications | Database-backed recent status display | Real-time delivery remains Phase 3 |
| Live acceptance | Railway deployment and project user setup | Separate release gate |

Evidence: https://github.com/M20A03/UniChrist/actions/runs/49387541356
