# Software Requirements Specification (SRS) — Extracted Knowledge Base
**Sources**: `Assessment-1_Synopsis_SRS_UniChrist.pdf` (14 pages, extracted via `pdftotext`) & `DBMS_Project_Synopsis_and_SRS_Document.md`.

## 1. Project & Team Metadata (PDF p. 1–2)
- **Course**: `BCA381-4` — DBMS Project | **Class**: `4BCA-B` | **Academic Year**: `2025–2029` (Semester IV)
- **Institution**: CHRIST (Deemed to be University), Bangalore Yeshwanthpur Campus (BYC), Dept. of Computer Science
- **Guide**: Dr Hemanth K S (Associate Professor)
- **Team**: Mayank Raj Gupta (`2543115`, Lead), Sonti Sri Lakshmi Aslesha (`2543140`), Aadiya Naresh (`2543163`)

## 2. Problem Statement & Guide-Approved Solution (PDF p. 2–3, 10)
- **5 Core Campus Friction Points**: Finding Teachers, Cafeteria Queues, Scattered Services (Bookstore/Medical/Lost&Found/Parking), Maintenance Complaints, Finding Rooms.
- **Guide-Approved Architecture**: Replace impractical hardware/biometric tracking with an **Automated Timetable-Based Location Engine** matching `Faculty_Timetables` against current day/time (showing classroom/lab during lectures, or designated staff room/cabin during free hours).

## 3. 12 Core Modules (PDF p. 3–4)
1. Cafeteria Ordering (`Cafeteria_Vendors`, `Items`, `Orders`, `Order_Items`)
2. Bookstore & Store (`Store_Categories`, `Store_Inventory`, `Store_Orders`)
3. Medical Room (`Medical_Visits`, `Medical_Prescriptions`)
4. Lost & Found (`Lost_Found_Items`, `Lost_Found_Claims`)
5. Library OPAC (`Book_Categories`, `Library_Books`, `Circulation`)
6. Smart Parking (`Parking_Slots`, `Parking_Logs`)
7. Campus Events (`Campus_Events`, `Event_Registrations`)
8. College Clubs (`Student_Clubs`, `Club_Memberships`)
9. Teacher Schedule & Location (`Faculty_Timetables`, `Faculties`, `Campus_Rooms`)
10. Grievance Portal (`Grievances`, `Grievance_Audit_Logs`)
11. Study Resources (`Academic_Resources`)
12. Campus Map (`Campus_Blocks`, `Campus_Rooms`)

## 4. Functional Requirements (`FR-01` to `FR-16`, PDF p. 6–8)
- `FR-01` (High): Login & Role-Based Access (Student, Faculty, Vendor, Medical, Admin)
- `FR-02` (High): Timetable Storage (day, start/end time, room, subject, section)
- `FR-03` (High): Teacher Location lookup (in-class vs staff room)
- `FR-04` (High): Canteen Order + token + automatic stock decrement
- `FR-05` (Medium): College Store inventory & reservation
- `FR-06` (High): Health Room visit logs, first-aid, emergency alerts
- `FR-07` (Medium): Lost & Found photo/description & ownership claims
- `FR-08` (High): Library OPAC search, borrowing, overdue fines, reading desk
- `FR-09` (Medium): Parking Slots (2W, 4W, EV charging counts & gate logs)
- `FR-10` (Medium): Events Calendar & digital entry passes
- `FR-11` (Medium): Clubs Module & member signups
- `FR-12` (High): Grievance Ticket lifecycle (`Pending` -> `In-Progress` -> `Resolved`)
- `FR-13` (Medium): Study Material (PDF syllabus, PYQs, lab manuals)
- `FR-14` (High): Campus Map (block & floor room directory)
- `FR-15` (Medium): Admin Reports (daily sales, complaints, library returns)
- `FR-16` (High): Notifications (food ready, ticket updates, book due)

## 5. Non-Functional Requirements (`NFR-01` to `NFR-06`, PDF p. 8–9)
- `NFR-01` Response Time: < 500 ms with B-Tree indexes (`faculty_id`, `day_of_week`).
- `NFR-02` Security: Password hashing (PBKDF2/Bcrypt) + parameterized queries / stored procedures.
- `NFR-03` Data Consistency: ACID transactions + `SELECT ... FOR UPDATE` row locks.
- `NFR-04` Ease of Use: Mobile & desktop responsive; core tasks in <= 3 clicks.
- `NFR-05` Availability: Campus hours (7:30 AM – 7:30 PM) + daily backups.
- `NFR-06` Clean Schema: Normalized up to BCNF.
