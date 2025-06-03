using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface ILoanRepaymentRepository
    {
        Task CreateLoanRepayment(LoanRepayment repayment);
        Task<IEnumerable<LoanRepayment>> GetRepaymentsByLoanId(Guid loanId);

    }

}
