using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN")]
    public class DashboardController : Controller
    {
        private readonly UniChristDbContext _context;
        private readonly IGrievanceService _grievanceService;
        private readonly IParkingService _parkingService;
        private readonly ICafeteriaService _cafeteriaService;
        private readonly IWebHostEnvironment _env;

        public DashboardController(
            UniChristDbContext context,
            IGrievanceService grievanceService,
            IParkingService parkingService,
            ICafeteriaService cafeteriaService,
            IWebHostEnvironment env)
        {
            _context = context;
            _grievanceService = grievanceService;
            _parkingService = parkingService;
            _cafeteriaService = cafeteriaService;
            _env = env;
        }

        [HttpGet("/admin/dashboard")]
        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.TotalUsers = await _context.Users.CountAsync();
                ViewBag.TotalStudents = await _context.Students.CountAsync();
                ViewBag.TotalFaculty = await _context.Faculties.CountAsync();
                ViewBag.TotalGrievances = await _context.Grievances.CountAsync();
                ViewBag.TotalOrders = await _context.CafeteriaOrders.CountAsync();
                ViewBag.ParkingOccupied = await _context.ParkingSlots.CountAsync(p => p.IsOccupied);
                ViewBag.ParkingTotal = await _context.ParkingSlots.CountAsync();
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.TotalUsers = 0;
                ViewBag.TotalStudents = 0;
                ViewBag.TotalFaculty = 0;
                ViewBag.TotalGrievances = 0;
                ViewBag.TotalOrders = 0;
                ViewBag.ParkingOccupied = 0;
                ViewBag.ParkingTotal = 0;
            }
            return View();
        }

        [HttpGet("/admin/users")]
        public async Task<IActionResult> Users(string? search=null,string? role=null)
        {
            try
            {
                ViewBag.Departments = await _context.Departments.AsNoTracking().OrderBy(d=>d.DeptName).ToListAsync();
                var query=_context.Users.AsNoTracking().Include(u=>u.Role).AsQueryable();
                search=search?.Trim();role=role?.Trim().ToUpperInvariant();
                if(!string.IsNullOrEmpty(search)&&search.Length<=120)query=query.Where(u=>u.RegisterNumber.Contains(search)||u.FullName.Contains(search));
                if(!string.IsNullOrEmpty(role)&&role.Length<=50)query=query.Where(u=>u.Role!.RoleName==role);
                ViewBag.Search=search;ViewBag.RoleFilter=role;
                var users=await query.OrderBy(u=>u.UserId).Take(500).ToListAsync();
                return View(users);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<User>());
            }
        }

        [HttpPost("/admin/users/create"),ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(string identity,string name,string role,int? department,string? section,int semester,string password,[FromServices] ProjectAccountsService accounts,CancellationToken ct)
        {
            var ok=ModelState.IsValid&&await accounts.CreateAsync(identity,name,role,department,section,semester,password,ct);
            TempData[ok?"Success":"Error"]=ok?"Project account created.":"Invalid or duplicate project account; verify password, role and academic assignment.";
            return RedirectToAction(nameof(Users));
        }
        [HttpPost("/admin/users/update"),ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUser(int id,string? name,string? phone,CancellationToken ct)
        {
            name=name?.Trim();phone=phone?.Trim();
            if(!ModelState.IsValid||string.IsNullOrWhiteSpace(name)||name.Length>120||(!string.IsNullOrEmpty(phone)&&(phone.Length>20||!System.Text.RegularExpressions.Regex.IsMatch(phone,@"^\+?[0-9][0-9 ()-]{5,19}$"))))
            {TempData["Error"]="Invalid account details.";return RedirectToAction(nameof(Users));}
            var user=await _context.Users.Include(u=>u.Role).SingleOrDefaultAsync(u=>u.UserId==id,ct);
            if(user==null||user.Role?.RoleName=="ADMIN")return NotFound();
            user.FullName=name;user.PhoneNumber=string.IsNullOrEmpty(phone)?null:phone;
            await _context.SaveChangesAsync(ct);
            TempData["Success"]="Project account updated.";return RedirectToAction(nameof(Users));
        }
        [HttpPost("/admin/users/active"),ValidateAntiForgeryToken]
        public async Task<IActionResult> SetUserActive(int id,bool active,[FromServices] ProjectAccountsService accounts,CancellationToken ct)
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var actor))return Unauthorized();
            var ok=ModelState.IsValid&&await accounts.SetActiveAsync(actor,id,active,ct);
            TempData[ok?"Success":"Error"]=ok?"Account state updated.":"Account change refused.";
            return RedirectToAction(nameof(Users));
        }

        [HttpGet("/admin/approvals")]
        public async Task<IActionResult> Approvals()
        {
            try
            {
                var grievances = await _grievanceService.GetGrievancesAsync();
                return View(grievances);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<Grievance>());
            }
        }

        [HttpGet("/admin/bookings")]
        public async Task<IActionResult> Bookings()
        {
            try
            {
                ViewBag.ParkingSlots = await _parkingService.GetSlotsAsync();
                ViewBag.Orders = await _cafeteriaService.GetAllActiveOrdersAsync();
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                ViewBag.ParkingSlots = new List<ParkingSlot>();
                ViewBag.Orders = new List<CafeteriaOrder>();
            }
            return View();
        }

        [HttpGet("/admin/logs")]
        public async Task<IActionResult> Logs()
        {
            try
            {
                var logs = await _context.GrievanceAuditLogs
                    .Include(l => l.ChangedByUser)
                    .OrderByDescending(l => l.ActionTimestamp)
                    .Take(50)
                    .ToListAsync();
                return View(logs);
            }
            catch (Exception) when (_env.IsDevelopment())
            {
                ViewBag.DbOfflinePreview = true;
                return View(new List<GrievanceAuditLog>());
            }
        }
    }
}
