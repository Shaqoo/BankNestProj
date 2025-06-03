using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Bank
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public required string Name { get; set; }
        public required string Location { get; set; }
        public string? LogoUrl { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public ICollection<AccountOfficer> AccountOfficers { get; set; } = [];
        public ICollection<Account> Accounts { get; set; } = [];
    }
}
