using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="ADMIN"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class SetupController(UniChristDbContext db):Controller
{
    private static bool Text(string? s,int length)=>!string.IsNullOrWhiteSpace(s)&&s.Trim().Length<=length;
    private IActionResult Result(bool ok){TempData[ok?"Success":"Error"]=ok?"Project configuration saved.":"Invalid or duplicate configuration.";return RedirectToAction(nameof(Index));}
    private async Task<IActionResult> Save(CancellationToken ct){try{await db.SaveChangesAsync(ct);return Result(true);}catch(DbUpdateException){db.ChangeTracker.Clear();return Result(false);}}
    [HttpGet("/admin/setup")]
    public async Task<IActionResult> Index(CancellationToken ct)=>View(new ProjectSetupPage(
        await db.Departments.AsNoTracking().OrderBy(x=>x.DeptName).Take(200).ToListAsync(ct),
        await db.CampusBlocks.AsNoTracking().OrderBy(x=>x.BlockCode).Take(100).ToListAsync(ct),
        await db.CampusRooms.AsNoTracking().Include(x=>x.Block).OrderBy(x=>x.RoomNumber).Take(500).ToListAsync(ct),
        await db.Faculties.AsNoTracking().Include(x=>x.User).Where(x=>x.User!.IsActive).Take(200).ToListAsync(ct),
        await db.CafeteriaVendors.AsNoTracking().Take(200).ToListAsync(ct),
        await db.Users.AsNoTracking().Where(x=>x.IsActive&&x.Role!.RoleName=="VENDOR").Take(200).ToListAsync(ct),
        await db.VendorAssignments.AsNoTracking().Include(x=>x.User).Include(x=>x.Vendor).Take(200).ToListAsync(ct)));
    [HttpPost("/admin/setup/department"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Department(string school,string department,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(school,100)||!Text(department,100))return Result(false);
        school=school.Trim();department=department.Trim();
        var parent=await db.Schools.FirstOrDefaultAsync(x=>x.SchoolName==school,ct)??new School{SchoolName=school};
        if(parent.SchoolId>0&&await db.Departments.AnyAsync(x=>x.SchoolId==parent.SchoolId&&x.DeptName==department,ct))return Result(false);
        db.Departments.Add(new Department{School=parent,DeptName=department});return await Save(ct);
    }
    [HttpPost("/admin/setup/department/update"),ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDepartment(int id,string? name,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(name,100))return Result(false);
        var dept=await db.Departments.FindAsync(new object[]{id},ct);
        if(dept==null||await db.Departments.AnyAsync(x=>x.DeptId!=id&&x.SchoolId==dept.SchoolId&&x.DeptName==name!.Trim(),ct))return Result(false);
        dept.DeptName=name!.Trim();return await Save(ct);
    }
    [HttpPost("/admin/setup/block"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Block(string code,string name,int floors,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(code,20)||!Text(name,100)||floors<1||floors>30||await db.CampusBlocks.AnyAsync(x=>x.BlockCode==code.Trim(),ct))return Result(false);
        db.CampusBlocks.Add(new CampusBlock{BlockCode=code.Trim(),BlockName=name.Trim(),TotalFloors=floors});return await Save(ct);
    }
    [HttpPost("/admin/setup/room"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Room(int blockId,string number,int floor,string type,int capacity,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(number,30)||type is not ("CLASSROOM" or "LAB" or "CABIN" or "OTHER")||capacity<1||capacity>1000||floor<0||!await db.CampusBlocks.AnyAsync(x=>x.BlockId==blockId&&floor<=x.TotalFloors,ct))return Result(false);
        db.CampusRooms.Add(new CampusRoom{BlockId=blockId,RoomNumber=number.Trim(),FloorNumber=floor,RoomType=type,SeatingCapacity=capacity});return await Save(ct);
    }
    [HttpPost("/admin/setup/schedule"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Schedule(int facultyId,int roomId,string code,string title,string section,string day,int period,TimeSpan start,TimeSpan end,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(code,30)||!Text(title,120)||!Text(section,20)||day is not ("MONDAY" or "TUESDAY" or "WEDNESDAY" or "THURSDAY" or "FRIDAY" or "SATURDAY" or "SUNDAY")||period<1||period>20||start<TimeSpan.Zero||end>TimeSpan.FromDays(1)||start>=end||!await db.Faculties.AnyAsync(x=>x.FacultyId==facultyId&&x.User!.IsActive,ct)||!await db.CampusRooms.AnyAsync(x=>x.RoomId==roomId&&x.IsActive,ct))return Result(false);
        var dept=await db.Faculties.Where(x=>x.FacultyId==facultyId).Select(x=>x.DeptId).SingleAsync(ct);
        if(await db.FacultyTimetables.AnyAsync(x=>x.DayOfWeek==day&&x.StartTime<end&&x.EndTime>start&&(x.FacultyId==facultyId||x.RoomId==roomId||(x.ClassSection==section.Trim()&&x.Faculty!.DeptId==dept)),ct))return Result(false);
        db.FacultyTimetables.Add(new FacultyTimetable{FacultyId=facultyId,RoomId=roomId,CourseCode=code.Trim().ToUpperInvariant(),CourseName=title.Trim(),ClassSection=section.Trim(),DayOfWeek=day,PeriodNumber=period,StartTime=start,EndTime=end});return await Save(ct);
    }
    [HttpPost("/admin/setup/book"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(string isbn,string title,string author,string category,int copies,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(isbn,20)||!Text(title,200)||!Text(author,150)||!Text(category,100)||copies<1||copies>10000||await db.LibraryBooks.AnyAsync(x=>x.Isbn==isbn.Trim(),ct))return Result(false);
        var cat=await db.BookCategories.FirstOrDefaultAsync(x=>x.CategoryName==category.Trim(),ct)??new BookCategory{CategoryName=category.Trim()};
        db.LibraryBooks.Add(new LibraryBook{Isbn=isbn.Trim(),Title=title.Trim(),Author=author.Trim(),Category=cat,TotalCopies=copies,AvailableCopies=copies});return await Save(ct);
    }
    [HttpPost("/admin/setup/vendor"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Vendor(int blockId,string name,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(name,100)||!await db.CampusBlocks.AnyAsync(x=>x.BlockId==blockId,ct)||await db.CafeteriaVendors.AnyAsync(x=>x.BlockId==blockId&&x.VendorName==name.Trim(),ct))return Result(false);
        db.CafeteriaVendors.Add(new CafeteriaVendor{VendorName=name.Trim(),BlockId=blockId,IsOpen=true});return await Save(ct);
    }
    [HttpPost("/admin/setup/item"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Item(int vendorId,string name,string category,decimal price,int stock,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(name,100)||!Text(category,50)||price<0||price>10000||decimal.Round(price,2)!=price||stock<0||stock>10000||!await db.CafeteriaVendors.AnyAsync(x=>x.VendorId==vendorId,ct))return Result(false);
        db.CafeteriaItems.Add(new CafeteriaItem{VendorId=vendorId,ItemName=name.Trim(),Category=category.Trim(),Price=price,CurrentStockQty=stock,IsAvailable=stock>0});return await Save(ct);
    }
    [HttpPost("/admin/setup/parking"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Parking(int blockId,string code,string vehicleType,CancellationToken ct)
    {
        if(!ModelState.IsValid||!Text(code,20)||vehicleType is not ("TWO_WHEELER" or "FOUR_WHEELER")||!await db.CampusBlocks.AnyAsync(x=>x.BlockId==blockId,ct))return Result(false);
        db.ParkingSlots.Add(new ParkingSlot{BlockId=blockId,SlotCode=code.Trim(),VehicleType=vehicleType});return await Save(ct);
    }
    [HttpPost("/admin/setup/assign-vendor"),ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignVendor(int userId,int vendorId,CancellationToken ct)
    {
        if(!ModelState.IsValid||!await db.Users.AnyAsync(x=>x.UserId==userId&&x.IsActive&&x.Role!.RoleName=="VENDOR",ct)||!await db.CafeteriaVendors.AnyAsync(x=>x.VendorId==vendorId,ct))return Result(false);
        var row=await db.VendorAssignments.FindAsync(new object[]{userId},ct);if(row==null)db.VendorAssignments.Add(new VendorAssignment{UserId=userId,VendorId=vendorId});else row.VendorId=vendorId;
        return await Save(ct);
    }
}
