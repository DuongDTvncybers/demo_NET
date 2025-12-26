using System.Threading.Tasks;
using SimpleBankApp.Core.Models;

namespace SimpleBankApp.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User> CreateUserAsync(string username, string password, string? fullName = null);
    }
}
