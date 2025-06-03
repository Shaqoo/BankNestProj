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
    public class NotificationController(INotificationService notificationService) : ControllerBase
    {
        [Authorize(Policy = "RequireAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateNotifcation([FromBody] CreateNotificationModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var notification = await notificationService.AddNotification(model);
            if (notification == null || notification.Data == null)
            {
                return BadRequest(notification);
            }
            return Ok(notification);
        }

        [Authorize]
        [HttpGet("guid:notificationId")]
        public async Task<IActionResult> GetNotification([FromRoute] Guid notificationId)
        {
            var notification = await notificationService.GetNotification(notificationId);
            if (notification == null || notification.Data == null)
            {
                return BadRequest(notification);
            }
            return Ok(notification);
        }
    }
}
