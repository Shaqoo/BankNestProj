using System.Threading.Tasks;
using Application.Dto;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintController(IComplaintService complaintService) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        [EnableRateLimiting("Fixed")]
        public async Task<IActionResult> LodgeComplaint([FromBody] CreateComplaintDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var complaint = await complaintService.LodgeComplaint(model);
            if (complaint == null || complaint.Data == null)
            {
                return BadRequest(complaint);
            }
            return Ok(complaint);
        }
        [Authorize]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllComplaintsByOfficer([FromQuery] Guid accountOfficerId)
        {
            var complaints = await complaintService.GetComplaintsByAnOfficer(accountOfficerId);
            return Ok(complaints);
        }

        [Authorize]
        [HttpPost("reply")]
        public async Task<IActionResult> ReplyComplaint([FromBody]ReplyComplaintDto model)
        {
            var complaint = await complaintService.ReplyComplaint(model.ComplaintId, model.accountOfficerId, model.Response);
            if (complaint == null || complaint.Data == null)
            {
                return BadRequest(complaint);
            }
            return Ok(complaint);
        }


        [Authorize]
        [HttpGet("id")]
        public async Task<IActionResult> GetComplaintById([FromQuery] Guid id)
        {
            var complaint = await complaintService.GetComplaint(id);
            if (complaint == null || complaint.Data == null)
            {
                return BadRequest(complaint);
            }
            return Ok(complaint);
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllComplaints([FromQuery] Guid accountId)
        {
            var complaint = await complaintService.GetComplaints(accountId);
            if (complaint == null || complaint.Data == null)
            {
                return BadRequest(complaint);
            }
            return Ok(complaint);
        }

        [Authorize]
        [HttpGet("get-complaintsCount")]
        public async Task<IActionResult> GetComplainsCount()
        {
            var count = await complaintService.GetComplaintsCount();
            return Ok(count);
        }
        [Authorize]
        [HttpGet("get-accountOfficer-Complaints")]
        public async Task<IActionResult> GetOfficersComplaintsCount([FromQuery] Guid accountOfficerId)
        {
            var count = await complaintService.GetComplaintCountByAnOfficer(accountOfficerId);
            return Ok(count);
        }

        [Authorize]
        [HttpGet("get-unRepliedComplaintsCount")]
        public async Task<IActionResult> GetUnRepliedCount()
        {
            var count = await complaintService.GetUnRepliedComplaintCount();
            return Ok(count);
        }

        [Authorize]
        [HttpGet("UnRepliedComplaintsByAnOfficer")]
        public async Task<IActionResult> GetOfficersUnRepliedComplaint([FromQuery] Guid accountOfficerId)
        {
            var count = await complaintService.GetUnRepliedComplaintCountByAnOfficer(accountOfficerId);
            return Ok(count);
        }
    }
}
