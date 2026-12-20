using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;

public sealed class CampusWorkflowService(UniChristDbContext db)
{
    public static bool ValidKind(string? kind) => kind is "STORE" or "EVENT" or "CLUB";
    private Task<bool> ActiveStudent(int id,CancellationToken ct)=>db.Students.AnyAsync(x=>x.StudentId==id&&x.User!.IsActive,ct);
    private static DateOnly Today=>DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330));
    private async Task<bool> Save(CancellationToken ct)
    {
        try{await db.SaveChangesAsync(ct);return true;}
        catch(DbUpdateException){db.ChangeTracker.Clear();return false;}
    }
    public async Task<CampusReservationPage> CatalogueAsync(int student,string kind,CancellationToken ct)=>new(kind,
        await db.CampusOfferings.AsNoTracking().Where(x=>x.Kind==kind&&x.IsOpen).OrderBy(x=>x.Title).Take(200).ToListAsync(ct),
        await db.CampusReservations.AsNoTracking().Include(x=>x.Offering).Where(x=>x.StudentId==student&&x.Offering!.Kind==kind).OrderByDescending(x=>x.CreatedAt).Take(100).ToListAsync(ct));
    public async Task<bool> AddOfferingAsync(string kind,string? title,string? description,decimal price,int capacity,CancellationToken ct)
    {
        title=title?.Trim();description=description?.Trim()??"";
        if(!ValidKind(kind)||string.IsNullOrWhiteSpace(title)||title.Length>160||description.Length>300||capacity<1||capacity>10000||price<0||price>1000000||decimal.Round(price,2)!=price||(kind!="STORE"&&price!=0))return false;
        db.CampusOfferings.Add(new CampusOffering{Kind=kind,Title=title,Description=description,UnitPrice=price,Remaining=capacity,IsOpen=true});
        return await Save(ct);
    }
    public async Task<bool> CloseOfferingAsync(int id,CancellationToken ct)
    {
        var item=await db.CampusOfferings.FindAsync(new object[]{id},ct);if(item==null)return false;item.IsOpen=false;return await Save(ct);
    }
    public async Task<bool> ReserveAsync(int student,string kind,int id,CancellationToken ct)
    {
        if(!ValidKind(kind)||!await ActiveStudent(student,ct))return false;
        var item=await db.CampusOfferings.SingleOrDefaultAsync(x=>x.Id==id&&x.Kind==kind&&x.IsOpen,ct);
        if(item==null||item.Remaining<=0||await db.CampusReservations.AnyAsync(x=>x.OfferingId==id&&x.StudentId==student,ct))return false;
        item.Remaining--;
        db.CampusReservations.Add(new CampusReservation{OfferingId=id,StudentId=student,Amount=item.UnitPrice});
        return await Save(ct);
    }
    public async Task<bool> ReviewReservationAsync(int actor,int id,bool approve,CancellationToken ct)
    {
        var row=await db.CampusReservations.Include(x=>x.Offering).SingleOrDefaultAsync(x=>x.Id==id&&x.Status=="PENDING",ct);
        if(row==null)return false;
        row.Status=approve?"APPROVED":"REJECTED";row.ReviewedById=actor;row.ReviewedAt=DateTime.UtcNow;
        if(!approve)row.Offering!.Remaining++;
        return await Save(ct);
    }
    public Task<List<MedicalRequest>> MedicalMineAsync(int student,CancellationToken ct)=>db.MedicalRequests.AsNoTracking().Where(x=>x.StudentId==student).OrderByDescending(x=>x.CreatedAt).Take(100).ToListAsync(ct);
    public async Task<bool> MedicalAsync(int student,DateOnly date,string? slot,CancellationToken ct)
    {
        if(date<Today||date>Today.AddDays(30)||slot is not ("MORNING" or "AFTERNOON")||!await ActiveStudent(student,ct))return false;
        if(await db.MedicalRequests.AnyAsync(x=>x.StudentId==student&&x.PreferredDate==date&&x.Slot==slot,ct))return false;
        db.MedicalRequests.Add(new MedicalRequest{StudentId=student,PreferredDate=date,Slot=slot});return await Save(ct);
    }
    public Task<List<MedicalRequest>> MedicalQueueAsync(CancellationToken ct)=>db.MedicalRequests.AsNoTracking().Where(x=>x.Status=="PENDING").OrderBy(x=>x.PreferredDate).Take(200).ToListAsync(ct);
    public async Task<bool> ReviewMedicalAsync(int actor,int id,bool approve,CancellationToken ct)
    {
        var row=await db.MedicalRequests.SingleOrDefaultAsync(x=>x.Id==id&&x.Status=="PENDING",ct);if(row==null||approve&&row.PreferredDate<Today)return false;
        row.Status=approve?"APPROVED":"REJECTED";row.ReviewedById=actor;row.ReviewedAt=DateTime.UtcNow;return await Save(ct);
    }
    public async Task<LostFoundPage> LostAsync(int student,CancellationToken ct)=>new(
        await db.LostFoundReports.AsNoTracking().Where(x=>x.Status=="OPEN"||x.StudentId==student).OrderByDescending(x=>x.CreatedAt).Take(100).ToListAsync(ct),
        await db.LostFoundClaims.AsNoTracking().Include(x=>x.Report).Where(x=>x.StudentId==student).OrderByDescending(x=>x.CreatedAt).Take(100).ToListAsync(ct));
    public async Task<bool> ReportAsync(int student,string? kind,string? title,string? location,CancellationToken ct)
    {
        title=title?.Trim();location=location?.Trim();
        if(kind is not ("LOST" or "FOUND")||string.IsNullOrWhiteSpace(title)||title.Length>120||string.IsNullOrWhiteSpace(location)||location.Length>100||!await ActiveStudent(student,ct))return false;
        db.LostFoundReports.Add(new LostFoundReport{StudentId=student,Kind=kind,Title=title,Location=location});return await Save(ct);
    }
    public async Task<bool> ModerateReportAsync(int id,bool approve,CancellationToken ct)
    {
        var row=await db.LostFoundReports.SingleOrDefaultAsync(x=>x.Id==id&&x.Status=="PENDING",ct);if(row==null)return false;
        row.Status=approve?"OPEN":"REJECTED";return await Save(ct);
    }
    public async Task<bool> ClaimAsync(int student,int report,string? evidence,CancellationToken ct)
    {
        evidence=evidence?.Trim();
        if(string.IsNullOrWhiteSpace(evidence)||evidence.Length>300||!await ActiveStudent(student,ct))return false;
        var item=await db.LostFoundReports.SingleOrDefaultAsync(x=>x.Id==report&&x.Status=="OPEN"&&x.Kind=="FOUND"&&x.StudentId!=student,ct);
        if(item==null||await db.LostFoundClaims.AnyAsync(x=>x.ReportId==report&&x.StudentId==student,ct))return false;
        item.Revision++;
        db.LostFoundClaims.Add(new LostFoundClaim{StudentId=student,ReportId=report,Evidence=evidence});return await Save(ct);
    }
    public async Task<bool> ReviewClaimAsync(int actor,int id,bool approve,CancellationToken ct)
    {
        var row=await db.LostFoundClaims.Include(x=>x.Report).SingleOrDefaultAsync(x=>x.Id==id&&x.Status=="PENDING",ct);if(row==null||row.Report!.Status!="OPEN")return false;
        row.Status=approve?"APPROVED":"REJECTED";row.ReviewedById=actor;
        if(approve){row.Report.Status="CLOSED";row.Report.Revision++;var others=await db.LostFoundClaims.Where(x=>x.ReportId==row.ReportId&&x.Id!=id&&x.Status=="PENDING").ToListAsync(ct);foreach(var other in others){other.Status="REJECTED";other.ReviewedById=actor;}}
        return await Save(ct);
    }
    public Task<List<LibraryRequest>> LibraryMineAsync(int student,CancellationToken ct)=>db.LibraryRequests.AsNoTracking().Include(x=>x.Book).Where(x=>x.StudentId==student).OrderByDescending(x=>x.CreatedAt).Take(100).ToListAsync(ct);
    public async Task<bool> LibraryAsync(int student,int bookId,CancellationToken ct)
    {
        if(!await ActiveStudent(student,ct))return false;
        var book=await db.LibraryBooks.FindAsync(new object[]{bookId},ct);if(book==null||book.AvailableCopies<=0)return false;
        if(await db.LibraryRequests.AnyAsync(x=>x.StudentId==student&&x.BookId==bookId&&(x.Status=="PENDING"||x.Status=="ISSUED"),ct))return false;
        book.AvailableCopies--;
        db.LibraryRequests.Add(new LibraryRequest{StudentId=student,BookId=bookId});
        return await Save(ct);
    }
    public async Task<bool> ReviewLibraryAsync(int actor,int id,string action,DateOnly? due,CancellationToken ct)
    {
        var row=await db.LibraryRequests.Include(x=>x.Book).SingleOrDefaultAsync(x=>x.Id==id,ct);if(row==null)return false;
        if(action=="ISSUE"&&row.Status=="PENDING"&&due.HasValue&&due.Value>=Today&&due.Value<=Today.AddDays(180)){row.Status="ISSUED";row.DueDate=due;}
        else if((action=="REJECT"&&row.Status=="PENDING")||(action=="RETURN"&&row.Status=="ISSUED"))
        {if(row.Book!.AvailableCopies>=row.Book.TotalCopies)return false;row.Book.AvailableCopies++;row.Status=action=="RETURN"?"RETURNED":"REJECTED";}
        else return false;
        row.ReviewedById=actor;return await Save(ct);
    }
    public async Task<bool> CancelLibraryAsync(int student,int id,CancellationToken ct)
    {
        var row=await db.LibraryRequests.Include(x=>x.Book).SingleOrDefaultAsync(x=>x.Id==id&&x.StudentId==student&&x.Status=="PENDING",ct);
        if(row?.Book==null||row.Book.AvailableCopies>=row.Book.TotalCopies)return false;
        row.Book.AvailableCopies++;
        row.Status="CANCELLED";
        return await Save(ct);
    }
    public async Task<bool> RenewLibraryAsync(int student,int id,CancellationToken ct)
    {
        var row=await db.LibraryRequests.SingleOrDefaultAsync(x=>x.Id==id&&x.StudentId==student&&x.Status=="ISSUED",ct);
        if(row?.DueDate is not DateOnly due||due<Today||due.AddDays(7)>Today.AddDays(28))return false;
        row.DueDate=due.AddDays(7);
        return await Save(ct);
    }
    public async Task<CampusAdminPage> AdminAsync(CancellationToken ct)=>new(
        await db.CampusOfferings.AsNoTracking().OrderByDescending(x=>x.Id).Take(200).ToListAsync(ct),
        await db.CampusReservations.AsNoTracking().Include(x=>x.Offering).Where(x=>x.Status=="PENDING").OrderBy(x=>x.CreatedAt).Take(200).ToListAsync(ct),
        await db.LostFoundReports.AsNoTracking().Where(x=>x.Status=="PENDING").OrderBy(x=>x.CreatedAt).Take(200).ToListAsync(ct),
        await db.LostFoundClaims.AsNoTracking().Include(x=>x.Report).Where(x=>x.Status=="PENDING"&&x.Report!.Status=="OPEN").OrderBy(x=>x.CreatedAt).Take(200).ToListAsync(ct),
        await db.LibraryRequests.AsNoTracking().Include(x=>x.Book).Where(x=>x.Status=="PENDING"||x.Status=="ISSUED").OrderBy(x=>x.CreatedAt).Take(200).ToListAsync(ct));
}
