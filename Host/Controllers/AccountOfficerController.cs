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
    public class AccountOfficerController(IAccountOfficerService accountOfficerService) : ControllerBase
    {
        [Authorize (Policy = "RequireAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateAccountOfficer([FromBody] CreateAccountOfficerDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var officer = await accountOfficerService.CreateAccountOfficer(model);
            if (officer == null || officer.Data is null)
            {
                return BadRequest(officer);
            }
            return Ok(officer);
        }

        [Authorize]
        [HttpGet("id")]
        public async Task<IActionResult> GetAllocatedAccounts([FromQuery] Guid id)
        {
            var accounts = await accountOfficerService.GetAccounts(id);
            return Ok(accounts);    
        }

        [Authorize]
        [HttpGet("accountOfficerId")]
        public async Task<IActionResult> GetAccountOfficer([FromQuery]Guid accountOfficerId)
        {
            var officer = await accountOfficerService.GetAccountOfficerById(accountOfficerId);
            if(officer == null || officer.Data is null)
            {
                return BadRequest(officer);
            }
            return Ok(officer);
        }

        [Authorize]
        [HttpGet("get-By-Email")]
        public async Task<IActionResult> GetAccountOfficer([FromQuery] string email)
        {
            var officer = await accountOfficerService.GetAccountOfficer(email);
            if (officer == null || officer.Data is null)
            {
                return BadRequest(officer);
            }
            return Ok(officer);
        }


        [Authorize]
        [HttpGet("accountId")]
        public async Task<IActionResult> GetAccountOfficerByAccount([FromRoute]Guid accountId)
        {
            var officer = await accountOfficerService.GetAccountOfficer(accountId);
            if (officer == null || officer.Data is null)
            {
                return BadRequest(officer);
            }
            return Ok(officer);
        }
        [Authorize]
        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAllAccountOfficers()
        {
            var officers = await accountOfficerService.GetAll();
            return Ok(officers);
        }
        [Authorize]
        [HttpGet("count")]
        public async Task<IActionResult> GetOfficerCount()
        {
            var count = await accountOfficerService.GetAccountOfficersCount();
            return Ok(count);
        }
    }
}
