using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;

namespace Application.Service
{
    public class RoleService(IRoleRepository roleRepository,IUnitOfWork unitOfWork) : IRoleService
    {
        public async Task<string?> CreateRole(CreateRoleRequestModel model)
        {
             var check = await roleRepository.GetRole(a => a.Name == model.Name);
            if (check != null)
            {
                var role = new Role
                {
                    Name = model.Name,
                    CreatedBy = "Shakirullah",
                    Description = model.Description,
                };
                await roleRepository.CreateRole(role);
                await unitOfWork.SaveAsync();
                return role.Name;
            }
            return "Role Already Exists";
        }

        public async Task<Result<RoleDto?>> GetRole(string name)
        {
            var role = await roleRepository.GetRole(a => a.Name == name);
            if (role != null)
            {
                return new Result<RoleDto?>
                {
                    Data = role.AsDto(),
                    Message = "Role",
                    Status = true
                };
            }
            return new Result<RoleDto?>
            {
                Data = null,
                Message = "Role Not Found",
                Status = false
            };
        }

        public async Task<Result<RoleDto?>> GetRole(Guid roleId)
        {
            var role = await roleRepository.GetRole(a => a.Id == roleId);
            if (role != null)
            {
                return new Result<RoleDto?>
                {
                    Data = role.AsDto(),
                    Message = "Role",
                    Status = true
                };
            }
            return new Result<RoleDto?>
            {
                Data = null,
                Message = "Role Not Found",
                Status = false
            };
        }

        public async Task<Result<ICollection<RoleDto>>> GetRoles()
        {
            var roles = await roleRepository.GetAllRoles();
            //var roles = role.ToList();
            return new Result<ICollection<RoleDto>>
            {
               Data =  roles.Select(x => x.AsDto()).ToList(), 
               Message = "Roles",
               Status = true
            };
        }
    }
}
