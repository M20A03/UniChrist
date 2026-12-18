using Microsoft.EntityFrameworkCore;
namespace UniChristBackend.Data;
public static class Phase2Schema
{
    public static async Task ApplyAsync(UniChristDbContext db, CancellationToken ct = default)
    {
        // Trusted embedded, versioned DDL; only CREATE TABLE IF NOT EXISTS, no existing-data changes.
        foreach(var name in new[]{"UniChrist.Phase2Additions.sql","UniChrist.Phase3Additions.sql"})
        {
        using var resource = typeof(Phase2Schema).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException("Missing phase 2 schema resource.");
        using var reader = new StreamReader(resource);
        foreach (var sql in (await reader.ReadToEndAsync(ct)).Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (!sql.StartsWith("CREATE TABLE IF NOT EXISTS phase2_", StringComparison.Ordinal) && !sql.StartsWith("CREATE TABLE IF NOT EXISTS phase3_", StringComparison.Ordinal))
                throw new InvalidOperationException("Unexpected schema operation.");
            await db.Database.ExecuteSqlRawAsync(sql, ct);
        }
        }
    }
    public static async Task CheckAsync(UniChristDbContext db, CancellationToken ct = default)
    {
        // Check the mapped columns without loading anyone's records into a health probe.
        await db.CampusOfferings.AsNoTracking().Take(0).ToListAsync(ct);
        await db.CampusReservations.AsNoTracking().Take(0).ToListAsync(ct);
        await db.MedicalRequests.AsNoTracking().Take(0).ToListAsync(ct);
        await db.LostFoundReports.AsNoTracking().Take(0).ToListAsync(ct);
        await db.LostFoundClaims.AsNoTracking().Take(0).ToListAsync(ct);
        await db.LibraryRequests.AsNoTracking().Take(0).ToListAsync(ct);
        await db.AttendanceEntries.AsNoTracking().Take(0).ToListAsync(ct);
        await db.AssessmentScores.AsNoTracking().Take(0).ToListAsync(ct);
        await db.PrintJobs.AsNoTracking().Take(0).ToListAsync(ct);
        await db.PrintDocuments.AsNoTracking().Select(x=>new{x.JobId,x.ByteCount}).Take(0).ToListAsync(ct);
        await db.AcademicResources.AsNoTracking().Take(0).ToListAsync(ct);
        await db.VendorAssignments.AsNoTracking().Take(0).ToListAsync(ct);
        await db.ClassNotices.AsNoTracking().Take(0).ToListAsync(ct);
        await db.ProjectNotifications.AsNoTracking().Take(0).ToListAsync(ct);
        await db.ParkingReservations.AsNoTracking().Take(0).ToListAsync(ct);
        await db.CafeteriaCheckouts.AsNoTracking().Take(0).ToListAsync(ct);
        await db.CafeteriaPhotos.AsNoTracking().Select(x=>x.ItemId).Take(0).ToListAsync(ct);
    }
}
