using Application.Dto;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace Host.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService loanService;

        public LoanController(ILoanService loanService)
        {
            this.loanService = loanService;
        }

        [HttpPost("apply")]
        public async Task<IActionResult> ApplyForLoan([FromBody] LoanCreateDto model)
        {
            var result = await loanService.ApplyForLoan(model);
            return result.Status ? Ok(result) : BadRequest(result);
        }

        [HttpGet("{loanId}")]
        public async Task<IActionResult> GetLoanById(Guid loanId)
        {
            var result = await loanService.GetLoanById(loanId);
            return result.Status ? Ok(result) : NotFound(result);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetLoansForCustomer(Guid customerId)
        {
            var result = await loanService.GetLoansForCustomer(customerId);
            return Ok(result);
        }

        [HttpPost("repay")]
        public async Task<IActionResult> MakeRepayment([FromBody] CreateLoanRepaymentModel model)
        {
            var result = await loanService.MakeLoanRepayment(model);
            return result.Status ? Ok(result) : BadRequest(result);
        }
        [HttpGet("PendingLoans")]
        public async Task<IActionResult> GetPendingLoans()
        {
            var loans = await loanService.GetPendingLoans();
            return Ok(loans);
        }
        [HttpGet("ApprovedLoans")]
        public async Task<IActionResult> GetApprovedLoans()
        {
            var loans = await loanService.GetApprovedLoans();
            return Ok(loans);
        }
        [HttpGet("RejectedLoans")]
        public async Task<IActionResult> GetRejectedLoans()
        {
            var loans = await loanService.GetRejectedLoans();
            return Ok(loans);
        }
        [HttpGet("{loanId}/repayments")]
        public async Task<IActionResult> GetRepayments(Guid loanId)
        {
            var result = await loanService.GetRepayments(loanId);
            return Ok(result);
        }

        [HttpGet("{loanId}/balance")]
        public async Task<IActionResult> GetOutstandingBalance(Guid loanId)
        {
            var result = await loanService.GetOutstandingBalance(loanId);
            return Ok(result);
        }

        [HttpPut("approve/{loanId}")]
        public async Task<IActionResult> ApproveLoan(Guid loanId)
        {
            var result = await loanService.ApproveLoan(loanId);
            return result.Status ? Ok(result) : BadRequest(result);
        }
        [HttpPut("reject/{loanId}")]
        public async Task<IActionResult> RejectLoan(Guid loanId)
        {
            var result = await loanService.RejectLoan(loanId);
            return result.Status ? Ok(result) : BadRequest(result);
        }

        [HttpPost("apply-penalties")]
        public async Task<IActionResult> ApplyLatePenalties()
        {
            var result = await loanService.ApplyLateRepaymentPenalties();
            return result.Status ? Ok(result) : BadRequest(result);
        }
    }

}
