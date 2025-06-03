using System.Threading.Tasks;
using Application.Dto;
using Application.Interfaces.Service;
using Application.Service;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAccountService accountService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromForm] CreateAccountModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var account = await accountService.OpenAccount(model);
            if (account == null || account.Data is null)
            {
                return BadRequest(account);
            }
            return Ok(account);
        }


        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetAccountById([FromRoute] Guid id)
        {
            var account = await accountService.GetAccount(id);
            if (account == null || account.Data is null)
            {
                return BadRequest(account);
            }
            return Ok(account);
        }


        [Authorize]
        [HttpGet("customerId")]
        public async Task<IActionResult> GetAccountByCustomerId([FromQuery] Guid customerId)
        {
            var account = await accountService.GetAccountByCustomerId(customerId);
            if (account == null || account.Data is null)
            {
                return BadRequest(account);
            }
            return Ok(account);
        }


        [Authorize]
        [HttpGet("accountNumber")]
        public async Task<IActionResult> GetAccountByAccountNumber([FromQuery] string accountNumber)
        {
            var account = await accountService.GetAccountByAccountNumber(accountNumber);
            if (account == null || account.Data is null)
            {
                return BadRequest(account);
            }
            return Ok(account);
        }

        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            var accounts = await accountService.GetAccounts();
            return Ok(accounts);
        }
    }
}
