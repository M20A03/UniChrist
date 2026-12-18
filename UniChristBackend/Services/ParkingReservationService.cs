using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;
public sealed class ParkingReservationService(UniChristDbContext db)
{
    // Academic prototype: fixed one-hour intervals in India local time, not a real gate authorization.
    public static DateTime Start(DateOnly day,int hour) => DateTime.SpecifyKind(day.ToDateTime(new TimeOnly(hour,0)).AddMinutes(-330),DateTimeKind.Utc);
    // The suggested hour can cross midnight. The history and booking limits
    // must still use today's campus date, even during the last hour of a day.
    public static (DateOnly Day, int Hour)? PageInterval(DateOnly? day, int? hour, DateTime utcNow)
    {
        var local = utcNow.AddMinutes(330);
        var today = DateOnly.FromDateTime(local);
        var suggested = local.AddHours(1);
        var selectedDay = day ?? DateOnly.FromDateTime(suggested);
        var selectedHour = hour ?? suggested.Hour;
        if (selectedHour is < 0 or > 23 || selectedDay < today.AddDays(-1) || selectedDay > today.AddDays(30))
            return null;
        return (selectedDay, selectedHour);
    }

    public static bool Valid(DateOnly day,int hour,DateTime now) =>
        hour>=0 && hour<=23 && day>=DateOnly.FromDateTime(now.AddMinutes(330)) &&
        day<=DateOnly.FromDateTime(now.AddMinutes(330)).AddDays(30) && Start(day,hour)>now;
    public async Task<ParkingReservationPage> PageAsync(int actor,DateOnly day,int hour,bool staff,CancellationToken ct)
    {
        var start=Start(day,hour);
        var slots=!Valid(day,hour,DateTime.UtcNow)?new List<ParkingSlot>():await db.ParkingSlots.AsNoTracking().Include(x=>x.Block)
            .Where(x=>!db.ParkingReservations.Any(r=>r.SlotId==x.SlotId&&r.StartUtc==start&&r.Active==1))
            .OrderBy(x=>x.SlotCode).Take(300).ToListAsync(ct);
        var history=db.ParkingReservations.AsNoTracking().Include(x=>x.Slot).AsQueryable();
        if(!staff)history=history.Where(x=>x.StudentId==actor);
        return new(day,hour,slots,await history.OrderByDescending(x=>x.StartUtc).ThenByDescending(x=>x.Id).Take(100).ToListAsync(ct),staff);
    }
    public async Task<(bool Success,string Message)> BookAsync(int actor,int slotId,DateOnly day,int hour,string? registration,string? type,CancellationToken ct=default)
    {
        var now=DateTime.UtcNow;
        var vehicle=(registration??"").Trim().ToUpperInvariant().Replace(" ","").Replace("-","");
        if(!Valid(day,hour,now)||vehicle.Length<4||vehicle.Length>30||!vehicle.All(char.IsAsciiLetterOrDigit)||type is not ("TWO_WHEELER" or "FOUR_WHEELER"))
            return(false,"Enter a valid vehicle and future one-hour interval within 30 days.");
        if(!await db.Students.AnyAsync(x=>x.StudentId==actor&&x.User!.IsActive&&x.User.Role!.RoleName=="STUDENT",ct))
            return(false,"An active student project account is required.");
        if(!await db.ParkingSlots.AnyAsync(x=>x.SlotId==slotId&&x.VehicleType==type,ct))
            return(false,"Select a slot matching the vehicle type.");
        var start=Start(day,hour);
        var row=new ParkingReservation{StudentId=actor,SlotId=slotId,VehicleRegistration=vehicle,StartUtc=start};
        db.ParkingReservations.Add(row);
        try{await db.SaveChangesAsync(ct);return(true,$"Project parking reservation #{row.Id} confirmed.");}
        catch(DbUpdateException){db.ChangeTracker.Clear();return(false,"Slot, vehicle or account already reserved for that hour, or the database is unavailable. Refresh and check your history.");}
    }
    public async Task<bool> CancelAsync(int actor,long id,bool staff=false,CancellationToken ct=default)
    {
        var now=DateTime.UtcNow;
        var row=await db.ParkingReservations.SingleOrDefaultAsync(x=>x.Id==id&&(staff||x.StudentId==actor)&&x.Active==1&&x.StartUtc>now,ct);
        if(row==null)return false;
        row.Active=null;row.CancelledAt=now;
        try{await db.SaveChangesAsync(ct);return true;}
        catch(DbUpdateException){db.ChangeTracker.Clear();return false;}
    }
}
