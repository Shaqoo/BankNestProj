using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class AccountOfficer : BaseEntity
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public Gender Gender { get; set; }
        public Guid BankId { get; set; }
        public Bank Bank { get; set; } = default!;
        public ICollection<Account> Accounts { get; set; } = [];
    }
}
