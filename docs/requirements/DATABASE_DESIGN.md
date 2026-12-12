# Database Design Knowledge Base
**Sources**: `DBMS_CIA1_DatabaseDesign_Team12_UniChrist.pdf`, `Assessment-1_Synopsis_SRS_UniChrist.pdf`, `UniChristBackend/Database/`.

## 1. Canonical DBMS & Source Conflicts (Explicitly Recorded)
- **Conflict 1 (DBMS Engine)**: `Assessment-1_Synopsis_SRS_UniChrist.pdf` (Sec 6) mentions PostgreSQL / SQL Server / .NET, and root `UniChrist_Database_Schema_and_Data.sql` uses PostgreSQL-style `DROP TABLE ... CASCADE`. However, `UniChristBackend` uses `Pomelo.EntityFrameworkCore.MySql` + `MySqlConnector`, and `UniChristBackend/Database/UniChrist_MySQL_Schema.sql` targets **MySQL 8.0+ (`unichrist_db`)**. **Resolution (`DEC-002`)**: MySQL 8.0+ is canonical.
- **Conflict 2 (Table Count)**: `Assessment-1` Appendix (p. 12–13) lists 18 core tables; `DBMS_CIA1_DatabaseDesign_Team12_UniChrist.pdf` specifies 34 relational tables across all 12 modules; `UniChristDbContext.cs` currently maps 20 `DbSet`s covering the 4 critical modules + Library. **Resolution**: Preserve 20 EF Core tables for Phase 2 core verification and expand/document remaining 14 tables as needed.

## 2. Canonical MySQL Objects (`UniChristBackend/Database/UniChrist_Procedures_Triggers_Views.sql`)
- **Stored Procedures**: `sp_PlaceCafeteriaOrder`, `sp_GetFacultyCurrentLocation`, `sp_LodgeGrievanceTicket`, `sp_UpdateParkingOccupancy`, `sp_ToggleParkingSlot`.
- **Cursor**: `sp_EscalateOverdueGrievancesCursor` (escalates >48h open grievances to `HIGH` priority with audit log).
- **Triggers**: `trg_GrievanceAudit_AfterUpdate`, `trg_ValidateOrderItemStock_BeforeInsert`, `trg_CafeteriaInventory_AfterUpdate`, `trg_LibraryInventory_BeforeUpdate`, `trg_GrievanceValidate_BeforeInsert`.
- **Views**: `vw_LiveFacultyLocations`, `vw_CafeteriaDailySalesReport`, `vw_CafeteriaLiveQueue`, `vw_GrievanceSLAReport`, `vw_ActiveGrievancesSLA`, `vw_ParkingOccupancySummary`.
