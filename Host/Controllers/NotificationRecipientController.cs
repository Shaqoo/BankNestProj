using System.Threading.Tasks;
using Application.Interfaces.Service;
using Application.Paging;
using Application.Service;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationRecipientController(INotificationRecipientService notificationRecipientService) : ControllerBase
    {
        [Authorize]
        [HttpGet("")]
        public async Task<IActionResult> GetNotifications([FromQuery]Guid userId, [FromQuery]PageRequest request, [FromQuery] bool usePaging)
        {
            if (!usePaging)
            {
                var notifications = await notificationRecipientService.GetNotifications(userId);
                if (notifications == null || notifications.Data == null)
                {
                    return BadRequest(notifications);
                }
                return Ok(notifications);
            }
            var pagedNotifications = await notificationRecipientService.GetNotifications(userId, request);
            if (pagedNotifications == null || pagedNotifications.Data == null)
            {
                return BadRequest(pagedNotifications);
            }
            return Ok(pagedNotifications);
        }


        [Authorize]
        [HttpPost("notificationId/userId")]
        public async Task<IActionResult> MarkAsRead([FromQuery
            ]Guid notificationId, [FromQuery] Guid userId)
        {
            var notification = await notificationRecipientService.MarkAsRead(notificationId, userId);
            if(notification == null || notification.Data == null)
            {
                return BadRequest(notification);
            }
            return Ok(notification);
        }


        [Authorize]
        [HttpGet("notificationId/userId")]
        public async Task<IActionResult> GetNotification([FromQuery] Guid notificationId, [FromQuery] Guid userId)
        {
            var notification = await notificationRecipientService.GetNotification(notificationId, userId);
            if (notification == null || notification.Data == null)
            {
                return BadRequest(notification);
            }
            return Ok(notification);
        }


        [Authorize]
        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetUnReadNotifications([FromRoute] Guid userId, [FromQuery] PageRequest request, [FromQuery] bool usePaging)
        {
            if (!usePaging)
            {
                var notifications = await notificationRecipientService.GetUnreadNotifications(userId);
                if (notifications == null || notifications.Data == null)
                {
                    return BadRequest(notifications);
                }
                return Ok(notifications);
            }
            var pagedNotifications = await notificationRecipientService.GetUnreadNotifications(userId, request);
            if (pagedNotifications == null || pagedNotifications.Data == null)
            {
                return BadRequest(pagedNotifications);
            }
            return Ok(pagedNotifications);
        }

        [Authorize]
        [HttpPut("Mark-All-As-Read")]
        public async Task<IActionResult> MarkAllAsRead([FromQuery] Guid userId)
        {
            var response = await notificationRecipientService.MarkAllAsRead(userId);
            return Ok(response);
        }
    }
}
