using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleBankApp.Core.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        public int? FromAccountId { get; set; }
        public int? ToAccountId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Description { get; set; }

        // Navigation
        public Account? FromAccount { get; set; }
        public Account? ToAccount { get; set; }
    }
}
