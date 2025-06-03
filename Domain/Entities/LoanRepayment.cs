using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LoanRepayment
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public decimal RepaymentAmount { get; set; }
        public DateTime RepaymentDate { get; set; } = DateTime.UtcNow;
        public decimal RemainingBalance { get; set; }
        public Guid LoanId { get; set; }
        public Loan Loan { get; set; } = default!;

    }

}
