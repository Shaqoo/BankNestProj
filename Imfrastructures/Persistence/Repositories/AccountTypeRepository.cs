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

namespace Infrastructures.Persistence.Repositories
{
    public class AccountTypeRepository(BankNestContext context) : IAccountTypeRepository
    {
        public async Task CreateNewAccountType(AccountType accountType)
        {
            await context.AccountTypes.AddAsync(accountType);
        }

        public async Task<AccountType?> GetAccountType(Expression<Func<AccountType, bool>> expression)
        {
            return await context.AccountTypes.AsNoTracking().FirstOrDefaultAsync(expression);
        }

        public async Task<ICollection<AccountType>> GetAllAccountTypes()
        {
             return await context.AccountTypes.AsNoTracking().ToListAsync();
        }
    }
}
