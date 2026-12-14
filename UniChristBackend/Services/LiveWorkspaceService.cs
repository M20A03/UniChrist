using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;
public sealed class LiveWorkspaceService(UniChristDbContext db)
{
    public async Task<LiveWorkspace> ReadAsync(int actor,string role,long before,CancellationToken ct)
    {
        var mine=db.ProjectNotifications.AsNoTracking().Where(x=>x.UserId==actor);
        var unread=await mine.CountAsync(x=>x.ReadAt==null,ct);
        if(before>0)mine=mine.Where(x=>x.Id<before);
        var rows=await mine.OrderByDescending(x=>x.Id).Take(50).Select(x=>new NotificationRow(x.Id,x.Kind,x.Message,x.Path,x.CreatedAt,x.ReadAt)).ToListAsync(ct);
        var metrics=new List<LiveMetric>();
        if(role=="STUDENT")
        {
            metrics.Add(new("Leave requests awaiting review",await db.LeaveRequests.CountAsync(x=>x.StudentId==actor&&x.Status=="PENDING",ct),"/student/forms"));
            metrics.Add(new("Orders ready for pickup",await db.CafeteriaOrders.CountAsync(x=>x.UserId==actor&&(x.OrderStatus=="READY"||x.OrderStatus=="READY_FOR_PICKUP"),ct),"/student/cafeteria"));
            metrics.Add(new("Open grievances",await db.Grievances.CountAsync(x=>x.StudentId==actor&&x.Status!="RESOLVED"&&x.Status!="CLOSED"&&x.Status!="REJECTED",ct),"/student/grievance"));
            metrics.Add(new("Print quotes awaiting acceptance",await db.PrintJobs.CountAsync(x=>x.StudentId==actor&&x.Status=="QUOTED",ct),"/student/printing"));
            var soon=DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330)).AddDays(3);
            metrics.Add(new("Books due within 3 days or overdue",await db.LibraryRequests.CountAsync(x=>x.StudentId==actor&&x.Status=="ISSUED"&&x.DueDate<=soon,ct),"/student/library"));
            metrics.Add(new("Available parking slots",await db.ParkingSlots.CountAsync(x=>!x.IsOccupied,ct),"/student/parking"));
            var now=DateTime.UtcNow;
            metrics.Add(new("Upcoming parking reservations",await db.ParkingReservations.CountAsync(x=>x.StudentId==actor&&x.Active==1&&x.StartUtc>now,ct),"/student/parking/reservations"));
        }
        else if(role is "FACULTY" or "HOD" or "ADMIN")
        {
            var admin=role=="ADMIN";
            var students=db.Students.Where(s=>admin||db.Faculties.Any(f=>f.FacultyId==actor&&f.DeptId==s.DeptId)).Select(s=>s.StudentId);
            metrics.Add(new("Leave requests awaiting review",await db.LeaveRequests.CountAsync(x=>students.Contains(x.StudentId)&&x.Status=="PENDING",ct),role=="HOD"?"/hod/analytics":"/faculty/requests"));
            metrics.Add(new("Open grievances",await db.Grievances.CountAsync(x=>students.Contains(x.StudentId)&&x.Status!="RESOLVED"&&x.Status!="CLOSED"&&x.Status!="REJECTED",ct),admin?"/admin/approvals":role=="HOD"?"/hod/approvals":"/faculty/grievances"));
            if(admin)
            {
                metrics.Add(new("Campus reservations awaiting review",await db.CampusReservations.CountAsync(x=>x.Status=="PENDING",ct),"/admin/campus-workflows"));
                metrics.Add(new("Lost and found reports awaiting moderation",await db.LostFoundReports.CountAsync(x=>x.Status=="PENDING",ct),"/admin/campus-workflows"));
                metrics.Add(new("Library reservations awaiting issue",await db.LibraryRequests.CountAsync(x=>x.Status=="PENDING",ct),"/admin/campus-workflows"));
            }
        }
        else if(role=="VENDOR")
        {
            metrics.Add(new("Orders awaiting preparation",await db.CafeteriaOrders.CountAsync(x=>x.OrderStatus=="PLACED"&&db.VendorAssignments.Any(a=>a.UserId==actor&&a.VendorId==x.VendorId),ct),"/vendor/orders"));
            metrics.Add(new("Orders preparing",await db.CafeteriaOrders.CountAsync(x=>x.OrderStatus=="PREPARING"&&db.VendorAssignments.Any(a=>a.UserId==actor&&a.VendorId==x.VendorId),ct),"/vendor/orders"));
        }
        else if(role=="MEDICAL_STAFF")
            metrics.Add(new("Appointment requests awaiting review",await db.MedicalRequests.CountAsync(x=>x.Status=="PENDING",ct),"/medical/requests"));
        else if(role=="PRINT_STAFF")
        {
            var cutoff=DateTime.UtcNow.AddDays(-7);
            metrics.Add(new("Print requests awaiting quote",await db.PrintJobs.CountAsync(x=>x.Status=="PENDING"&&x.CreatedAt>=cutoff,ct),"/printing/desk"));
            metrics.Add(new("Accepted print quotes",await db.PrintJobs.CountAsync(x=>x.Status=="APPROVED"&&x.CreatedAt>=cutoff,ct),"/printing/desk"));
        }
        else if(role=="SECURITY_STAFF")
        {
            metrics.Add(new("Available parking slots",await db.ParkingSlots.CountAsync(x=>!x.IsOccupied,ct),"/security/parking"));
            metrics.Add(new("Occupied parking slots",await db.ParkingSlots.CountAsync(x=>x.IsOccupied,ct),"/security/parking"));
        }
        return new(unread,rows,metrics,DateTime.UtcNow);
    }
    public async Task<bool> MarkReadAsync(int actor,long id,CancellationToken ct)
    {
        var now=DateTime.UtcNow;
        return await db.ProjectNotifications.Where(x=>x.UserId==actor&&x.Id==id).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.ReadAt,x=>x.ReadAt??now),ct)>0;
    }
    public Task<int> MarkThroughAsync(int actor,long through,CancellationToken ct)
    {
        var now=DateTime.UtcNow;
        return db.ProjectNotifications.Where(x=>x.UserId==actor&&x.Id<=through&&x.ReadAt==null).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.ReadAt,now),ct);
    }
}
