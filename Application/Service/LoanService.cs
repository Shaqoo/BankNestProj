using Application.Dto;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Application.Service.Send;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using System.Security.Principal;

namespace Application.Service
{

    public class LoanService : ILoanService
    {
        private readonly ILoanRepository loanRepository;
        private readonly ILoanRepaymentRepository loanRepaymentRepository;
        private readonly IAccountRepository accountRepository;
        private readonly ITransactionRepository transactionRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly SendMessage sendMessage;

        public LoanService(ILoanRepository loanRepository, ILoanRepaymentRepository loanRepaymentRepository,
            IAccountRepository accountRepository, ITransactionRepository transactionRepository, IUnitOfWork unitOfWork,SendMessage sendMessage)
        {
            this.loanRepository = loanRepository;
            this.loanRepaymentRepository = loanRepaymentRepository;
            this.accountRepository = accountRepository;
            this.transactionRepository = transactionRepository;
            this.unitOfWork = unitOfWork;
            this.sendMessage = sendMessage;
        }

        public async Task<Result<LoanDto?>> ApplyForLoan(LoanCreateDto model)
        {
            var account = await accountRepository.GetAccount(a => a.Id == model.AccountId);
            if (account == null)
                return Result<LoanDto?>.Failure("Account not found");

            var interestAmount = model.Amount * (decimal)model.InterestRate / 100;
            var totalAmountWithInterest = model.Amount + interestAmount;

            var loan = new Loan
            {
                AccountId = model.AccountId,
                Amount = model.Amount,
                InterestRate = model.InterestRate,
                TermInMonths = model.TermInMonths,
                TotalAmountWithInterest = totalAmountWithInterest,
                StartDate = DateTime.UtcNow,
                Status = LoanStatus.Pending
            };
            string message = $@"
Loan Application Details

Loan ID: {loan.Id}
Amount: {loan.Amount:C}
Interest Rate: {loan.InterestRate}%
Total Amount with Interest: {loan.TotalAmountWithInterest:C}
Term: {loan.TermInMonths} months
Start Date: {(loan.StartDate.HasValue ? loan.StartDate.Value.ToString("yyyy-MM-dd") : "Not yet started")}
End Date: {(loan.EndDate.HasValue ? loan.EndDate.Value.ToString("yyyy-MM-dd") : "Not yet calculated")}
Status: {loan.Status}
Account ID: {loan.AccountId}
Date Created: {loan.DateCreated:yyyy-MM-dd HH:mm:ss} UTC

Thank you for your application. Our team will review your request and get back to you shortly.
";
            sendMessage.SendMail("Loan Application",message, account.Customer.Email);
            await loanRepository.CreateLoan(loan);
            await unitOfWork.SaveAsync();

            return Result<LoanDto?>.Success(new LoanDto
            {
                Id = loan.Id,
                AccountId = loan.AccountId,
                Amount = loan.Amount,
                InterestRate = loan.InterestRate,
                TermInMonths = loan.TermInMonths,
                TotalAmountWithInterest = loan.TotalAmountWithInterest,
                Status = loan.Status,
                StartDate = loan.StartDate
            });
        }

        public async Task<Result<LoanDto?>> GetLoanById(Guid loanId)
        {
            var loan = await loanRepository.GetLoan(l => l.Id == loanId);
            if (loan == null)
                return Result<LoanDto?>.Failure("Loan not found");

            return Result<LoanDto?>.Success(new LoanDto
            {
                Id = loan.Id,
                AccountId = loan.AccountId,
                Amount = loan.Amount,
                InterestRate = loan.InterestRate,
                TermInMonths = loan.TermInMonths,
                TotalAmountWithInterest = loan.TotalAmountWithInterest,
                Status = loan.Status,
                StartDate = loan.StartDate,
                EndDate = loan.EndDate
            });
        }

        public async Task<Result<string>> ApplyLateRepaymentPenalties()
        {
            var overdueLoans = await loanRepository.GetLoans(
                l => l.Status == LoanStatus.Approved &&
                     l.EndDate < DateTime.UtcNow &&
                     l.TotalAmountWithInterest > l.LoanRepayments.Sum(r => r.RepaymentAmount));

            foreach (var loan in overdueLoans)
            {
                int overdueDays = (DateTime.UtcNow - loan.EndDate!.Value).Days;
                decimal dailyPenaltyRate = 0.01M; // 1% per day penalty
                decimal originalBalance = loan.TotalAmountWithInterest - loan.LoanRepayments.Sum(r => r.RepaymentAmount);
                decimal penalty = overdueDays * dailyPenaltyRate * originalBalance;

                loan.PenaltyAmount = penalty;
                loan.TotalAmountWithInterest = loan.TotalAmountWithInterest + penalty; // Add penalty to total amount
            }

            await unitOfWork.SaveAsync();
            return Result<string>.Success("Penalties applied to overdue loans");
        }

