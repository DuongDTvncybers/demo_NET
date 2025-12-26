using System.Threading.Tasks;
using System.Collections.Generic;
using SimpleBankApp.Core.Models;

namespace SimpleBankApp.Services.Interfaces
{
    public interface IAccountService
    {
        Task<Account> CreateAccountAsync(int userId, AccountType accountType, decimal initialBalance = 0);
        Task<Account?> GetAccountAsync(int accountId);
        Task<IEnumerable<Account>> GetUserAccountsAsync(int userId);
        Task TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description = null);
    }
}
