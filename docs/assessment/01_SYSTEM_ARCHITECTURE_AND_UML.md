# UniChrist 2.0 — System Architecture & UML Diagrams
**CHRIST (Deemed to be University), Bangalore Yeshwanthpur Campus | BCA381-4 DBMS Project**

## 1. Layered MVC + Service + MySQL Architecture
UniChrist 2.0 consolidates the university web presence and campus ERP into a single **ASP.NET Core 8.0 MVC** application (`UniChristBackend`) backed by **MySQL 8.0+ (`unichrist_db`)** via Entity Framework Core 8 (`Pomelo.EntityFrameworkCore.MySql`) and `MySqlConnector` ADO.NET stored procedure calls.

```mermaid
flowchart TD
    Browser["Browser / Mobile Client (360px - 1440px)"] --> Auth["Cookie Auth & RBAC Middleware"]
    Auth --> Public["Public Portal (Home, Admissions, Academics, Research, Campus Life, Placements, News, Contact)"]
    Auth --> Student["Student Area (/student/*) [STUDENT, ADMIN]"]
    Auth --> Faculty["Faculty Area (/faculty/*) [FACULTY, HOD, ADMIN]"]
    Auth --> HOD["HOD Area (/hod/*) [HOD, ADMIN]"]
    Auth --> Admin["Admin Area (/admin/*) [ADMIN]"]
    Student & Faculty & HOD & Admin --> Services["Service Layer (IFacultyLocationService, ICafeteriaService, IGrievanceService, IParkingService, IPasswordService)"]
    Services --> EF["EF Core 8 + Transactions"]
    Services --> ADO["ADO.NET Stored Procedures & Cursor"]
    EF & ADO --> MySQL[("MySQL 8.0+ unichrist_db")]
```

## 2. Context Diagram (DFD Level 0)
```mermaid
flowchart LR
    S["Student"] -->|Login, Cafeteria Order, Grievance, Parking, Faculty Search| UC["UniChrist 2.0 ERP"]
    F["Faculty"] -->|Login, Timetable, Availability Override, Grievance Update| UC
    H["HOD"] -->|Login, SLA Cursor Escalation, Faculty Oversight| UC
    A["Admin"] -->|Login, User/Role Governance, Audit Logs| UC
    UC -->|Tokens, Live Locations, Ticket Status, Reports| S & F & H & A
```

## 3. DFD Level 1 — Four Critical DBMS Modules
```mermaid
flowchart TD
    U["Authenticated User"] --> P1["1.0 Faculty Location Engine"]
    U --> P2["2.0 Smart Cafeteria Ordering"]
    U --> P3["3.0 Grievance & SLA Management"]
    U --> P4["4.0 Smart Parking Gate Control"]
    P1 <-->|sp_GetFacultyCurrentLocation| DB1[("faculties, faculty_timetables, faculty_status_overrides")]
    P2 <-->|ACID Transaction + Trigger| DB2[("cafeteria_items, cafeteria_orders, cafeteria_order_items")]
    P3 <-->|sp_LodgeGrievanceTicket + Cursor| DB3[("grievances, grievance_audit_logs")]
    P4 <-->|sp_UpdateParkingOccupancy| DB4[("parking_slots, parking_logs")]
```

## 4. Use-Case Overview
- **Public Visitor**: Browse university schools, admissions, research, campus life, placements, news, contact, and sign in.
- **Student**: Check live faculty location, order cafeteria meals with token generation, lodge & track grievances, reserve/release parking slots, search Library OPAC, compute 85% attendance margin and SGPA.
- **Faculty**: View teaching schedule, set real-time availability overrides (`IN_MEETING`, `EXAM_DUTY`, `ON_LEAVE`), update assigned grievances.
- **HOD**: Monitor departmental faculty workload, execute 48h SLA cursor escalation (`sp_EscalateOverdueGrievancesCursor`), resolve grievances.
- **Admin**: Inspect system users/roles, monitor parking & cafeteria operations, audit trigger/cursor logs.

## 5. Sequence Diagram — Atomic Cafeteria Order
```mermaid
sequenceDiagram
    participant S as Student Browser
    participant C as CampusController
    participant Svc as CafeteriaService
    participant DB as MySQL (unichrist_db)
    S->>C: POST /student/cafeteria/order (AntiForgeryToken)
    C->>Svc: PlaceOrderAsync(userId, vendorId, itemId, qty)
    Svc->>DB: BEGIN TRANSACTION
    Svc->>DB: Check stock & price (cafeteria_items)
    DB-->>Svc: Stock sufficient
    Svc->>DB: Decrement stock & INSERT cafeteria_orders + items
    DB-->>Svc: Trigger trg_CafeteriaInventory_AfterUpdate
    Svc->>DB: COMMIT
    Svc-->>C: OrderResponseDto (TokenNumber, TotalAmount)
    C-->>S: Redirect with Token # confirmation
```
