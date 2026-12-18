using System.Data;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;

public sealed class ProjectDocumentService(UniChristDbContext db,IConfiguration config)
{
    public const int MaxBytes=2*1024*1024;
    public bool PrintingEnabled=>config.GetValue<bool>("Printing:Enabled");
    private static DateTime Cutoff=>DateTime.UtcNow.AddDays(-7);
    public Task<List<PrintJob>> MineAsync(int student,CancellationToken ct)=>db.PrintJobs.AsNoTracking().Where(x=>x.StudentId==student).OrderByDescending(x=>x.CreatedAt).Take(100).ToListAsync(ct);
    public Task<List<PrintJob>> QueueAsync(CancellationToken ct)=>db.PrintJobs.AsNoTracking().Where(x=>(x.Status=="PENDING"||x.Status=="QUOTED"||x.Status=="APPROVED")&&x.CreatedAt>=Cutoff).OrderBy(x=>x.CreatedAt).Take(200).ToListAsync(ct);
    private async Task PurgeAsync(CancellationToken ct)
    {
        var cutoff=Cutoff;
        var expired=await db.PrintJobs.Where(x=>x.CreatedAt<cutoff&&(x.Status=="PENDING"||x.Status=="QUOTED"||x.Status=="APPROVED")).ToListAsync(ct);
        foreach(var row in expired)row.Status="EXPIRED";
        await db.PrintDocuments.Where(x=>x.Job!.CreatedAt<cutoff).ExecuteDeleteAsync(ct);
        await db.SaveChangesAsync(ct);
    }
    public async Task<bool> SubmitAsync(int student,IFormFile? file,int pages,int copies,string mode,string binding,CancellationToken ct)
    {
        if(!PrintingEnabled||file==null||file.Length<12||file.Length>MaxBytes||pages<1||pages>200||copies<1||copies>10||mode is not ("BW_SINGLE" or "BW_DOUBLE" or "COLOUR")||binding is not ("NONE" or "STAPLE" or "SPIRAL")||!await db.Students.AnyAsync(x=>x.StudentId==student&&x.User!.IsActive,ct))return false;
        await using var input=file.OpenReadStream();using var buffer=new MemoryStream();
        var chunk=new byte[8192];int read;
        while((read=await input.ReadAsync(chunk.AsMemory(),ct))>0){if(buffer.Length+read>MaxBytes)return false;await buffer.WriteAsync(chunk.AsMemory(0,read),ct);}
        var bytes=buffer.ToArray();
        // Basic format screening only. Do not parse, execute or automatically print uploaded content.
        if(!bytes.AsSpan().StartsWith("%PDF-"u8)||!System.Text.Encoding.ASCII.GetString(bytes,Math.Max(0,bytes.Length-1024),Math.Min(bytes.Length,1024)).Contains("%%EOF",StringComparison.Ordinal))return false;
        return await MySqlWriteConflict.RetryAsync(db,async ()=>{
            await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
            await PurgeAsync(ct);
            if((await db.PrintDocuments.SumAsync(x=>(long?)x.ByteCount,ct)??0L)+bytes.Length>16L*1024*1024||await db.PrintJobs.CountAsync(x=>x.StudentId==student&&(x.Status=="PENDING"||x.Status=="QUOTED"||x.Status=="APPROVED"),ct)>=2)return false;
            var existing=await db.PrintDocuments.AsNoTracking().Where(x=>x.Job!.StudentId==student&&x.Job.RequestedPages==pages&&x.Job.Copies==copies&&x.Job.Mode==mode&&x.Job.Binding==binding&&(x.Job.Status=="PENDING"||x.Job.Status=="QUOTED"||x.Job.Status=="APPROVED")).Select(x=>x.Content).ToListAsync(ct);
            if(existing.Any(x=>x.AsSpan().SequenceEqual(bytes)))return false;
            var job=new PrintJob{StudentId=student,RequestedPages=pages,Copies=copies,Mode=mode,Binding=binding};
            db.PrintDocuments.Add(new PrintDocument{Job=job,Content=bytes,ByteCount=bytes.Length});await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return true;
        },false,ct);
    }
    public Task<byte[]?> DownloadAsync(int actor,bool staff,int id,CancellationToken ct)=>db.PrintDocuments.AsNoTracking().Where(x=>x.JobId==id&&x.Job!.CreatedAt>=Cutoff&&(staff||x.Job.StudentId==actor)).Select(x=>x.Content).SingleOrDefaultAsync(ct);
    public async Task<bool> ReviewAsync(int actor,int id,string action,int? verifiedPages,decimal? quote,bool staff,CancellationToken ct)
    {
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        try{
            var row=await db.PrintJobs.SingleOrDefaultAsync(x=>x.Id==id&&(staff||x.StudentId==actor),ct);
            if(row==null||row.CreatedAt<Cutoff)return false;
            if(staff&&action=="QUOTE"&&row.Status=="PENDING"&&verifiedPages is >=1 and <=200&&quote is >=0 and <=100000&&decimal.Round(quote.Value,2)==quote.Value){row.Status="QUOTED";row.VerifiedPages=verifiedPages;row.Quote=quote;row.ReviewedById=actor;}
            else if(!staff&&action=="ACCEPT"&&row.Status=="QUOTED"){row.Status="APPROVED";}
            else if(staff&&action=="COMPLETE"&&row.Status=="APPROVED"){row.Status="COMPLETED";row.ReviewedById=actor;}
            else if(action=="CANCEL"&&(row.Status=="PENDING"||row.Status=="QUOTED"||row.Status=="APPROVED")){row.Status="CANCELLED";}
            else return false;
            if(row.Status is "COMPLETED" or "CANCELLED"){var doc=await db.PrintDocuments.FindAsync(new object[]{id},ct);if(doc!=null)db.PrintDocuments.Remove(doc);}
            await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return true;
        }catch(DbUpdateException){await tx.RollbackAsync(ct);db.ChangeTracker.Clear();return false;}
    }
    public async Task CleanupAsync(CancellationToken ct){await using var tx=await db.Database.BeginTransactionAsync(ct);await PurgeAsync(ct);await tx.CommitAsync(ct);}
    public async Task<List<AcademicResourceLink>> ResourcesAsync(int student,CancellationToken ct)=>await db.AcademicResources.AsNoTracking().Include(x=>x.Schedule).ThenInclude(t=>t!.Faculty).ThenInclude(f=>f!.User).Where(x=>x.IsPublished&&x.Schedule!.Faculty!.User!.IsActive&&db.Students.Any(s=>s.StudentId==student&&s.User!.IsActive&&s.ClassSection==x.Schedule!.ClassSection&&s.DeptId==x.Schedule.Faculty!.DeptId)).OrderByDescending(x=>x.CreatedAt).Take(200).ToListAsync(ct);
    public async Task<string?> AvailableResourceAsync(int student, int id, CancellationToken ct)
    {
        var url = await db.AcademicResources.AsNoTracking()
            .Where(x => x.Id == id && x.IsPublished && x.Schedule!.Faculty!.User!.IsActive &&
                db.Students.Any(s => s.StudentId == student && s.User!.IsActive &&
                   s.ClassSection == x.Schedule.ClassSection && s.DeptId == x.Schedule.Faculty.DeptId))
            .Select(x => x.Url).SingleOrDefaultAsync(ct);
        if (!Uri.TryCreate(url, UriKind.Absolute, out var destination) || destination.Scheme != Uri.UriSchemeHttps ||
            !destination.IsDefaultPort || !string.IsNullOrEmpty(destination.UserInfo)) return null;
        return destination.Host.Equals("christuniversity.in", StringComparison.OrdinalIgnoreCase) ||
               destination.Host.EndsWith(".christuniversity.in", StringComparison.OrdinalIgnoreCase) ? destination.AbsoluteUri : null;
    }
    public async Task<ResourceWorkspace> FacultyResourcesAsync(int actor,CancellationToken ct)=>new(await db.FacultyTimetables.AsNoTracking().Where(x=>x.FacultyId==actor).ToListAsync(ct),await db.AcademicResources.AsNoTracking().Include(x=>x.Schedule).Where(x=>x.Schedule!.FacultyId==actor).OrderByDescending(x=>x.Id).Take(200).ToListAsync(ct));
    public async Task<bool> PublishAsync(int actor,int scheduleId,string? title,string? kind,string? url,CancellationToken ct)
    {
        title=title?.Trim();url=url?.Trim();
        if(string.IsNullOrWhiteSpace(title)||title.Length>160||kind is not ("NOTES" or "PYQ" or "SYLLABUS" or "MANUAL")||string.IsNullOrWhiteSpace(url)||url.Length>500||!Uri.TryCreate(url,UriKind.Absolute,out var uri)||uri.Scheme!="https"||!string.IsNullOrEmpty(uri.UserInfo)||!uri.IsDefaultPort||!(uri.Host.Equals("christuniversity.in",StringComparison.OrdinalIgnoreCase)||uri.Host.EndsWith(".christuniversity.in",StringComparison.OrdinalIgnoreCase))||!await db.FacultyTimetables.AnyAsync(x=>x.ScheduleId==scheduleId&&x.FacultyId==actor&&x.Faculty!.User!.IsActive,ct))return false;
        db.AcademicResources.Add(new AcademicResourceLink{ScheduleId=scheduleId,Title=title,Kind=kind,Url=uri.AbsoluteUri});return await Save(ct);
    }
    public async Task<bool> WithdrawAsync(int actor,int id,CancellationToken ct){var row=await db.AcademicResources.SingleOrDefaultAsync(x=>x.Id==id&&x.Schedule!.FacultyId==actor,ct);if(row==null)return false;row.IsPublished=false;return await Save(ct);}
    private async Task<bool> Save(CancellationToken ct){try{await db.SaveChangesAsync(ct);return true;}catch(DbUpdateException){db.ChangeTracker.Clear();return false;}}
}
