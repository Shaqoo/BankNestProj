using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface ILoanService
    {
        Task<Result<LoanDto?>> ApplyForLoan(LoanCreateDto model);
        Task<Result<LoanDto?>> GetLoanById(Guid loanId);
        Task<Result<IEnumerable<LoanDto>>> GetLoansForCustomer(Guid customerId);
        Task<Result<LoanRepaymentDto?>> MakeLoanRepayment(CreateLoanRepaymentModel model);
        Task<Result<IEnumerable<LoanRepaymentDto>>> GetRepayments(Guid loanId);
        Task<Result<decimal>> GetOutstandingBalance(Guid loanId);
        Task<Result<ICollection<LoanDto>>> GetPendingLoans();
        Task<Result<ICollection<LoanDto>>> GetApprovedLoans();
        Task<Result<ICollection<LoanDto>>> GetRejectedLoans();
        Task<Result<string>> ApproveLoan(Guid loanId);
        Task<Result<string>> RejectLoan(Guid loanId);
        public Task<Result<string>> ApplyLateRepaymentPenalties();   
    }
}
