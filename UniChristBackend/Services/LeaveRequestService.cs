using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Services;

public sealed class LeaveRequestService(UniChristDbContext db)
{
    public Task<List<LeaveRequestRow>> MineAsync(int studentId, CancellationToken ct = default) =>
        Rows(db.LeaveRequests.AsNoTracking().Where(x => x.StudentId == studentId && x.Student!.User!.IsActive), ct);

    private IQueryable<LeaveRequest> ReviewScope(int actor, bool admin)
    {
        var q = db.LeaveRequests.AsQueryable();
        return admin ? q : q.Where(x => db.Faculties.Any(f => f.FacultyId == actor && f.User!.IsActive && f.DeptId == x.Student!.DeptId));
    }

    public Task<List<LeaveRequestRow>> ReviewQueueAsync(int actor, bool admin, CancellationToken ct = default) =>
        Rows(ReviewScope(actor, admin).AsNoTracking(), ct);

    private static Task<List<LeaveRequestRow>> Rows(IQueryable<LeaveRequest> q, CancellationToken ct) =>
        q.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.RequestId).Take(100)
        .Select(x => new LeaveRequestRow(x.RequestId, x.Student!.User!.FullName, x.Student.User.RegisterNumber,
            x.FormType, x.AbsenceDate, x.Reason, x.Status, x.CreatedAt, x.ReviewedAt, x.ReviewNote)).ToListAsync(ct);

    public async Task<(bool Success, string Message)> SubmitAsync(int studentId, string? type, DateOnly? date, string? reason, CancellationToken ct = default)
    {
        type = type?.Trim().ToUpperInvariant();
        reason = reason?.Trim();
        if (type is not ("YELLOW" or "BLUE") || date == null || string.IsNullOrWhiteSpace(reason) || reason.Length > 500)
            return (false, "Select a form type, absence date and a reason of at most 500 characters.");
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5.5));
        if (date.Value < today.AddDays(-90) || date.Value > today.AddDays(180))
            return (false, "Choose a date between 90 days ago and 180 days ahead.");
        // READ COMMITTED avoids shared next-key locks from the previous SERIALIZABLE
        // duplicate query. The existing student PK is a per-student database mutex.
        // All app submission paths share this method, including API and MVC.
        return await MySqlWriteConflict.RetryAsync(db,async () =>
        {
            await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted,ct);
            var locked=await db.Students.FromSqlInterpolated($"SELECT * FROM students WHERE student_id = {studentId} FOR UPDATE")
                .AsNoTracking().ToListAsync(ct);
            if(locked.Count!=1 || !await db.Students.AnyAsync(s=>s.StudentId==studentId&&s.User!.IsActive&&s.User.Role!.RoleName=="STUDENT",ct))
                return (false,"An active student profile is required.");
            if(await db.LeaveRequests.AnyAsync(x=>x.StudentId==studentId&&x.FormType==type&&x.AbsenceDate==date.Value&&x.Reason==reason&&x.Status=="PENDING",ct))
                return(false,"An identical request is already awaiting review.");
            var row=new LeaveRequest{StudentId=studentId,FormType=type,AbsenceDate=date.Value,Reason=reason,CreatedAt=DateTime.UtcNow};
            db.LeaveRequests.Add(row);
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return(true,$"Request #{row.RequestId} submitted for review.");
        },(false,"Request could not be saved. Refresh your history before retrying."),ct);
    }

    public async Task<(bool Success, string Message)> ReviewAsync(int actor, bool admin, int requestId, string? decision, string? note, CancellationToken ct = default)
    {
        decision = decision?.Trim().ToUpperInvariant();
        note = note?.Trim();
        if (decision is not ("APPROVED" or "REJECTED") || note?.Length > 500)
            return (false, "Choose a valid decision and a note of at most 500 characters.");
        if (!await db.Users.AnyAsync(u => u.UserId == actor && u.IsActive, ct))
            return (false, "An active reviewer account is required.");
        var row = await ReviewScope(actor, admin).SingleOrDefaultAsync(x => x.RequestId == requestId, ct);
        if (row == null) return (false, "Request not found or outside your department.");
        if (row.Status != "PENDING") return (false, "This request has already been reviewed.");
        row.Status = decision;
        row.ReviewedByUserId = actor;
        row.ReviewedAt = DateTime.UtcNow;
        row.ReviewNote = note;
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return (false, "Another reviewer has already updated this request. Refresh the queue."); }
        return (true, $"Request #{requestId} {decision.ToLowerInvariant()}.");
    }
}
