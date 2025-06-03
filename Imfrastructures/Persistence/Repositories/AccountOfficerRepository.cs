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
    public class AccountOfficerRepository(BankNestContext context) : IAccountOfficerRepository
    {
        public async Task CreateAccountOfficer(AccountOfficer officer)
        {
            await context.AccountOfficers.AddAsync(officer);
        }

        public async Task<AccountOfficer?> GetAccountOfficer(Expression<Func<AccountOfficer, bool>> expression)
        {
            return await context.AccountOfficers.AsNoTracking().FirstOrDefaultAsync(expression);
        }

        public async Task<ICollection<AccountOfficer>> GetAll(Guid bankId)
        {
            return await context.AccountOfficers.AsNoTracking().Where(a => a.BankId == bankId).ToListAsync();
        }

        public async Task<ICollection<AccountOfficer>> GetAll()
        {
            return await context.AccountOfficers.ToListAsync();
        }

        public void UpdateAccountOfficer(AccountOfficer officer)
        {
             context.AccountOfficers.Update(officer);
        }
    }
}
