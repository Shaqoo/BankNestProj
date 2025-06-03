using Application.Interfaces.Repository;
using Domain.Entities;
using Domain.Enums;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq.Expressions;

namespace Infrastructures.Persistence.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly BankNestContext _context;

        public LoanRepository(BankNestContext context)
        {
            _context = context;
        }

        public async Task<Loan?> GetLoan(Expression<Func<Loan, bool>> predicate)
        {
            return await _context.Loans
                .Include(l => l.LoanRepayments)
                .FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Loan>> GetLoans(Expression<Func<Loan, bool>> predicate)
        {
            return await _context.Loans
                .Include(l => l.LoanRepayments)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task CreateLoan(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
        }

       
    }


}
