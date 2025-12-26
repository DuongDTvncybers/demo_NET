using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleBankApp.Core.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(34)]
        public string AccountNumber { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        public AccountType AccountType { get; set; }

        // Navigation
        public User? User { get; set; }

        public ICollection<Transaction> OutgoingTransactions { get; set; } = new List<Transaction>();
        public ICollection<Transaction> IncomingTransactions { get; set; } = new List<Transaction>();
    }
}
