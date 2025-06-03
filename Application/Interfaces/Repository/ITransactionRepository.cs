using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Paging;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface ITransactionRepository
    {
        Task CreateTransaction(Transaction transaction);
        void UpdateTransaction(Transaction transaction);
        Task<Transaction?> GetTransaction(Expression<Func<Transaction, bool>> expression);
        Task<PagedList<Transaction>?> GetAllTransactions(Expression<Func<Transaction,bool>> expression,PageRequest request);
        Task<ICollection<Transaction>> GetAllTransactions(Expression<Func<Transaction, bool>> expression);
    }
}
