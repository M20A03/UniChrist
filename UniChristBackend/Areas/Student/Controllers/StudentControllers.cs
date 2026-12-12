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

        public DashboardController(UniChristDbContext context, IFacultyLocationService facultyService)
        {
            _context = context;
            _facultyService = facultyService;
        }

        [HttpGet("/student/dashboard")]
        [HttpGet("/Student/Dashboard")]
        public async Task<IActionResult> Index()
        {
            var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
            ViewBag.FacultyCount = await _context.Faculties.CountAsync();
            ViewBag.AvailableParking = await _context.ParkingSlots.CountAsync(s => !s.IsOccupied);
            ViewBag.TotalParking = await _context.ParkingSlots.CountAsync();
            ViewBag.OpenGrievances = await _context.Grievances.CountAsync(g => g.StudentId == userId && g.Status != "RESOLVED" && g.Status != "CLOSED");
            ViewBag.RecentOrders = await _context.CafeteriaOrders
                .Include(o => o.Vendor)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderTimestamp)
                .Take(3)
                .ToListAsync();
            ViewBag.LiveFaculty = await _facultyService.GetLiveFacultyLocationsAsync();
            return View();
        }
    }

    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class AttendanceController : Controller
    {
        [HttpGet("/student/attendance")]
        [HttpGet("/Student/Attendance")]
        public IActionResult Index() => View();
    }

    [Area("Student")]
    [Authorize(Roles = "STUDENT,ADMIN")]
    public class FormsController : Controller
    {
        [HttpGet("/student/forms")]
        [HttpGet("/Student/Forms")]
        public IActionResult Index() => View();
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

        public CampusController(
            UniChristDbContext context,
            IFacultyLocationService facultyService,
            ICafeteriaService cafeteriaService,
            IGrievanceService grievanceService,
            IParkingService parkingService)
        {
            _context = context;
            _facultyService = facultyService;
            _cafeteriaService = cafeteriaService;
            _grievanceService = grievanceService;
            _parkingService = parkingService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 1;

        [HttpGet("/student/timetable")]
        [HttpGet("/student/faculty")]
        [HttpGet("/Student/Campus/Timetable")]
        public async Task<IActionResult> Timetable(string? day = null, string? time = null, string? search = null)
        {
            var facultyLocations = await _facultyService.GetLiveFacultyLocationsAsync(day, time, search);
            ViewBag.Day = day ?? DateTime.Now.DayOfWeek.ToString().ToUpperInvariant();
            ViewBag.Time = time ?? DateTime.Now.ToString("HH:mm");
            ViewBag.Search = search;
            return View(facultyLocations);
        }

        [HttpGet("/student/cafeteria")]
        [HttpGet("/Student/Campus/Cafeteria")]
        public async Task<IActionResult> Cafeteria()
        {
            ViewBag.Vendors = await _cafeteriaService.GetMenuAsync();
            ViewBag.MyOrders = await _cafeteriaService.GetUserOrdersAsync(CurrentUserId);
            return View();
        }

        [HttpPost("/student/cafeteria/order")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceCafeteriaOrder(int vendorId, int itemId, int quantity, string paymentMode = "CAMPUS_DIGITAL_WALLET")
        {
            var (success, error, order) = await _cafeteriaService.PlaceOrderAsync(new CreateOrderRequestDto
            {
                UserId = CurrentUserId,
                VendorId = vendorId,
                PaymentMode = paymentMode,
                Items = new List<CreateOrderItemDto> { new() { ItemId = itemId, Quantity = quantity } }
            });

            if (!success)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Success"] = $"Order #{order!.OrderId} placed! Token: #{order.TokenNumber} | Total: INR {order.TotalAmount:F2}";
            }

            return RedirectToAction(nameof(Cafeteria));
        }

        [HttpGet("/student/grievance")]
        [HttpGet("/Student/Campus/Grievance")]
        public async Task<IActionResult> Grievance()
        {
            ViewBag.Rooms = await _context.CampusRooms.Include(r => r.Block).OrderBy(r => r.RoomNumber).ToListAsync();
            var tickets = await _grievanceService.GetGrievancesAsync(studentId: CurrentUserId);
            return View(tickets);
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
            var slots = await _parkingService.GetSlotsAsync();
            ViewBag.Logs = await _parkingService.GetRecentLogsAsync(15);
            return View(slots);
        }

        [HttpPost("/student/parking/toggle")]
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
        public async Task<IActionResult> Library(string? query = null)
        {
            var booksQuery = _context.LibraryBooks.Include(b => b.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query))
            {
                booksQuery = booksQuery.Where(b => b.Title.Contains(query) || b.Author.Contains(query) || b.Isbn.Contains(query));
            }
            ViewBag.Query = query;
            return View(await booksQuery.OrderBy(b => b.Title).ToListAsync());
        }

        [HttpGet("/student/map")]
        [HttpGet("/Student/Campus/Map")]
        public async Task<IActionResult> Map()
        {
            var blocks = await _context.CampusBlocks.Include(b => b.Rooms).ToListAsync();
            return View(blocks);
        }

        [HttpGet("/student/marks")]
        public IActionResult Marks() => View();

        [HttpGet("/student/resources")]
        public IActionResult Resources() => View();

        [HttpGet("/student/examinations")]
        public IActionResult Examinations() => View();

        [HttpGet("/student/transit")]
        public IActionResult Transit() => View();

        [HttpGet("/student/printing")]
        public IActionResult Printing() => View();

        [HttpGet("/student/lostfound")]
        public IActionResult LostFound() => View();

        [HttpGet("/student/idcard")]
        [HttpGet("/Student/Campus/IdCard")]
        public IActionResult IdCard() => View();

        [HttpGet("/student/bookstore")]
        public IActionResult Bookstore() => View();

        [HttpGet("/student/medical")]
        public IActionResult Medical() => View();

        [HttpGet("/student/events")]
        public IActionResult Events() => View();

        [HttpGet("/student/clubs")]
        public IActionResult Clubs() => View();

        [HttpGet("/student/profile")]
        public IActionResult Profile() => View();

        [HttpGet("/student/directory")]
        public IActionResult Directory() => View();
    }
}
