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
    public class BankController(IBankService bankService) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> OpenBank([FromForm] CreateBankDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var bank = await bankService.OpenBank(model);
            if (bank == null)
            {
                return BadRequest(bank);
            }
            return Ok(bank);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllBanks()
        {
            var banks = await bankService.GetBanks();
            return Ok(banks);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetBank([FromRoute]Guid id)
        {
            var bank = await bankService.GetBank(id);
            if (bank.Data == null)
            {
                return BadRequest(bank);
            }
            return Ok(bank);
        }


        [HttpGet("{name}")]
        public async Task<IActionResult> GetBankByName([FromRoute] string name)
        {
            var bank = await bankService.GetBank(name);
            if (bank == null || bank.Data is null)
            {
                return BadRequest(bank);
            }
            return Ok(bank);
        }

        [Authorize]
        [HttpGet("get-bank-count")]
        public async Task<IActionResult> GetBankCount()
        {
            var count = await bankService.GetBankCount();
            return Ok(count);
        }
    }
}