        public async Task<Result<string>> ApproveLoan(Guid loanId)
        {
            var loan = await loanRepository.GetLoan(l => l.Id == loanId);
            if (loan == null)
                return Result<string>.Failure("Loan not found");

            if (loan.Status != LoanStatus.Pending)
                return Result<string>.Failure("Loan is not in a pending state");

            loan.Status = LoanStatus.Approved;
            loan.StartDate = DateTime.UtcNow;
            loan.EndDate = loan.StartDate.Value.AddMonths(loan.TermInMonths);
            await transactionRepository.CreateTransaction(new Transaction { 
                RecipientAccount = "BankNest",
                AccountId = loan.AccountId,
                Amount = loan.Amount,
                TransactionType = TransactionType.Credit,
                Status = Status.Success,
            });

            await unitOfWork.SaveAsync();
            return Result<string>.Success("Loan approved successfully");
        }

        public async Task<Result<string>> RejectLoan(Guid loanId)
        {
            var loan = await loanRepository.GetLoan(l => l.Id == loanId);
            if (loan == null)
                return Result<string>.Failure("Loan not found");

            if (loan.Status != LoanStatus.Pending)
                return Result<string>.Failure("Loan is not in a pending state");

            loan.Status = LoanStatus.Rejected;
            await unitOfWork.SaveAsync();
            return Result<string>.Success("Loan Rejected successfully");
        }

        public async Task<Result<IEnumerable<LoanDto>>> GetLoansForCustomer(Guid customerId)
        {
            var loans = await loanRepository.GetLoans(l => l.Account.CustomerId == customerId);
            var result = loans.Select(l => new LoanDto
            {
                Id = l.Id,
                AccountId = l.AccountId,
                Amount = l.Amount,
                InterestRate = l.InterestRate,
                TermInMonths = l.TermInMonths,
                TotalAmountWithInterest = l.TotalAmountWithInterest,
                Status = l.Status,
                StartDate = l.StartDate,
                EndDate = l.EndDate
            });

            return Result<IEnumerable<LoanDto>>.Success(result);
        }

        public async Task<Result<IEnumerable<LoanRepaymentDto>>> GetRepayments(Guid loanId)
        {
            var repayments = await loanRepaymentRepository.GetRepaymentsByLoanId(loanId);
            var result = repayments.Select(r => new LoanRepaymentDto
            {
                Id = r.Id,
                LoanId = r.LoanId,
                RepaymentAmount = r.RepaymentAmount,
                RemainingBalance = r.RemainingBalance,
                RepaymentDate = r.RepaymentDate
            });

            return Result<IEnumerable<LoanRepaymentDto>>.Success(result);
        }

        public async Task<Result<decimal>> GetOutstandingBalance(Guid loanId)
        {
            var loan = await loanRepository.GetLoan(l => l.Id == loanId);
            if (loan == null)
                return Result<decimal>.Failure("Loan not found");

            var paid = loan.LoanRepayments.Sum(r => r.RepaymentAmount);
            return Result<decimal>.Success(loan.TotalAmountWithInterest - paid);
        }

