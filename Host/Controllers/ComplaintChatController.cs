using Application.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
 
namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintChatController(IComplaintChatService complaintChatService) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> LoadAllMessages([FromQuery]Guid complaintId)
        {
            var messages = await complaintChatService.GetComplaintChats(complaintId);
            return Ok(messages);
        }
    }
}
