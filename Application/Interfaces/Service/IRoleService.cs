 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IRoleService
    {
        Task<string?> CreateRole(CreateRoleRequestModel model);
        Task<Result<RoleDto?>> GetRole(string name);
        Task<Result<RoleDto?>> GetRole(Guid roleId);
        Task<Result<ICollection<RoleDto>>> GetRoles();
    }
}
