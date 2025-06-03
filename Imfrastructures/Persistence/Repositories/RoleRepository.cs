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
    public class RoleRepository(BankNestContext context) : IRoleRepository
    {
        public async Task CreateRole(Role role)
        {
            await context.Roles.AddAsync(role);
        }

        public  async Task<ICollection<Role>> GetAllRoles()
        {
             return await context.Roles.AsNoTracking().ToListAsync();
        }

        public async Task<Role?> GetRole(Expression<Func<Role, bool>> expression)
        {
            return await context.Roles.AsTracking().FirstOrDefaultAsync(expression);
        }
    }
}
