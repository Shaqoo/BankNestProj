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
    public class UserRepository(BankNestContext context) : IUserRepository
    {
        public async Task<bool> CheckIfExistsAsync(Expression<Func<User, bool>> expression)
        {
             return await context.Users.AsNoTracking().AnyAsync(expression);
        }

        public async Task CreateUserAsync(User user)
        {
             await context.Users.AddAsync(user);
        }

        public async Task<ICollection<User>> GetAllUsersAsync()
        {
             return await context.Users.AsNoTracking().Where(x => !x.IsDeleted).ToListAsync();
        }

        public Task<User?> GetUser(Expression<Func<User, bool>> expression)
        {
             return context.Users.AsNoTracking().Include(a => a.UserRoles).ThenInclude(a => a.Role).FirstOrDefaultAsync(expression);
        }

        public void UpdateUserAsync(User user)
        {
             context.Users.Update(user);
              
        }
    }
}
