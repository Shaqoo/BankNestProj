using System.Linq.Expressions;
using Application.Interfaces.Repository;
using Application.Paging;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence.Repositories
{
    public class TransactionRepository(BankNestContext context) : ITransactionRepository
    {
        public async Task CreateTransaction(Transaction transaction)
        {
            await context.Transactions.AddAsync(transaction);
        }

        public async Task<PagedList<Transaction>?> GetAllTransactions(Expression<Func<Transaction, bool>> expression, PageRequest request)
        {
            try
            {
                var query = context.Transactions.AsNoTracking().Where(expression).AsQueryable();
                var items = await query.OrderBy(x => x.DateCreated).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
                return new PagedList<Transaction>
                {
                    Items = items,
                    PageSize = request.PageSize,
                    Page = request.Page,
                    TotalItems = await query.CountAsync()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }

        public async Task<ICollection<Transaction>> GetAllTransactions(Expression<Func<Transaction, bool>> expression)
        {
            return await context.Transactions.AsNoTracking().Include(a => a.Account).Where(expression).OrderByDescending(t => t.DateCreated).ToListAsync();
        }

        public async Task<Transaction?> GetTransaction(Expression<Func<Transaction, bool>> expression)
        {
             return await context.Transactions.AsNoTracking().FirstOrDefaultAsync(expression); 
        }

        public void UpdateTransaction(Transaction transaction)
        {
             context.Transactions.Update(transaction);
        }
    }
}
