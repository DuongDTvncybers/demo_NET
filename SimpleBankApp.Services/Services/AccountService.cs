using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SimpleBankApp.Core.Models;
using SimpleBankApp.Data;
using SimpleBankApp.Data.Repositories;
using SimpleBankApp.Services.Interfaces;

namespace SimpleBankApp.Services.Services
{
    public class AccountService : IAccountService
    {
        private readonly IGenericRepository<Account> _accounts;
        private readonly IGenericRepository<Transaction> _transactions;
        private readonly ApplicationDbContext _db;

        public AccountService(IGenericRepository<Account> accounts, IGenericRepository<Transaction> transactions, ApplicationDbContext db)
        {
            _accounts = accounts;
            _transactions = transactions;
            _db = db;
        }

        public async Task<Account> CreateAccountAsync(int userId, AccountType accountType, decimal initialBalance = 0)
        {
            var account = new Account
            {
                UserId = userId,
                AccountType = accountType,
                AccountNumber = GenerateAccountNumber(),
                Balance = initialBalance
            };

            await _accounts.AddAsync(account);
            await _accounts.SaveChangesAsync();
            return account;
        }

        public async Task<Account?> GetAccountAsync(int accountId)
        {
            var list = await _accounts.GetAllAsync();
            return list.FirstOrDefault(a => a.Id == accountId);
        }

        public async Task<IEnumerable<Account>> GetUserAccountsAsync(int userId)
        {
            var list = await _accounts.GetAllAsync();
            return list.Where(a => a.UserId == userId);
        }

        public async Task TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description = null)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var from = await _db.Accounts.FindAsync(fromAccountId);
                var to = await _db.Accounts.FindAsync(toAccountId);

                if (from == null) throw new InvalidOperationException("From account not found");
                if (to == null) throw new InvalidOperationException("To account not found");
                if (from.Balance < amount) throw new InvalidOperationException("Insufficient funds");

                from.Balance -= amount;
                to.Balance += amount;

                var transaction = new Transaction
                {
                    FromAccountId = fromAccountId,
                    ToAccountId = toAccountId,
                    Amount = amount,
                    TransactionDate = DateTime.UtcNow,
                    Description = description
                };

                // Update and insert
                _db.Accounts.Update(from);
                _db.Accounts.Update(to);
                await _db.Transactions.AddAsync(transaction);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        private static string GenerateAccountNumber()
        {
            // Simple generator for demo purposes (not production-ready)
            var rnd = new Random();
            return string.Concat(Enumerable.Range(0, 12).Select(_ => rnd.Next(0, 10).ToString()));
        }
    }
}
