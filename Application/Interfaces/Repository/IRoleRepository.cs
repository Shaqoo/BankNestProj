using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces.Repository
{
    public interface IRoleRepository
    {
        Task CreateRole(Role role);
        Task<Role?> GetRole(Expression<Func<Role, bool>> expression);
        Task<ICollection<Role>> GetAllRoles();     
    }
}
