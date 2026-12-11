# UniChrist 2.0 — Database Design, ERD, Normalization & SQL Objects

## 1. Entity-Relationship Diagram (ERD)
```mermaid
erDiagram
    ROLES ||--o{ USERS : assigns
    SCHOOLS ||--o{ DEPARTMENTS : contains
    DEPARTMENTS ||--o{ STUDENTS : enrolls
    DEPARTMENTS ||--o{ FACULTIES : employs
    USERS ||--o| STUDENTS : "is a"
    USERS ||--o| FACULTIES : "is a"
    CAMPUS_BLOCKS ||--o{ CAMPUS_ROOMS : houses
    CAMPUS_BLOCKS ||--o{ PARKING_SLOTS : contains
    CAMPUS_BLOCKS ||--o{ CAFETERIA_VENDORS : hosts
    FACULTIES ||--o{ FACULTY_TIMETABLES : teaches
    FACULTIES ||--o{ FACULTY_STATUS_OVERRIDES : sets
    CAFETERIA_VENDORS ||--o{ CAFETERIA_ITEMS : sells
    CAFETERIA_ORDERS ||--|{ CAFETERIA_ORDER_ITEMS : contains
    USERS ||--o{ CAFETERIA_ORDERS : places
    USERS ||--o{ GRIEVANCES : lodges
    GRIEVANCES ||--o{ GRIEVANCE_AUDIT_LOGS : tracks
    PARKING_SLOTS ||--o{ PARKING_LOGS : logs
    BOOK_CATEGORIES ||--o{ LIBRARY_BOOKS : classifies
```

## 2. Normalization Analysis (1NF to BCNF)
1. **First Normal Form (1NF)**: All tables (`users`, `faculties`, `faculty_timetables`, `cafeteria_orders`, `cafeteria_order_items`, `grievances`, `parking_slots`) contain atomic attributes with no repeating groups; multi-item orders are decomposed into `cafeteria_order_items`.
2. **Second Normal Form (2NF)**: Every non-key attribute is fully functionally dependent on the entire primary key. In `cafeteria_order_items`, `quantity`, `unit_price`, and `subtotal` depend on `(order_item_id)` / `(order_id, item_id)` rather than `order_id` or `item_id` alone.
3. **Third Normal Form (3NF)**: Transitive dependencies are eliminated: `dept_name` and `hod_name` are stored in `departments` (not repeated in `students` or `faculties`); `block_name` and GPS coordinates are stored in `campus_blocks` (not repeated in `campus_rooms` or `parking_slots`).
4. **Boyce-Codd Normal Form (BCNF)**: For every non-trivial functional dependency $X \rightarrow Y$, $X$ is a superkey (`register_number -> user_id`, `email -> user_id`, `slot_code -> slot_id`, `(block_id, room_number) -> room_id` enforced via `UNIQUE` indexes).
   - *Justified Controlled Denormalization*: `cafeteria_order_items.unit_price` and `subtotal` capture the historical price at purchase time so menu price changes never alter past order invoices.

## 3. Canonical MySQL Objects (`UniChristBackend/Database/`)
- **Schema**: `UniChrist_MySQL_Schema.sql`
- **Stored Procedures**:
  1. `sp_PlaceCafeteriaOrder` — ACID transaction checking stock `FOR UPDATE`, computing total, cycling daily token, inserting order + items, decrementing stock.
  2. `sp_GetFacultyCurrentLocation` — Resolves live faculty status (`IN_MEETING`/`ON_LEAVE` override > `IN_CLASS` timetable > `AVAILABLE` cabin).
  3. `sp_LodgeGrievanceTicket` — ACID transaction inserting grievance and initial `grievance_audit_logs` row.
  4. `sp_UpdateParkingOccupancy` / `sp_ToggleParkingSlot` — Atomic slot toggle + entry/exit `parking_logs` update.
- **MySQL Cursor**:
  5. `sp_EscalateOverdueGrievancesCursor` — Iterates over open grievances older than 48 hours via `DECLARE cur_overdue CURSOR FOR ...`, raises priority to `HIGH`, and records an automated SLA escalation audit log.
- **Triggers**:
  1. `trg_GrievanceAudit_AfterUpdate` — Automatic status transition audit trail.
  2. `trg_ValidateOrderItemStock_BeforeInsert` — Prevents order quantity exceeding `current_stock_qty`.
  3. `trg_CafeteriaInventory_AfterUpdate` — Blocks negative stock and auto-flags `is_available = 0` at 0 stock.
  4. `trg_LibraryInventory_BeforeUpdate` — Enforces `0 <= available_copies <= total_copies`.
  5. `trg_GrievanceValidate_BeforeInsert` — Rejects blank grievance subjects/descriptions.
- **Views**:
  1. `vw_LiveFacultyLocations`
  2. `vw_CafeteriaDailySalesReport`
  3. `vw_CafeteriaLiveQueue`
  4. `vw_GrievanceSLAReport`
  5. `vw_ActiveGrievancesSLA`
  6. `vw_ParkingOccupancySummary`
