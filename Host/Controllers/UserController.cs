using Application.Dto;
using Application.Interfaces.Service;
using Infrastructures.Persistence.Repositories;
using Infrastructures.Persistence.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService,IAuthService authService) : ControllerBase
    {
        [HttpPost(Name = "Login User")]
        [EnableRateLimiting("Fixed")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await userService.Authenticate(model);
            if (user == null || user.Data is null)
            {
                return BadRequest(user);
            }
            if (user.Data.IsTwoFactorEnabled)
            {
                return Ok(new Result<UserDto?>
                {
                    Data = user.Data,
                    Message = user.Message,  
                    Status = true
                });
            }

            var result = new Result<string> { Data = authService.GenerateToken(user.Data), Message = user.Message, Status = user.Status };
            return Ok(result);
        }

        [HttpPost("verify-2fa", Name = "Verify 2FA Code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyTwoFactorModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await userService.VerifyCode(model);

            if (!result.Status || result.Data == null)
            {
                return BadRequest(result);
            }

            var token = authService.GenerateToken(result.Data);

            return Ok(new Result<string>
            {
                Data = token,
                Message = "You’ve Successfully Logged In",
                Status = true
            });
        }



        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string email, [FromQuery] string token)
        {
            var user = await userService.VerifyEmail(email,token);
            if(!user.Status)
            {
               return BadRequest(user);
            }

            return Ok(user);
        }
        [HttpPost("request-password-update")]
        public async Task<IActionResult> RequestPasswordUpdate([FromBody] string email)
        {
            var request = await userService.RequestPasswordUpdate(email);
            if (request.Data == null || request is null)
            {
                return BadRequest(request);
            }
            return Ok(request);
        }


        [EnableRateLimiting("Fixed")]
        [HttpPost("verify-password-update")]
        public async Task<IActionResult> VerifyPasswordUpdate([FromBody] PasswordResetDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
             var update = await userService.UpdatePassword(dto);
            if(update.Data == null || update is null )
            {
                return BadRequest(update);
            }
            return Ok(update);
        }



        [Authorize]
        [HttpGet("id", Name = "Get User By Id")]
        public async Task<IActionResult> GetUser([FromQuery] Guid id)
        {
            var user = await userService.GetUser(id);
            if(user is null || user.Data is null)
            {
                return BadRequest(user);
            }
            return Ok(user);
        }

        [Authorize]
        [HttpGet("email", Name = "Get User By Email")]
        public async Task<IActionResult> GetUserByEmail([FromQuery] string email)
        {
            var user = await userService.GetUser(email);
            if (user is null || user.Data is null)
            {
                return BadRequest(user);
            }
            return Ok(user);
        }

        [Authorize]
        [HttpGet("userName",Name = "Get User By UserName")]
        public async Task<IActionResult> GetUserByUserName([FromQuery] string userName)
        {
            var user = await userService.GetUserByUserName(userName);
            if (user is null || user.Data is null)
            {
                return BadRequest(user);
            }
            return Ok(user);
        }


        [Authorize(Policy = "RequireAdmin")]
        [HttpDelete("id",Name = "DeActivate User")]
        public async Task<IActionResult> GetUserByUserName([FromQuery] Guid id)
        {
            var user = await userService.DeActivateUser(id);
            if (!user)
            {
                return BadRequest(user);
            }
            return Ok(user);
        }

        [Authorize]
        [HttpGet("total-Users")]
        public async Task<IActionResult> TotalUsers()
        {
            var count = await userService.GetTotalUsers();
            return Ok(count);
        }
        [Authorize]
        [HttpGet("total-DeActivated-Users")]
        public async Task<IActionResult> TotalDeactivatedUsers()
        {
            var count = await userService.GetDeactivatedUser();
            return Ok(count);
        }

        [Authorize(Policy = "RequireAdmin")]
        [HttpPost("Mail")]
        public IActionResult SendCode(string email)
        {
            var response = userService.SendMessage(email);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin"), HttpGet("Get-Logs")]
        public async Task<IActionResult> GetLoginAttempts()
        {
            var logs = await userService.GetLogs();
            return Ok(logs);
        }

        [Authorize, HttpGet("Toggle-2FA")]
        public async Task<IActionResult> Toggle2FA([FromQuery] string email)
        {
            var logs = await userService.ToggleTwoFactor(email);
            if(logs == null)
            {
                return BadRequest(logs);
            }
            return Ok(logs);
        }
    }
}
