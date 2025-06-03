using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AccountType
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public required string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal MinimumBalance { get; set; }
        public decimal MaximumBalance { get; set; }
        public ICollection<Account> Accounts { get; set; } = [];
    }
}