           public async Task<Result<LoanRepaymentDto?>> MakeLoanRepayment(CreateLoanRepaymentModel model)
           {
            var loan = await loanRepository.GetLoan(a => a.Id == model.LoanId);
            if (loan == null)
                return Failure("Loan not found");

            if (loan.Status != LoanStatus.Approved)
                return Failure("Loan is not approved");

            if (model.RepaymentAmount <= 0)
                return Failure("Invalid repayment amount");

            decimal amountPaid = loan.LoanRepayments.Sum(r => r.RepaymentAmount);
            if (amountPaid >= loan.TotalAmountWithInterest)
                return Failure("Loan is already fully paid");

            decimal amountLeft = loan.TotalAmountWithInterest - (amountPaid + model.RepaymentAmount);
            if (amountLeft < 0)
                return Failure("Amount Exceeded The Remaining Balance");

                var account = await accountRepository.GetAccount(a => a.Id == loan.AccountId);
            if (account == null)
                return Failure("Account not found");

            if (!HasSufficientBalance(account, model.RepaymentAmount))
            {
                await RecordTransaction(account.Id, model.RepaymentAmount, Status.Failed);
                return Failure("Insufficient balance");
            }

            var repayment = new LoanRepayment
            {
                LoanId = model.LoanId,
                RepaymentAmount = model.RepaymentAmount,
                RemainingBalance = Math.Max(amountLeft, 0),
            };

            if (amountLeft <= 0)
            {
                loan.Status = LoanStatus.Paid;
                loan.EndDate = DateTime.UtcNow;
            }

            await loanRepaymentRepository.CreateLoanRepayment(repayment);
            await RecordTransaction(account.Id, model.RepaymentAmount, Status.Success);
            await unitOfWork.SaveAsync();

            return new Result<LoanRepaymentDto?>
            {
                Status = true,
                Data = new LoanRepaymentDto
                {
                    Id = repayment.Id,
                    LoanId = repayment.LoanId,
                    RemainingBalance = repayment.RemainingBalance,
                    RepaymentAmount = repayment.RepaymentAmount,
                    RepaymentDate = repayment.RepaymentDate
                }
            };
        }

        private bool HasSufficientBalance(Account account, decimal repaymentAmount)
        {
            decimal balance = account.Transactions
                .Where(t => t.Status == Status.Success)
                .Sum(t => t.TransactionType == TransactionType.Debit ? -t.Amount : t.Amount);

            return balance >= repaymentAmount + account.AccountType.MinimumBalance;
        }

        private async Task RecordTransaction(Guid accountId, decimal amount, Status status)
        {
            var transaction = new Transaction
            {
                AccountId = accountId,
                Amount = amount,
                RecipientAccount = "Loan",
                Status = status,
                TransactionType = TransactionType.Debit
            };
            await transactionRepository.CreateTransaction(transaction);
        }

        private Result<LoanRepaymentDto?> Failure(string message) =>
            new Result<LoanRepaymentDto?>
            {
                Status = false,
                Data = null,
                Message = message
            };

        public async Task<Result<ICollection<LoanDto>>> GetPendingLoans()
        {
            var loans = await loanRepository.GetLoans(a => a.Status == LoanStatus.Pending);
            return new Result<ICollection<LoanDto>>
            {
                Status = true,
                Message = "",
                Data = loans.Select(a => new LoanDto
                {
                    AccountId = a.AccountId,
                    Amount = a.Amount,
                    EndDate = a.EndDate,
                    Id = a.Id,
                    InterestRate = a.InterestRate,
                    StartDate = a.StartDate,
                    Status = a.Status,
                    TermInMonths = a.TermInMonths,
                    TotalAmountWithInterest = a.TotalAmountWithInterest
                }).ToList()
            };
        }

        public async Task<Result<ICollection<LoanDto>>> GetApprovedLoans()
        {
            var loans = await loanRepository.GetLoans(a => a.Status == LoanStatus.Approved);
            return new Result<ICollection<LoanDto>>
            {
                Status = true,
                Message = "",
                Data = loans.Select(a => new LoanDto
                {
                    AccountId = a.AccountId,
                    Amount = a.Amount,
                    EndDate = a.EndDate,
                    Id = a.Id,
                    InterestRate = a.InterestRate,
                    StartDate = a.StartDate,
                    Status = a.Status,
                    TermInMonths = a.TermInMonths,
                    TotalAmountWithInterest = a.TotalAmountWithInterest
                }).ToList()
            };
        }

        public async Task<Result<ICollection<LoanDto>>> GetRejectedLoans()
        {
            var loans = await loanRepository.GetLoans(a => a.Status == LoanStatus.Rejected);
            return new Result<ICollection<LoanDto>>
            {
                Status = true,
                Message = "",
                Data = loans.Select(a => new LoanDto
                {
                    AccountId = a.AccountId,
                    Amount = a.Amount,
                    EndDate = a.EndDate,
                    Id = a.Id,
                    InterestRate = a.InterestRate,
                    StartDate = a.StartDate,
                    Status = a.Status,
                    TermInMonths = a.TermInMonths,
                    TotalAmountWithInterest = a.TotalAmountWithInterest
                }).ToList()
            };
        }
    }


}
