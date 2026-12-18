using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Controllers;

[Authorize, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ClassNoticesController(UniChristDbContext db) : Controller
{
    private int Actor => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    private IQueryable<FacultyTimetable> Assigned() => db.FacultyTimetables.AsNoTracking().Where(s =>
        s.FacultyId == Actor && s.Faculty!.User!.IsActive && s.Faculty.User.Role!.RoleName == "FACULTY" &&
        s.ClassSection != "" && s.CourseCode != "");

    [Authorize(Roles = "FACULTY"), HttpGet("/faculty/announcements")]
    public async Task<IActionResult> Manage(CancellationToken ct)
    {
        if (Actor <= 0) return Unauthorized();
        var slots = await Assigned().OrderBy(s => s.CourseCode).ThenBy(s => s.ClassSection).ToListAsync(ct);
        var mine = await ClassNoticeScope.Current(db).AsNoTracking().Where(n => n.AuthorId == Actor)
            .OrderByDescending(n => n.UpdatedAt).Take(100).ToListAsync(ct);
        return View(new ClassBoard(slots, mine));
    }

    [Authorize(Roles = "STUDENT"), HttpGet("/student/announcements"), HttpGet("/student/announcements/{id:int}")]
    public async Task<IActionResult> Index(int? id, CancellationToken ct)
    {
        if (Actor <= 0) return Unauthorized();
        var notices = ClassNoticeScope.Delivered(db, Actor).AsNoTracking();
        if (id.HasValue) notices = notices.Where(n => n.Id == id.Value);
        var rows = await notices.OrderByDescending(n => n.UpdatedAt).ThenByDescending(n => n.Id).Take(100).ToListAsync(ct);
        if (id.HasValue && rows.Count == 0) return NotFound();
        if (Request.Query["fragment"] == "rows") return PartialView("_Messages", rows);
        return View(rows);
    }

    private IActionResult Feedback(string message, bool error = false)
    {
        TempData[error ? "Error" : "Success"] = message;
        return LocalRedirect("/faculty/announcements");
    }

    private static bool Valid(string? title, string? body) =>
        !string.IsNullOrWhiteSpace(title) && title.Length <= 120 &&
        !string.IsNullOrWhiteSpace(body) && body.Length <= 1500;

    [Authorize(Roles = "FACULTY"), HttpPost("/faculty/announcements"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int scheduleId, Guid requestKey, string? title, string? body, CancellationToken ct)
    {
        if (Actor <= 0) return Unauthorized();
        if (!ModelState.IsValid || requestKey == Guid.Empty || !Valid(title, body))
            return Feedback("Choose an assigned class and enter a title and message.", true);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var target = await Assigned().Where(s => s.ScheduleId == scheduleId)
            .Select(s => new { s.ClassSection, s.CourseCode, DeptId = s.Faculty!.DeptId }).SingleOrDefaultAsync(ct);
        if (target == null) return NotFound();
        var key = $"class-{Actor}-{requestKey:N}";
        if (await db.ClassNotices.AnyAsync(n => n.RequestKey == key, ct))
            return Feedback("This form has already been submitted. Check your recent notices.");
        var recipients = await db.Students.AsNoTracking().Where(s => s.User!.IsActive &&
            s.User.Role!.RoleName == "STUDENT" && s.DeptId == target.DeptId &&
            s.ClassSection == target.ClassSection).Select(s => s.StudentId).ToListAsync(ct);
        if (recipients.Count == 0) return Feedback("There are no enrolled students in this section.", true);
        var notice = new ClassNotice {
            AuthorId = Actor, ScheduleId = scheduleId, DeptId = target.DeptId, Section = target.ClassSection,
            CourseCode = target.CourseCode, Title = title!.Trim(), Body = body!.Trim(), NoticeKey = key, RequestKey = key
        };
        db.ClassNotices.Add(notice);
        try
        {
            await db.SaveChangesAsync(ct);
            foreach (var id in recipients)
                db.ProjectNotifications.Add(new ProjectNotification {
                    UserId = id, Kind = "CLASS", DedupKey = key, Message = "New class announcement",
                    Path = $"/student/announcements/{notice.Id}"
                });
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlConnector.MySqlException { Number: 1062 })
        {
            await tx.RollbackAsync(ct);
            return Feedback("Duplicate submission. Check your recent notices.", true);
        }
        return Feedback($"Published to {recipients.Count} enrolled students.");
    }

    [Authorize(Roles = "FACULTY"), HttpPost("/faculty/announcements/change"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Change(int id, int version, string? operation, string? title, string? body, CancellationToken ct)
    {
        if (Actor <= 0) return Unauthorized();
        if (!ModelState.IsValid || operation is not ("edit" or "withdraw")) return BadRequest();
        var row = await ClassNoticeScope.Current(db).SingleOrDefaultAsync(n => n.Id == id && n.AuthorId == Actor, ct);
        if (row == null) return NotFound();
        if (row.Withdrawn || version != row.Version) return Feedback("The notice has changed. Review its current version.", true);
        if (operation == "edit" && !Valid(title, body)) return Feedback("Enter a valid title and message.", true);
        row.Version++;
        row.UpdatedAt = DateTime.UtcNow;
        row.Withdrawn = operation == "withdraw";
        var receipts = await db.ProjectNotifications.Where(m => m.Kind == "CLASS" && m.DedupKey == row.NoticeKey).ToListAsync(ct);
        db.ProjectNotifications.RemoveRange(receipts);
        if (!row.Withdrawn)
        {
            row.Title = title!.Trim();
            row.Body = body!.Trim();
            row.NoticeKey = $"revision-{Guid.NewGuid():N}";
            foreach (var old in receipts)
                db.ProjectNotifications.Add(new ProjectNotification {
                    UserId = old.UserId, Kind = "CLASS", DedupKey = row.NoticeKey,
                    Message = "Class announcement updated", Path = old.Path
                });
        }
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return Feedback("The notice has changed. Review its current version.", true); }
        return Feedback(row.Withdrawn ? "Announcement withdrawn." : "Announcement updated.");
    }
}
