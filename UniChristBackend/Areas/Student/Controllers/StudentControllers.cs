using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class DashboardController : Controller
    {
        private readonly UniChristDbContext _context;
        private readonly IFacultyLocationService _facultyService;
        private readonly IWebHostEnvironment _env;

        public DashboardController(UniChristDbContext context, IFacultyLocationService facultyService, IWebHostEnvironment env)
        {
            _context = context;
            _facultyService = facultyService;
            _env = env;
        }

        [HttpGet("/student/dashboard")]
        public async Task<IActionResult> Index()
        {
            var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
            try
            {
                ViewBag.FacultyCount = await _context.Faculties.CountAsync(f=>f.User!.IsActive && _context.Students.Any(s=>s.StudentId==userId && s.DeptId==f.DeptId));
                var attendance=await _context.AttendanceEntries.AsNoTracking().Where(x=>x.StudentId==userId).GroupBy(x=>x.StudentId).Select(g=>new { Total=g.Count(),Present=g.Count(x=>x.Present) }).SingleOrDefaultAsync();
                ViewBag.Attendance=attendance==null?"No records":(100m*attendance.Present/attendance.Total).ToString("F1")+"%";
                var today=DateTime.UtcNow.AddMinutes(330).DayOfWeek.ToString().ToUpperInvariant();
                ViewBag.TodayClasses=await _context.FacultyTimetables.AsNoTracking().Include(t=>t.Room).Include(t=>t.Faculty).ThenInclude(f=>f!.User).Where(t=>t.Faculty!.User!.IsActive && t.DayOfWeek==today && _context.Students.Any(s=>s.StudentId==userId && s.ClassSection==t.ClassSection && s.DeptId==t.Faculty!.DeptId)).OrderBy(t=>t.StartTime).ToListAsync();
                ViewBag.AvailableParking = await _context.ParkingSlots.CountAsync(s => !s.IsOccupied);
                ViewBag.TotalParking = await _context.ParkingSlots.CountAsync();
                ViewBag.OpenGrievances = await _context.Grievances.CountAsync(g => g.StudentId == userId && g.Status != "RESOLVED" && g.Status != "CLOSED" && g.Status != "REJECTED");
                ViewBag.RecentOrders = await _context.CafeteriaOrders
                    .Include(o => o.Vendor)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderTimestamp)
                    .Take(3)
                    .ToListAsync();
                ViewBag.LiveFaculty = await _facultyService.GetLiveFacultyLocationsAsync();
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.FacultyCount = 0;
                ViewBag.AvailableParking = 0;
                ViewBag.TotalParking = 0;
                ViewBag.OpenGrievances = 0;
                ViewBag.RecentOrders = new List<CafeteriaOrder>();
                ViewBag.LiveFaculty = new List<FacultyLiveLocationDto>();
            }
            return View();
        }
    }


    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class FormsController(LeaveRequestService leave) : Controller
    {
        [HttpGet("/student/forms")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) || id <= 0) return Unauthorized();
            return View(await leave.MineAsync(id, ct));
        }

        [Authorize(Roles = "STUDENT")]
        [HttpGet("/student/forms/status")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Status(CancellationToken ct)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) || id <= 0) return Unauthorized();
            var rows = await leave.MineAsync(id, ct);
            return Json(rows.Select(x => new {
                x.RequestId, x.Status, x.ReviewNote, x.FormType, x.Reason,
                Day = x.AbsenceDate.ToString("dd MMM yyyy")
            }));
        }

        [Authorize(Roles = "STUDENT")]
        [HttpPost("/student/forms")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(string? formType, DateOnly? absenceDate, string? reason, CancellationToken ct)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) || id <= 0) return Unauthorized();
            if (!ModelState.IsValid) { TempData["Error"] = "Enter a valid absence date."; return RedirectToAction(nameof(Index)); }
            var (ok, message) = await leave.SubmitAsync(id, formType, absenceDate, reason, ct);
            TempData[ok ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }
    }

    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class CampusController : Controller
    {
        private readonly UniChristDbContext _context;
        private readonly IFacultyLocationService _facultyService;
        private readonly ICafeteriaService _cafeteriaService;
        private readonly IGrievanceService _grievanceService;
        private readonly IParkingService _parkingService;
        private readonly IWebHostEnvironment _env;

        public CampusController(
            UniChristDbContext context,
            IFacultyLocationService facultyService,
            ICafeteriaService cafeteriaService,
            IGrievanceService grievanceService,
            IParkingService parkingService,
            IWebHostEnvironment env)
        {
            _context = context;
            _facultyService = facultyService;
            _cafeteriaService = cafeteriaService;
            _grievanceService = grievanceService;
            _parkingService = parkingService;
            _env = env;
        }

        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet("/student/timetable")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet("/student/faculty")]
        [HttpGet("/Student/Campus/Timetable")]
        public async Task<IActionResult> Timetable(string? day = null, string? time = null, string? search = null)
        {
            List<FacultyLiveLocationDto> facultyLocations;
            try
            {
                facultyLocations = await _facultyService.GetLiveFacultyLocationsAsync(day, time, search);
                if (Request.Query["fragment"] == "rows") return PartialView("_Lookup", facultyLocations);
                var studentId = CurrentUserId;
                ViewBag.MyWeek = await _context.FacultyTimetables.AsNoTracking()
                    .Include(t => t.Room).Include(t => t.Faculty).ThenInclude(f => f!.User)
                    .Where(t => t.Faculty!.User!.IsActive && _context.Students.Any(s =>
                        s.StudentId == studentId && s.ClassSection == t.ClassSection && s.DeptId == t.Faculty!.DeptId))
                    .OrderBy(t => t.StartTime).ThenBy(t => t.PeriodNumber).ToListAsync();
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                facultyLocations = new List<FacultyLiveLocationDto>();
            }
            ViewBag.Day = day ?? DateTime.UtcNow.AddMinutes(330).DayOfWeek.ToString().ToUpperInvariant();
            ViewBag.Time = time ?? DateTime.UtcNow.AddMinutes(330).ToString("HH:mm");
            ViewBag.Search = search;
            return View(facultyLocations);
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet("/student/cafeteria")]
        [HttpGet("/Student/Campus/Cafeteria")]
        public async Task<IActionResult> Cafeteria(int? vendorId = null)
        {
            try
            {
                if (Request.Query["fragment"] == "rows") return PartialView("_Orders",await _cafeteriaService.GetUserOrdersAsync(CurrentUserId));
                var vendors = await _cafeteriaService.GetMenuAsync();
                if (vendorId.HasValue && !vendors.Any(v => v.VendorId == vendorId.Value)) return NotFound();
                ViewBag.Vendors = vendors;
                ViewBag.SelectedVendorId = vendorId;
                if(vendorId.HasValue)ViewBag.PhotoIds=await _context.CafeteriaPhotos.AsNoTracking().Where(p=>p.Item!.VendorId==vendorId.Value).Select(p=>p.ItemId).ToListAsync();
                ViewBag.MyOrders = await _cafeteriaService.GetUserOrdersAsync(CurrentUserId);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.Vendors = new List<CafeteriaVendor>();
                ViewBag.MyOrders = new List<CafeteriaOrder>();
            }
            return View();
        }

        [HttpGet("/student/cafeteria/photo/{id:int}"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
        public async Task<IActionResult> CafeteriaPhoto(int id,CancellationToken ct)
        {
            var photo=await _context.CafeteriaPhotos.AsNoTracking().SingleOrDefaultAsync(x=>x.ItemId==id,ct);
            if(photo==null||photo.MimeType is not ("image/jpeg" or "image/png"))return NotFound();
            Response.Headers["X-Content-Type-Options"]="nosniff";
            return File(photo.Bytes,photo.MimeType);
        }

        [HttpPost("/student/cafeteria/order"),Authorize(Roles="STUDENT"),ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceCafeteriaOrder(int vendorId,Dictionary<int,int> quantities,Guid? requestKey)
        {
            if(!ModelState.IsValid||!requestKey.HasValue||requestKey==Guid.Empty||quantities==null||quantities.Count>100||quantities.Values.Any(x=>x<0||x>100)){TempData["Error"]="Invalid quantities.";return RedirectToAction(nameof(Cafeteria));}
            var (ok,error,order)=await _cafeteriaService.PlaceOrderAsync(new CreateOrderRequestDto{UserId=CurrentUserId,VendorId=vendorId,RequestKey=requestKey,Items=quantities.Where(x=>x.Value>0).Select(x=>new CreateOrderItemDto{ItemId=x.Key,Quantity=x.Value}).ToList()});
            TempData[ok?"Success":"Error"]=ok?$"Project order #{order!.OrderId}, pickup token {order.TokenNumber}. Pay at pickup only.":error;
            return RedirectToAction(nameof(Cafeteria));
        }
        [HttpPost("/student/cafeteria/cancel"),Authorize(Roles="STUDENT"),ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var ok=await _cafeteriaService.UpdateOrderStatusAsync(id,"CANCELLED",studentActor:CurrentUserId);TempData[ok?"Success":"Error"]=ok?"Order cancelled.":"Cancellation unavailable.";return RedirectToAction(nameof(Cafeteria));
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet("/student/grievance")]
        [HttpGet("/Student/Campus/Grievance")]
        public async Task<IActionResult> Grievance()
        {
            try
            {
                var tickets = await _grievanceService.GetGrievancesAsync(studentId: CurrentUserId);
                if (Request.Query["fragment"] == "rows") return PartialView("_Tickets", tickets);
                ViewBag.Rooms = await _context.CampusRooms.Include(r => r.Block).OrderBy(r => r.RoomNumber).ToListAsync();
                return View(tickets);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.Rooms = new List<CampusRoom>();
                return View(new List<Grievance>());
            }
        }

        [HttpPost("/student/grievance")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LodgeGrievance(string category, int? roomId, string ticketSubject, string description, string priority = "MEDIUM")
        {
            var (success, ticketId, message) = await _grievanceService.LodgeGrievanceAsync(new CreateGrievanceDto
            {
                StudentId = CurrentUserId,
                Category = category,
                RoomId = roomId,
                TicketSubject = ticketSubject,
                Description = description,
                Priority = priority
            });

            TempData[success ? "Success" : "Error"] = success ? $"Ticket #{ticketId} registered. {message}" : message;
            return RedirectToAction(nameof(Grievance));
        }

        [HttpGet("/student/parking")]
        [HttpGet("/Student/Campus/Parking")]
        public async Task<IActionResult> Parking()
        {
            try
            {
                var slots = await _parkingService.GetSlotsAsync();
                ViewBag.Logs = User.IsInRole("ADMIN") ? await _parkingService.GetRecentLogsAsync(15) : new List<ParkingLog>();
                return View(slots);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.Logs = new List<ParkingLog>();
                return View(new List<ParkingSlot>());
            }
        }

        [HttpPost("/student/parking/toggle")]
        [Authorize(Roles = "ADMIN")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleParking(int slotId, bool isOccupied, string? vehicleRegNumber)
        {
            var (success, message, _) = await _parkingService.ToggleSlotAsync(new ToggleParkingSlotDto
            {
                SlotId = slotId,
                IsOccupied = isOccupied,
                VehicleRegNumber = vehicleRegNumber,
                UserId = CurrentUserId
            });

            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Parking));
        }

        [HttpGet("/student/library")]
        [HttpGet("/Student/Campus/Library")]
        public async Task<IActionResult> Library(string? query = null, int? categoryId = null, string? availability = null, [FromServices] CampusWorkflowService workflows = null!)
        {
            ViewBag.Query = query;
            ViewBag.CategoryId = categoryId;
            ViewBag.Availability = availability ?? "all";
            try
            {
                ViewBag.Categories = await _context.BookCategories.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync();
                ViewBag.Loans = await workflows.LibraryMineAsync(CurrentUserId, HttpContext.RequestAborted);
                var booksQuery = _context.LibraryBooks.AsNoTracking().Include(b => b.Category).AsQueryable();
                if (!string.IsNullOrWhiteSpace(query))
                {
                    var q = query.Trim();
                    booksQuery = booksQuery.Where(b =>
                        b.Title.Contains(q) ||
                        b.Author.Contains(q) ||
                        b.Isbn.Contains(q) ||
                        (b.Publisher != null && b.Publisher.Contains(q)) ||
                        (b.ShelfLocation != null && b.ShelfLocation.Contains(q)));
                }
                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    booksQuery = booksQuery.Where(b => b.CategoryId == categoryId.Value);
                }
                if (string.Equals(availability, "available", StringComparison.OrdinalIgnoreCase))
                {
                    booksQuery = booksQuery.Where(b => b.AvailableCopies > 0);
                }
                else if (string.Equals(availability, "checkedout", StringComparison.OrdinalIgnoreCase))
                {
                    booksQuery = booksQuery.Where(b => b.AvailableCopies == 0);
                }
                return View(await booksQuery.OrderBy(b => b.Title).Take(200).ToListAsync());
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.Categories = new List<BookCategory>();
                return View(new List<LibraryBook>());
            }
        }

        [HttpGet("/student/map")]
        [HttpGet("/Student/Campus/Map")]
        public async Task<IActionResult> Map()
        {
            try
            {
                var blocks = await _context.CampusBlocks.Include(b => b.Rooms).ToListAsync();
                return View(blocks);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<CampusBlock>());
            }
        }


        [HttpGet("/student/resources/{id:int}/open"), Authorize(Roles = "STUDENT")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> OpenResource(int id, [FromServices] ProjectDocumentService docs, CancellationToken ct)
        {
            var destination = await docs.AvailableResourceAsync(CurrentUserId,id,ct);
            if (destination == null) return NotFound();
            return Redirect(destination);
        }

        [HttpGet("/student/resources")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Resources([FromServices] ProjectDocumentService docs,CancellationToken ct)
        {
            var rows = await docs.ResourcesAsync(CurrentUserId,ct);
            if (Request.Query["fragment"] == "rows") return PartialView("_ResourceRows", rows);
            return View(rows);
        }

        [HttpGet("/student/examinations")]
        public IActionResult Examinations() => View();

        [HttpGet("/student/transit")]
        public IActionResult Transit() => View();



        [HttpGet("/student/idcard")]
        [HttpGet("/Student/Campus/IdCard")]
        public IActionResult IdCard() => View();



        [HttpGet("/student/events")]
        public IActionResult Events() => View();

        [HttpGet("/student/clubs")]
        public IActionResult Clubs() => View();

        [HttpPost("/student/profile"), Authorize(Roles = "STUDENT"), ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string? phoneNumber, CancellationToken ct)
        {
            var phone = phoneNumber?.Trim();
            if (!ModelState.IsValid || (!string.IsNullOrEmpty(phone) &&
                (phone.Length > 20 || !System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+?[0-9][0-9 ()-]{5,19}$"))))
            {
                TempData["Error"] = "Enter a valid phone number, or leave it blank.";
                return RedirectToAction(nameof(Profile));
            }
            var account = await _context.Users.SingleOrDefaultAsync(u => u.UserId == CurrentUserId && u.IsActive && u.StudentProfile != null, ct);
            if (account == null) return NotFound();
            account.PhoneNumber = string.IsNullOrEmpty(phone) ? null : phone;
            await _context.SaveChangesAsync(ct);
            TempData["Success"] = "Contact details updated.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize(Roles = "STUDENT")]
        [HttpGet("/student/profile")]
        public async Task<IActionResult> Profile()
        {
            var student=await _context.Students.AsNoTracking().Include(s=>s.User).Include(s=>s.Department).SingleOrDefaultAsync(s=>s.StudentId==CurrentUserId);
            if(student==null)return NotFound();
            ViewBag.Leave=await _context.LeaveRequests.AsNoTracking().Where(x=>x.StudentId==CurrentUserId).OrderByDescending(x=>x.CreatedAt).Take(10).ToListAsync();
            ViewBag.Orders=await _cafeteriaService.GetUserOrdersAsync(CurrentUserId);
            ViewBag.Loans=await _context.LibraryRequests.AsNoTracking().Include(x=>x.Book).Where(x=>x.StudentId==CurrentUserId).OrderByDescending(x=>x.CreatedAt).Take(10).ToListAsync();
            return View(student);
        }

        [HttpGet("/student/directory")]
        public IActionResult Directory() => View();
    }
}
