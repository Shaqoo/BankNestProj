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
    public class BankRepository(BankNestContext context) : IBankRepository
    {
        public async Task CreateBank(Bank bank)
        {
             await context.Banks.AddAsync(bank);
        }

        public async Task<ICollection<Bank>> GetAllBanks()
        {
             return await context.Banks.AsNoTracking().ToListAsync();
        }

        public async Task<Bank?> GetBank(Expression<Func<Bank, bool>> expression)
        {
             return await context.Banks.AsNoTracking().FirstOrDefaultAsync(expression);
        }
    }
}
