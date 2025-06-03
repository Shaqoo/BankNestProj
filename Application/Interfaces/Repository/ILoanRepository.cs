using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface ILoanRepository
    {
        Task<Loan?> GetLoan(Expression<Func<Loan, bool>> predicate);
        Task<IEnumerable<Loan>> GetLoans(Expression<Func<Loan, bool>> predicate);
        Task CreateLoan(Loan loan);


    }

}
