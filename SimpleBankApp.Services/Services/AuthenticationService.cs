using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using SimpleBankApp.Core.Models;
using SimpleBankApp.Data.Repositories;
using SimpleBankApp.Services.Interfaces;

namespace SimpleBankApp.Services.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IGenericRepository<User> _users;

        public AuthenticationService(IGenericRepository<User> users)
        {
            _users = users;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            // Very simple hash-based authentication for scaffold/demo purposes.
            var list = await _users.GetAllAsync();
            foreach (var u in list)
            {
                if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    u.PasswordHash == HashPassword(password))
                {
                    return u;
                }
            }

            return null;
        }

        public async Task<User> CreateUserAsync(string username, string password, string? fullName = null)
        {
            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                FullName = fullName
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();
            return user;
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
