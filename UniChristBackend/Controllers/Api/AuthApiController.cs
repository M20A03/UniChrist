using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthApiController : ControllerBase
    {
        private readonly UniChristDbContext _context;

        public AuthApiController(UniChristDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.RegisterNumberOrEmail) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Register number/email and password are required." });
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.StudentProfile)
                    .ThenInclude(s => s!.Department)
                .Include(u => u.FacultyProfile)
                    .ThenInclude(f => f!.Department)
                .FirstOrDefaultAsync(u =>
                    (u.RegisterNumber == request.RegisterNumberOrEmail || u.Email == request.RegisterNumberOrEmail)
                    && u.IsActive);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Invalid register number/email or password." });
            }

            // Upgrade legacy unhashed seed passwords to PBKDF2 on successful login
            if (!user.PasswordHash.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                user.PasswordHash = HashPassword(request.Password);
                await _context.SaveChangesAsync();
            }

            var roleName = user.Role?.RoleName ?? "STUDENT";
            var department = user.StudentProfile?.Department?.DeptName ?? user.FacultyProfile?.Department?.DeptName;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, roleName),
                new("RegisterNumber", user.RegisterNumber)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

            return Ok(new LoginResponseDto
            {
                UserId = user.UserId,
                RegisterNumber = user.RegisterNumber,
                FullName = user.FullName,
                Email = user.Email,
                Role = roleName,
                Department = department
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = "Signed out successfully." });
        }

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return $"PBKDF2$100000${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;

            if (storedHash.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                var parts = storedHash.Split('$');
                if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations))
                {
                    return false;
                }
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);
                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }

            // Constant-time comparison for legacy database seed compatibility
            byte[] a = System.Text.Encoding.UTF8.GetBytes(password);
            byte[] b = System.Text.Encoding.UTF8.GetBytes(storedHash);
            return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
        }
    }
}
