using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Services
{
    public interface IGrievanceService
    {
        Task<List<Grievance>> GetGrievancesAsync(string? status = null, int? studentId = null, int? reviewerId = null);
        Task<(bool Success, int TicketId, string Message)> LodgeGrievanceAsync(CreateGrievanceDto request);
        Task<(bool Success, string Message)> UpdateStatusAsync(int ticketId, UpdateGrievanceStatusDto request, int? reviewerId = null);
        Task<int> RunOverdueEscalationCursorAsync();
    }

    public class GrievanceService : IGrievanceService
    {
        private readonly UniChristDbContext _context;

        public GrievanceService(UniChristDbContext context)
        {
            _context = context;
        }

        public async Task<List<Grievance>> GetGrievancesAsync(string? status = null, int? studentId = null, int? reviewerId = null)
        {
            var query = _context.Grievances.AsNoTracking()
                .Include(g => g.Student)
                .Include(g => g.Room).ThenInclude(r => r!.Block)
                .Include(g => g.AssignedStaff)
                .Include(g => g.AuditLogs)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(g => g.Status == status);
            }

            if (studentId.HasValue)
            {
                query = query.Where(g => g.StudentId == studentId.Value);
            }

            if (reviewerId.HasValue)
                query = query.Where(g => _context.Faculties.Any(f => f.FacultyId == reviewerId.Value && f.User!.IsActive &&
                    _context.Students.Any(s => s.StudentId == g.StudentId && s.DeptId == f.DeptId)));
            return await query.OrderByDescending(g => g.CreatedAt).ToListAsync();
        }

        public async Task<(bool Success, int TicketId, string Message)> LodgeGrievanceAsync(CreateGrievanceDto request)
        {
            if (string.IsNullOrWhiteSpace(request.TicketSubject) || string.IsNullOrWhiteSpace(request.Description) || request.TicketSubject.Trim().Length > 150 || request.Description.Trim().Length > 4000 || string.IsNullOrWhiteSpace(request.Category) || request.Category.Length > 50)
            {
                return (false, 0, "Enter a valid category, subject (150 characters) and description (4000 characters).");
            }

            var priority = request.Priority?.Trim().ToUpperInvariant();
            if (priority is not ("LOW" or "MEDIUM" or "HIGH" or "URGENT")) return (false, 0, "Invalid priority.");
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var grievance = new Grievance
                {
                    StudentId = request.StudentId,
                    Category = request.Category,
                    RoomId = request.RoomId,
                    TicketSubject = request.TicketSubject.Trim(),
                    Description = request.Description.Trim(),
                    Priority = priority,
                    Status = "PENDING",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Grievances.Add(grievance);
                _context.GrievanceAuditLogs.Add(new GrievanceAuditLog
                {
                    Grievance = grievance,
                    ChangedByUserId = grievance.StudentId,
                    PreviousStatus = null,
                    NewStatus = "PENDING",
                    ActionTimestamp = DateTime.UtcNow,
                    ActionComment = "Ticket submitted by student."
                });

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return (true, grievance.TicketId, "Grievance ticket registered successfully.");
            }
            catch (Exception)
            {
                await tx.RollbackAsync();
                _context.ChangeTracker.Clear();
                return (false, 0, "Could not register grievance. Please try again.");
            }
        }

        public async Task<(bool Success, string Message)> UpdateStatusAsync(int ticketId, UpdateGrievanceStatusDto request, int? reviewerId = null)
        {
            var grievance = await _context.Grievances.FindAsync(ticketId);
            if (grievance == null)
            {
                return (false, "Grievance ticket not found.");
            }

            if (reviewerId.HasValue && !await _context.Faculties.AnyAsync(f => f.FacultyId == reviewerId.Value && f.User!.IsActive &&
                _context.Students.Any(s => s.StudentId == grievance.StudentId && s.DeptId == f.DeptId)))
                return (false, "Ticket not found or outside your department.");
            var newStatus = request.NewStatus?.Trim().ToUpperInvariant();
            if (newStatus is not ("PENDING" or "ASSIGNED" or "IN_PROGRESS" or "RESOLVED" or "CLOSED" or "REJECTED") || request.ResolutionNotes?.Length > 4000 || request.ActionComment?.Length > 1000)
                return (false, "Invalid status or review note.");
            var prev = grievance.Status;
            if (prev == newStatus) return (true, "Ticket already has this status.");
            grievance.Status = newStatus;

            if (grievance.Status == "RESOLVED" || grievance.Status == "CLOSED")
            {
                grievance.ResolvedAt = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(request.ResolutionNotes))
                {
                    grievance.ResolutionNotes = request.ResolutionNotes;
                }
            }

            _context.GrievanceAuditLogs.Add(new GrievanceAuditLog
            {
                TicketId = grievance.TicketId,
                ChangedByUserId = request.ChangedByUserId,
                PreviousStatus = prev,
                NewStatus = grievance.Status,
                ActionTimestamp = DateTime.UtcNow,
                ActionComment = request.ActionComment ?? $"Status updated to {grievance.Status}"
            });

            await _context.SaveChangesAsync();
            return (true, $"Ticket #{ticketId} updated to {grievance.Status}");
        }

        public async Task<int> RunOverdueEscalationCursorAsync()
        {
            var cutoff = DateTime.UtcNow.AddHours(-48);
                var overdue = await _context.Grievances
                    .Where(g => (g.Status == "PENDING" || g.Status == "ASSIGNED") && (g.Priority == "LOW" || g.Priority == "MEDIUM") && g.CreatedAt <= cutoff)
                    .ToListAsync();

                foreach (var g in overdue)
                {
                    g.Priority = "HIGH";
                    _context.GrievanceAuditLogs.Add(new GrievanceAuditLog
                    {
                        TicketId = g.TicketId,
                        ChangedByUserId = g.StudentId,
                        PreviousStatus = g.Status,
                        NewStatus = g.Status,
                        ActionTimestamp = DateTime.UtcNow,
                        ActionComment = "Automated 48h SLA Escalation: Priority raised to HIGH."
                    });
                }

                await _context.SaveChangesAsync();
                return overdue.Count;
        }
    }
}
