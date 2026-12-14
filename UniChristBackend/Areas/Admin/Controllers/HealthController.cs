using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
namespace UniChristBackend.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="ADMIN"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class HealthController(UniChristDbContext db,ILogger<HealthController> log):Controller
{
    [HttpGet("/admin/database-health")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        ViewBag.CheckedAt=DateTime.UtcNow;
        ViewBag.Provider=db.Database.ProviderName??"Unknown";
        var counts=new Dictionary<string,int>();
        try{
            await Phase2Schema.CheckAsync(db,ct);
            counts["Users"]=await db.Users.CountAsync(ct);
            counts["Students"]=await db.Students.CountAsync(ct);
            counts["Faculty"]=await db.Faculties.CountAsync(ct);
            counts["Leave requests"]=await db.LeaveRequests.CountAsync(ct);
            counts["Food orders"]=await db.CafeteriaOrders.CountAsync(ct);
            counts["Parking reservations"]=await db.ParkingReservations.CountAsync(ct);
            counts["Print jobs"]=await db.PrintJobs.CountAsync(ct);
            ViewBag.Ready=true;
        }catch(Exception ex) when(!ct.IsCancellationRequested){
            log.LogWarning("Admin health probe failed: {Type}",ex.GetType().Name);
            ViewBag.Ready=false;counts.Clear();
        }
        return View(counts);
    }
}
