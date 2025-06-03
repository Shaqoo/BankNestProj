using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.Repository;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Infrastructures.Persistence.Repositories
{
    public class LoanRepaymentRepository : ILoanRepaymentRepository
    {
        private readonly BankNestContext _context;

        public LoanRepaymentRepository(BankNestContext context)
        {
            _context = context;
        }

        public async Task CreateLoanRepayment(LoanRepayment repayment)
        {
            await _context.LoanRepayments.AddAsync(repayment);
        }

        public async Task<IEnumerable<LoanRepayment>> GetRepaymentsByLoanId(Guid loanId)
        {
            return await _context.LoanRepayments
                .Where(r => r.LoanId == loanId)
                .OrderBy(r => r.RepaymentDate)
                .ToListAsync();
        }
    }


}
