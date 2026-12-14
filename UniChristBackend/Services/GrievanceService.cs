using System.Data;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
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
            var query = _context.Grievances
                .Include(g => g.Student)
                .Include(g => g.Room).ThenInclude(r => r!.Block)
                .Include(g => g.AssignedStaff)
                .Include(g => g.AuditLogs)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(g => g.Status == status);
            }

            if (studentId.HasValue && studentId.Value > 0)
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
            if (string.IsNullOrWhiteSpace(request.TicketSubject) || string.IsNullOrWhiteSpace(request.Description))
            {
                return (false, 0, "Subject and description are required.");
            }

            // Try calling sp_LodgeGrievanceTicket first
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_LodgeGrievanceTicket";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new MySqlParameter("p_student_id", request.StudentId));
                cmd.Parameters.Add(new MySqlParameter("p_category", request.Category));
                cmd.Parameters.Add(new MySqlParameter("p_room_id", (object?)request.RoomId ?? DBNull.Value));
                cmd.Parameters.Add(new MySqlParameter("p_subject", request.TicketSubject.Trim()));
                cmd.Parameters.Add(new MySqlParameter("p_description", request.Description.Trim()));
                cmd.Parameters.Add(new MySqlParameter("p_priority", request.Priority));

                var outTicketId = new MySqlParameter("p_ticket_id", MySqlDbType.Int32)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outTicketId);

                await cmd.ExecuteNonQueryAsync();
                var ticketId = Convert.ToInt32(outTicketId.Value);
                return (true, ticketId, "Grievance ticket registered via sp_LodgeGrievanceTicket.");
            }
            catch
            {
                // Fallback to EF Core Transaction
            }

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
                    Priority = string.IsNullOrWhiteSpace(request.Priority) ? "MEDIUM" : request.Priority,
                    Status = "PENDING",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Grievances.Add(grievance);
                await _context.SaveChangesAsync();

                _context.GrievanceAuditLogs.Add(new GrievanceAuditLog
                {
                    TicketId = grievance.TicketId,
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
            catch (Exception ex)
            {
                await tx.RollbackAsync();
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
            var prev = grievance.Status;
            grievance.Status = request.NewStatus.ToUpperInvariant();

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
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_EscalateOverdueGrievancesCursor";
                cmd.CommandType = CommandType.StoredProcedure;

                var outCount = new MySqlParameter("p_escalated_count", MySqlDbType.Int32)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outCount);

                await cmd.ExecuteNonQueryAsync();
                return Convert.ToInt32(outCount.Value);
            }
            catch
            {
                // Fallback EF Core escalation if SP not loaded
                var cutoff = DateTime.UtcNow.AddHours(-48);
                var overdue = await _context.Grievances
                    .Where(g => (g.Status == "PENDING" || g.Status == "ASSIGNED") && g.Priority != "HIGH" && g.CreatedAt <= cutoff)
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
}
