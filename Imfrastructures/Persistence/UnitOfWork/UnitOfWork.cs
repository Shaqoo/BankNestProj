using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.UnitOfWork;
using Infrastructures.Persistence.Context;

namespace Infrastructures.Persistence.UnitOfWork
{
    public class UnitOfWork(BankNestContext context) : IUnitOfWork
    {
        public async Task<int> SaveAsync() => await context.SaveChangesAsync();
    }
}
