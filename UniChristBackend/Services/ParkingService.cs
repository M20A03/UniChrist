using Microsoft.EntityFrameworkCore;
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
            return await _context.ParkingSlots.AsNoTracking()
                .Include(s => s.Block)
                .OrderBy(s => s.SlotCode)
                .ToListAsync();
        }

        public async Task<List<ParkingLog>> GetRecentLogsAsync(int take = 25)
        {
            return await _context.ParkingLogs.AsNoTracking()
                .Include(l => l.Slot).ThenInclude(s => s!.Block)
                .OrderByDescending(l => l.EntryTimestamp)
                .Take(take)
                .ToListAsync();
        }

        // One transactional write path. Do not retry a possibly committed stored procedure.
        public async Task<(bool Success, string Message, ParkingSlot? Slot)> ToggleSlotAsync(ToggleParkingSlotDto request)
        {
            var registration = request.VehicleRegNumber?.Trim().ToUpperInvariant();
            if (request.IsOccupied && (string.IsNullOrWhiteSpace(registration) || registration.Length > 30))
                return (false, "Enter a vehicle registration of at most 30 characters.", null);

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var slot = await _context.ParkingSlots.FindAsync(request.SlotId);
                if (slot == null) return (false, "Parking slot not found.", null);
                var activeLogs = await _context.ParkingLogs
                    .Where(l => l.SlotId == slot.SlotId && l.ExitTimestamp == null)
                    .Take(2).ToListAsync();
                if (activeLogs.Count > 1 || (!slot.IsOccupied && activeLogs.Count != 0))
                    return (false, "Slot and gate log disagree. Ask an administrator to reconcile the records.", null);

                if (slot.IsOccupied == request.IsOccupied)
                {
                    if (!request.IsOccupied) return (true, "Slot is already available.", slot);
                    if (slot.AssignedVehicleReg == registration && activeLogs.Count == 1 &&
                        activeLogs[0].VehicleRegNumber == registration)
                        return (true, "Vehicle is already parked in this slot.", slot);
                    return (false, "This slot is already occupied.", null);
                }

                slot.IsOccupied = request.IsOccupied;
                slot.AssignedVehicleReg = request.IsOccupied ? registration : null;
                if (request.IsOccupied)
                {
                    _context.ParkingLogs.Add(new ParkingLog
                    {
                        SlotId = slot.SlotId, UserId = request.UserId,
                        VehicleRegNumber = registration!, EntryTimestamp = DateTime.UtcNow
                    });
                }
                else if (activeLogs.Count == 1)
                    activeLogs[0].ExitTimestamp = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return (true, request.IsOccupied ? $"Slot {slot.SlotCode} marked OCCUPIED" : $"Slot {slot.SlotCode} released to AVAILABLE", slot);
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync();
                _context.ChangeTracker.Clear();
                return (false, "Slot changed concurrently. Refresh and retry.", null);
            }
            catch (Exception)
            {
                await tx.RollbackAsync();
                _context.ChangeTracker.Clear();
                return (false, "Parking update could not be completed. Refresh before retrying.", null);
            }
        }
    }
}
