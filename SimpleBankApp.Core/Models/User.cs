using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SimpleBankApp.Core.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [MaxLength(200)]
        public string? FullName { get; set; }

        // Navigation
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
