using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Services;
namespace UniChristBackend.Areas.Student.Controllers;
[Area("Student"),Authorize,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class ParkingReservationsController(ParkingReservationService parking):Controller
{
    private int Actor=>int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0;
    private bool Staff=>User.IsInRole("ADMIN")||User.IsInRole("SECURITY_STAFF");
    [HttpGet("/student/parking/reservations"),Authorize(Roles="STUDENT")]
    public Task<IActionResult> StudentIndex(DateOnly? day,int? hour,CancellationToken ct)=>Page(day,hour,ct);
    [HttpGet("/admin/parking/reservations"),Authorize(Roles="ADMIN,SECURITY_STAFF")]
    public Task<IActionResult> StaffIndex(DateOnly? day,int? hour,CancellationToken ct)=>Page(day,hour,ct);
    private async Task<IActionResult> Page(DateOnly? day,int? hour,CancellationToken ct)
    {
        var next=DateTime.UtcNow.AddMinutes(330).AddHours(1);
        var d=day??DateOnly.FromDateTime(next);var h=hour??next.Hour;
        if(!ModelState.IsValid||h<0||h>23||d<DateOnly.FromDateTime(next).AddDays(-1)||d>DateOnly.FromDateTime(next).AddDays(30))return BadRequest();
        return View("Index",await parking.PageAsync(Actor,d,h,Staff,ct));
    }
    [HttpPost("/student/parking/reservations"),Authorize(Roles="STUDENT"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int slotId,DateOnly day,int hour,string? registration,string? vehicleType,CancellationToken ct)
    {
        if(!ModelState.IsValid)return BadRequest();
        var result=await parking.BookAsync(Actor,slotId,day,hour,registration,vehicleType,ct);
        TempData[result.Success?"Success":"Error"]=result.Message;
        return LocalRedirect("/student/parking/reservations");
    }
    [HttpPost("/parking/reservations/cancel"),Authorize(Roles="STUDENT,ADMIN,SECURITY_STAFF"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(long id,CancellationToken ct)
    {
        var ok=ModelState.IsValid&&await parking.CancelAsync(Actor,id,Staff,ct);
        TempData[ok?"Success":"Error"]=ok?"Reservation cancelled.":"Reservation not found or no longer cancellable.";
        return LocalRedirect(Staff?"/admin/parking/reservations":"/student/parking/reservations");
    }
}
