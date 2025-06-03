using System.Threading.Tasks;
using Application.Dto;
using Application.Interfaces.Service;
using Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountTypeController(IAccountTypeService accountTypeService) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAccountType([FromBody] CreateAccountTypeModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var accountType = await accountTypeService.CreateAccountType(model);
            if (accountType == null || accountType.Data is null)
            {
                return BadRequest(accountType);
            }
            return Ok(accountType);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllAccountTypes()
        {
            var accountTypes = await accountTypeService.GetAllAccountTypes();
            return Ok(accountTypes);
        }

        [Authorize]
        [HttpGet("id")]
        public async Task<IActionResult> GetAccountType([FromQuery] Guid id)
        {
            var accountType = await accountTypeService.GetAccountType(id: id);
            if (accountType == null || accountType.Data is null)
            {
                return BadRequest(accountType);
            }
            return Ok(accountType);
        }


        [Authorize]
        [HttpGet("name")]
        public async Task<IActionResult> GetAccountTypeByName([FromQuery] string name)
        {
            var accountType = await accountTypeService.GetAccountType(name: name);
            if (accountType == null || accountType.Data is null)
            {
                return BadRequest(accountType);
            }
            return Ok(accountType);
        }
    }
}
