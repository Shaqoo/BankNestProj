using Domain.Enums;

namespace Domain.Entities
{
    public class Loan
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public decimal Amount { get; set; }
        public double InterestRate { get; set; }
        public decimal TotalAmountWithInterest { get; set; }
        public int TermInMonths { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Pending;
        public Guid AccountId { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public Account Account { get; set; } = default!;
        public ICollection<LoanRepayment> LoanRepayments { get; set; } = [];
        public decimal PenaltyAmount { get; set; }

        public void CalculateTotalAmount()
        {
            TotalAmountWithInterest = (Amount * (decimal)(InterestRate / 100) * (decimal)(TermInMonths / 12.0)) + Amount;
        }
    }

}
