using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Controllers.Api
{
    [ApiController]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [Route("api/[controller]")]
    public class AuthApiController : ControllerBase
    {
        private readonly UniChristDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly IWebHostEnvironment _env;
        private readonly IOptionsMonitor<BearerTokenOptions> _bearer;

        public AuthApiController(UniChristDbContext context, IPasswordService passwordService, IWebHostEnvironment env, IOptionsMonitor<BearerTokenOptions> bearer)
        {
            _context = context;
            _passwordService = passwordService;
            _env = env;
            _bearer = bearer;
        }

        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.RegisterNumberOrEmail) || string.IsNullOrWhiteSpace(request.Password) || request.Password.Length > 512 || request.RegisterNumberOrEmail.Length > 120)
            {
                return BadRequest(new { message = "Register number/email and password are required." });
            }

            var identifier = request.RegisterNumberOrEmail.Trim();
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.StudentProfile)
                    .ThenInclude(s => s!.Department)
                .Include(u => u.FacultyProfile)
                    .ThenInclude(f => f!.Department)
                .FirstOrDefaultAsync(u =>
                    (u.RegisterNumber == identifier || u.Email == identifier)
                    && u.IsActive);

            if (user == null || !_passwordService.VerifyPassword(user, request.Password))
            {
                return Unauthorized(new { message = "Invalid register number/email or password." });
            }

            var department = user.StudentProfile?.Department?.DeptName ?? user.FacultyProfile?.Department?.DeptName;

            if (user.Role == null) return Unauthorized();
            var role = user.Role.RoleName.ToUpperInvariant();
            var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, role),
                new Claim("RegisterNumber", user.RegisterNumber)
            }, BearerTokenDefaults.AuthenticationScheme));
            var options = _bearer.Get(BearerTokenDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties { IssuedUtc = DateTimeOffset.UtcNow, ExpiresUtc = DateTimeOffset.UtcNow.Add(options.BearerTokenExpiration) };
            var token = options.BearerTokenProtector.Protect(new AuthenticationTicket(principal, properties, BearerTokenDefaults.AuthenticationScheme));
            return Ok(new LoginResponseDto
            {
                UserId = user.UserId,
                RegisterNumber = user.RegisterNumber,
                FullName = user.FullName,
                Email = user.Email,
                Role = role,
                Department = department,
                Token = token
            });
        }

        [Authorize(AuthenticationSchemes = BearerTokenDefaults.AuthenticationScheme, Roles = "ADMIN")]
        [HttpGet("demo-users")]
        public async Task<IActionResult> GetDemoUsers()
        {
            if (!_env.IsDevelopment())
            {
                return NotFound();
            }

            var users = await _context.Users
                .Include(u => u.Role)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.RegisterNumber,
                    u.Email,
                    Role = u.Role != null ? u.Role.RoleName : "STUDENT"
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}

