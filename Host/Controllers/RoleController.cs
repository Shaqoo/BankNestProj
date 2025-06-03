using System.Threading.Tasks;
using Application.Dto;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController(IRoleService roleService) : ControllerBase
    {
        [Authorize(Policy = "RequireAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequestModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var role = await roleService.CreateRole(model);
            if(role == null)
            {
                return BadRequest(role);
            }
            return Ok(role);
        }

        [Authorize]
        [HttpGet("name")]
        public async Task<IActionResult> GetRoleByName([FromQuery] string name)
        {
            var role = await roleService.GetRole(name);
            if (role == null || role.Data is null)
            {
                return BadRequest(role);
            }
            return Ok(role);
        }


        [Authorize]
        [HttpGet("/id")]
        public async Task<IActionResult> GetRoleById([FromQuery] Guid id)
        {
            var role = await roleService.GetRole(id);
            if (role == null || role.Data is null)
            {
                return BadRequest(role);
            }
            return Ok(role);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var role = await roleService.GetRoles();
            if (role == null || role.Data is null)
            {
                return BadRequest(role);
            }
            return Ok(role);
        }
    }
}
