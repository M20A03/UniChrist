using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;
namespace UniChristBackend.Controllers;
[Authorize,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class StaffDeskController(UniChristDbContext db,ICafeteriaService cafeteria,IParkingService parking):Controller
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    [HttpGet("/vendor/orders"),Authorize(Roles="VENDOR,ADMIN")]
    public async Task<IActionResult> Orders(CancellationToken ct)
    {
        var admin=User.IsInRole("ADMIN");
        var orders = await db.CafeteriaOrders.AsNoTracking().Include(x=>x.Vendor).Include(x=>x.OrderItems).ThenInclude(x=>x.Item).Where(x=>admin||db.VendorAssignments.Any(a=>a.UserId==Actor&&a.VendorId==x.VendorId)).OrderByDescending(x=>x.OrderTimestamp).Take(100).ToListAsync(ct);
        if (Request.Query["fragment"] == "rows") return PartialView("_VendorQueue",orders);
        return View(orders);
    }
    [HttpPost("/vendor/orders"),Authorize(Roles="VENDOR,ADMIN"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Order(int id,string status){var ok=await cafeteria.UpdateOrderStatusAsync(id,status,User.IsInRole("ADMIN")?null:Actor);TempData[ok?"Success":"Error"]=ok?"Order updated.":"Order unavailable or transition refused.";return RedirectToAction(nameof(Orders));}
    [HttpGet("/security/parking"),Authorize(Roles="SECURITY_STAFF,ADMIN")]
    public async Task<IActionResult> Parking(){ViewBag.Logs=await parking.GetRecentLogsAsync(25);return View(await parking.GetSlotsAsync());}
    [HttpPost("/security/parking"),Authorize(Roles="SECURITY_STAFF,ADMIN"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Parking(int slotId,bool occupied,string? registration){var result=await parking.ToggleSlotAsync(new ToggleParkingSlotDto{SlotId=slotId,IsOccupied=occupied,VehicleRegNumber=registration,UserId=Actor});TempData[result.Success?"Success":"Error"]=result.Message;return RedirectToAction(nameof(Parking));}
}
