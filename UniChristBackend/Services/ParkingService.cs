using System.Data;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Services
{
    public interface IParkingService
    {
        Task<List<ParkingSlot>> GetSlotsAsync();
        Task<List<ParkingLog>> GetRecentLogsAsync(int take = 25);
        Task<(bool Success, string Message, ParkingSlot? Slot)> ToggleSlotAsync(ToggleParkingSlotDto request);
    }

    public class ParkingService : IParkingService
    {
        private readonly UniChristDbContext _context;

        public ParkingService(UniChristDbContext context)
        {
            _context = context;
        }

        public async Task<List<ParkingSlot>> GetSlotsAsync()
        {
            return await _context.ParkingSlots
                .Include(s => s.Block)
                .OrderBy(s => s.SlotCode)
                .ToListAsync();
        }

        public async Task<List<ParkingLog>> GetRecentLogsAsync(int take = 25)
        {
            return await _context.ParkingLogs
                .Include(l => l.Slot).ThenInclude(s => s!.Block)
                .OrderByDescending(l => l.EntryTimestamp)
                .Take(take)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message, ParkingSlot? Slot)> ToggleSlotAsync(ToggleParkingSlotDto request)
        {
            var slot = await _context.ParkingSlots.FindAsync(request.SlotId);
            if (slot == null)
            {
                return (false, "Parking slot not found.", null);
            }

            var vehicleReg = request.IsOccupied
                ? (string.IsNullOrWhiteSpace(request.VehicleRegNumber) ? "KA-04-XX-0000" : request.VehicleRegNumber.Trim().ToUpperInvariant())
                : null;

            // Try calling sp_UpdateParkingOccupancy stored procedure first
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_UpdateParkingOccupancy";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new MySqlParameter("p_slot_id", request.SlotId));
                cmd.Parameters.Add(new MySqlParameter("p_is_occupied", request.IsOccupied));
                cmd.Parameters.Add(new MySqlParameter("p_vehicle_reg", (object?)vehicleReg ?? DBNull.Value));
                cmd.Parameters.Add(new MySqlParameter("p_user_id", (object?)request.UserId ?? DBNull.Value));

                await cmd.ExecuteNonQueryAsync();
                await _context.Entry(slot).ReloadAsync();

                return (true,
                    slot.IsOccupied ? $"Slot {slot.SlotCode} allocated to {slot.AssignedVehicleReg}" : $"Slot {slot.SlotCode} released to AVAILABLE",
                    slot);
            }
            catch
            {
                // Fallback to EF Core transaction
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                slot.IsOccupied = request.IsOccupied;
                slot.AssignedVehicleReg = vehicleReg;

                if (request.IsOccupied)
                {
                    _context.ParkingLogs.Add(new ParkingLog
                    {
                        SlotId = slot.SlotId,
                        UserId = request.UserId,
                        VehicleRegNumber = vehicleReg ?? "KA-04-XX-0000",
                        EntryTimestamp = DateTime.UtcNow
                    });
                }
                else
                {
                    var activeLog = await _context.ParkingLogs
                        .Where(l => l.SlotId == slot.SlotId && l.ExitTimestamp == null)
                        .OrderByDescending(l => l.EntryTimestamp)
                        .FirstOrDefaultAsync();

                    if (activeLog != null)
                    {
                        activeLog.ExitTimestamp = DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return (true,
                    slot.IsOccupied ? $"Slot {slot.SlotCode} marked OCCUPIED" : $"Slot {slot.SlotCode} released to AVAILABLE",
                    slot);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, $"Parking update failed: {ex.Message}", null);
            }
        }
    }
}
