using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        void UpdateUserAsync(User user);
        Task<bool> CheckIfExistsAsync(Expression<Func<User, bool>> expression);
        Task<ICollection<User>> GetAllUsersAsync();
        Task<User?> GetUser(Expression<Func<User, bool>> expression);
    }
}
