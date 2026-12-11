# UniChrist 2.0 — ESE Presentations & Technical Viva Question Bank

## Presentation 1 — Analysis & Design
1. **Problem Statement**: Fragmented campus services (faculty availability, cafeteria queues, grievance tracking, parking occupancy) cause student delays and lack centralized relational auditing.
2. **Objectives**: Build an integrated ASP.NET Core MVC + MySQL 8.0+ platform with 5 isolated workspaces and 4 ACID-compliant DBMS modules.
3. **SRS & Feasibility**: Technical (.NET 8 + MySQL), Operational (role-based portals for Student/Faculty/HOD/Admin), Economic (open-source stack).
4. **Database Design**: 18+ normalized tables (1NF -> BCNF), strict PK/FK/UNIQUE constraints, ER diagram.

## Presentation 2 — 50% Implementation
1. **Backend Architecture**: `UniChristDbContext`, `Services/` layer, `PasswordService` (PBKDF2), Cookie Authentication.
2. **Database Objects**: Stored Procedures (`sp_PlaceCafeteriaOrder`, `sp_GetFacultyCurrentLocation`, `sp_LodgeGrievanceTicket`, `sp_UpdateParkingOccupancy`), Triggers, Views, and Cursor (`sp_EscalateOverdueGrievancesCursor`).
3. **Frontend Integration**: Institutional `#0B2343` / `#C5A059` / `#F6F5F1` design system with `Source Serif 4` and `Inter`.

## Presentation 3 — Final Application & Viva
1. **End-to-End Modules**: Faculty Location, Smart Cafeteria, Grievance Management, Smart Parking.
2. **Security**: PBKDF2 hashing, HTTP-only cookies, `[Authorize(Roles = ...)]`, `[ValidateAntiForgeryToken]`, restricted CORS.
3. **Testing**: 30 xUnit test cases + Playwright 6-viewport responsive & RBAC verification.

---

## Technical Viva Question Bank (Selected Q&A)
1. **Q: Why did you normalize up to BCNF, and where did you use controlled denormalization?**
   **A:** BCNF ensures every determinant is a candidate key (e.g., `register_number`, `slot_code`, `(block_id, room_number)`). We kept controlled denormalization in `cafeteria_order_items.unit_price` and `subtotal` so historical order invoices remain immutable if menu prices change later.
2. **Q: How does `sp_PlaceCafeteriaOrder` prevent race conditions and overselling?**
   **A:** It wraps the order inside `START TRANSACTION ... COMMIT` and locks the selected `cafeteria_items` row using `SELECT ... FOR UPDATE`, verifying `current_stock_qty >= p_quantity` before inserting order items and decrementing stock.
3. **Q: What happens when a cafeteria item's stock reaches zero?**
   **A:** The `BEFORE UPDATE` trigger `trg_CafeteriaInventory_AfterUpdate` rejects negative stock (`SIGNAL SQLSTATE '45000'`) and automatically sets `is_available = 0` when `current_stock_qty = 0`.
4. **Q: How did you implement a MySQL Cursor and why?**
   **A:** `sp_EscalateOverdueGrievancesCursor` declares `cur_overdue CURSOR FOR` open grievances older than 48 hours, iterates row-by-row with a `NOT FOUND` handler, escalates priority to `HIGH`, and inserts an SLA audit entry into `grievance_audit_logs`.
5. **Q: How is Role-Based Access Control (RBAC) enforced?**
   **A:** Passwords are verified with PBKDF2 (`PasswordHasher<User>`), an HTTP-only authentication cookie is issued with `ClaimTypes.Role`, and every Area controller enforces `[Authorize(Roles = "...")]` on the server—eliminating client-side role switching.
