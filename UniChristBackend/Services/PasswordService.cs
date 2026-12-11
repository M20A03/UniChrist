using Microsoft.AspNetCore.Identity;
using UniChristBackend.Models;

namespace UniChristBackend.Services
{
    public interface IPasswordService
    {
        string HashPassword(User user, string plainTextPassword);
        bool VerifyPassword(User user, string providedPassword);
    }

    /// <summary>
    /// PBKDF2-HMAC-SHA256 password hashing service backed by ASP.NET Core Identity PasswordHasher.
    /// </summary>
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string HashPassword(User user, string plainTextPassword)
        {
            return _hasher.HashPassword(user, plainTextPassword);
        }

        public bool VerifyPassword(User user, string providedPassword)
        {
            if (string.IsNullOrWhiteSpace(user.PasswordHash) || string.IsNullOrWhiteSpace(providedPassword))
            {
                return false;
            }

            try
            {
                var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, providedPassword);
                return result == PasswordVerificationResult.Success ||
                       result == PasswordVerificationResult.SuccessRehashNeeded;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
