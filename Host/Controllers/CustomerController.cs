using System.Threading.Tasks;
using Application.Dto;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController(ICustomerService customerService) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCustomer([FromQuery]string email)
        {
            var customer = await customerService.GetCustomer(email);
            if (customer == null || customer.Data is null)
            {
                return BadRequest(customer);
            }
            return Ok(customer);
        }
        [Authorize]
        [HttpGet("Get-By-Name")]
        public async Task<IActionResult> GetCustomerByName([FromQuery] string fullName)
        {
            var customer = await customerService.GetCustomerByName(fullName);
            if (customer == null || customer.Data is null)
            {
                return BadRequest(customer);
            }
            return Ok(customer);
        }

        [Authorize]
        [HttpPatch]
        public async Task<IActionResult> UploadProfilePicture([FromForm] UpdateCustomerDto model)
        {
            if (ModelState.IsValid)
            {
                var update = await customerService.UpdateCustomer(model);
                if (update == null || update.Data is null)
                {
                    return BadRequest(update);
                }
                return Ok(update);
            }
            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpGet("customers-count")]
        public async Task<IActionResult> GetCustomersCount()
        {
            var response = await customerService.GetCustomerCount();
            return Ok(response);
        }
    }
}
