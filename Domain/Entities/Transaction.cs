using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public bool IsDeleted { get; set; } = false;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public Account Account { get; set; } = default!;
        public Guid AccountId { get; set; }
        public string? Narration { get; set; }
        public string ReferenceNumber { get; init; } = DateTime.Now.ToString()+"/"+Guid.NewGuid().ToString();
        public required string RecipientAccount { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public Status Status { get; set; }

    }
}
