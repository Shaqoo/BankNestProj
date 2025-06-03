using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
    public class PenaltyDto
    {
        public Guid Id { get; set; }
        public Guid LoanId { get; set; }         
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime DateApplied { get; set; }
    }

}
