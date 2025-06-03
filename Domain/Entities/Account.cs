using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Account : BaseEntity
    {
        public Guid AccountTypeId { get; set; }
        public AccountType AccountType { get; set; } = default!;
        public required string AccountName { get; set; }
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;
        public Guid AccountOfficerId { get; set; }
        public AccountOfficer AccountOfficer { get; set; } = default!;
        public Guid BankId { get; set; }
        public Bank Bank { get; set; } = default!;
        public int TransactionPin { get; set; }
        public required string AccountNumber { get; set; }
        public ICollection<Complaint> Complaints { get; set; } = [];
        public ICollection<Transaction> Transactions { get; set; } = [];
        public ICollection<Loan> Loans { get; set; } = [];
    }
}
