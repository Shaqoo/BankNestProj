using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.Repository;
using Application.Paging;
using Domain.Entities;
using Infrastructures.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructures.Persistence.Repositories
{
    public class AccountRepository(BankNestContext context) : IAccountRepository
    {
        public async Task CreateAccount(Account account)
        {
             await context.Accounts.AddAsync(account);
        }

        public async Task<Account?> GetAccount(Expression<Func<Account, bool>> expression)
        {
            return await context.Accounts.AsNoTracking().Include(a => a.Transactions).Include(a => a.Customer).Include(a => a.Complaints).Include(a => a.Bank).Include(a => a.AccountOfficer).Include(a => a.AccountType).FirstOrDefaultAsync(expression);
        }

        public async Task<ICollection<Account>> GetAccounts(Expression<Func<Account, bool>> expression)
        {
             return await context.Accounts.AsNoTracking().Include(a => a.Bank).Include(a => a.Customer).Include(a => a.AccountType).Where(expression).ToListAsync();
        }

        public async Task<PagedList<Account>> GetAllAccounts(Expression<Func<Account, bool>> expression,PageRequest request)
        {
            var query = context.Accounts.AsNoTracking().Where(expression).AsQueryable();
            var items = await query.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
            return new PagedList<Account>
            {
                Items = items,
                PageSize = request.PageSize,
                Page = request.Page,
                TotalItems = query.Count()
            };
        }

        public void UpdateAccount(Account account)
        {
            context.Accounts.Update(account);
        }
    }
}
