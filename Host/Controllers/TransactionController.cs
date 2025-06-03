using System.Threading.Tasks;
using Application.Dto;
using Application.Interfaces.Service;
using Application.Paging;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(ITransactionService transactionService) : ControllerBase
    {
        [Authorize(Roles = "App_Customer")]
        [HttpPost("",Name = "Make Transaction")]
        [EnableRateLimiting("Fixed")]
        public async Task<IActionResult> MakeTransaction([FromBody] CreateTransactionModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var transaction = await transactionService.MakeTransaction(model);
            if (transaction == null || transaction.Data is null)
            {
                return BadRequest(transaction);
            }
            return Ok(transaction);
        }

        [Authorize]
        [HttpGet("{accountId}", Name = "Get A Transaction By Id")]
        public async Task<IActionResult> GetTransactionById([FromRoute] Guid accountId,[FromQuery]Guid transactionId)
        {
            var transaction = await transactionService.GetTransaction(transactionId,accountId);
            if (transaction == null || transaction.Data is null)
            {
                return BadRequest(transaction);
            }
            return Ok(transaction);
        }

        [Authorize]
        [HttpGet("", Name = "Get A Transaction By Reference Number")]
        public async Task<IActionResult> GetTransactionById([FromQuery] Guid accountId, [FromQuery] string referenceNo)
        {
            var transaction = await transactionService.GetTransaction(referenceNo, accountId);
            if (transaction == null || transaction.Data is null)
            {
                return BadRequest(transaction);
            }
            return Ok(transaction);
        }

        [Authorize]
        [HttpGet("accountId/request/paging",Name = "Get All Transactions")]
        public async Task<IActionResult> GetTransactions([FromQuery]Guid accountId, [FromQuery] PageRequest request, [FromQuery]bool usePaging)
        {
            if (!usePaging)
            {
                var transactions = await transactionService.GetTransactions(accountId);
                if (transactions == null || transactions.Data is null)
                {
                    return BadRequest(transactions);
                }
                return Ok(transactions);
            }
            var pagedTransactions = await transactionService.GetTransactions(accountId,request);
            if (pagedTransactions == null || pagedTransactions.Data is null)
            {
                return BadRequest(pagedTransactions);
            }
            return Ok(pagedTransactions);
        }


        [Authorize]
        [HttpGet("accountId/", Name = "Get All Failed Transactions")]
        public async Task<IActionResult> GetFailedTransactions([FromQuery] Guid accountId, [FromQuery] PageRequest request, [FromQuery] bool usePaging)
        {
            if (!usePaging)
            {
                var transactions = await transactionService.GetFailedTransactions(accountId);
                if (transactions == null || transactions.Data is null)
                {
                    return BadRequest(transactions);
                }
                return Ok(transactions);
            }
            var pagedTransactions = await transactionService.GetFailedTransactions(accountId, request);
            if (pagedTransactions == null || pagedTransactions.Data is null)
            {
                return BadRequest(pagedTransactions);
            }
            return Ok(pagedTransactions);
        }


        [Authorize]
        [HttpGet("accountId/usePaging", Name = "Get All Successful Transactions")]
        public async Task<IActionResult> GetSuccessfulTransactions([FromQuery] Guid accountId, [FromQuery] PageRequest request, [FromQuery] bool usePaging)
        {
            if (!usePaging)
            {
                var transactions = await transactionService.GetSuccessfulTransactions(accountId);
                if (transactions == null || transactions.Data is null)
                {
                    return BadRequest(transactions);
                }
                return Ok(transactions);
            }
            var pagedTransactions = await transactionService.GetSuccessfulTransactions(accountId, request);
            if (pagedTransactions == null || pagedTransactions.Data is null)
            {
                return BadRequest(pagedTransactions);
            }
            return Ok(pagedTransactions);
        }


        [Authorize(Roles = "App_Customer")]
        [HttpPost("{pin:int}", Name = "Fund Account")]
        public async Task<IActionResult> FundAccount([FromQuery]decimal amount, [FromQuery] string accountNumber, [FromRoute] int pin)
        {
            var transaction = await transactionService.FundAccount(amount, accountNumber, pin);
            if (transaction == null || transaction.Data is null)
            {
                return BadRequest(transaction);
            }
            return Ok(transaction);
        }


        [Authorize]
        [HttpDelete("accountId", Name = "Delete Transaction")]
        public async Task<IActionResult> DeleteTransaction([FromQuery] string referenceNumber, [FromQuery]Guid accountId)
        {
            var transaction = await transactionService.DeleteTransaction(referenceNumber, accountId);
            if (!transaction)
            {
                return BadRequest("Reference Number Not Found");
            }
            return Ok("Transaction Deleted Successfully");
        }


        [Authorize]
        [EnableRateLimiting("Fixed")]
        [HttpGet("accountNumber", Name = "Check Balance")]
        public async Task<IActionResult> CheckBalance([FromQuery] string accountNumber)
        {
            var transaction =  await transactionService.CheckBalance(accountNumber);
            if (transaction == null || transaction.Data is null)
            {
                return BadRequest(transaction);
            }
            return Ok(transaction);
        }

        [Authorize]
        [HttpGet("accountId/monthlydata")]
        public async Task<IActionResult> GetMonthlyData([FromQuery] Guid accountId)
        {
            var monthlyData = await transactionService.GetMonthlyData(accountId);
            if(ModelState.IsValid)
            {
                if(monthlyData is null || monthlyData.Data is null)
                {
                    return BadRequest(monthlyData);
                }
                return Ok(monthlyData);
            }
            return BadRequest(ModelState);
        }

        [Authorize(Policy = "RequireAdmin")]
        [HttpGet("get-Total-Transactions")]
        public async Task<IActionResult> GetTotalTransactions()
        {
            var amount = await transactionService.TotalTransactions();
            return Ok(amount);
        }

        [Authorize(Roles = "Admin,App_BankOfficer")]
        [HttpGet("Total-Bank-Amount")]
        public async Task<IActionResult> GetBankTransactions([FromQuery]Guid bankId)
        {
            var amount = await transactionService.TotalTransactionsInABank(bankId);
            return Ok(amount);
        }

        [Authorize(Policy = "RequireAdmin"), HttpGet("recent-transactions")]
        public async Task<IActionResult> GetRecentTransactions()
        {
            var transactions = await transactionService.GetRecentTransactions();
            return Ok(transactions);
        }

        [Authorize(Policy = "RequireAdmin"), HttpGet("All-Trans")]
        public async Task<IActionResult> GetAllTransactions([FromQuery]PageRequest request)
        {
            var transactions = await transactionService.GetAllTransactions(request);
            return Ok(transactions);
        }

        [Authorize(Policy = "RequireAdmin"), HttpGet("All-Transactions")]
        public async Task<IActionResult> GetTransactions()
        {
            var transactions = await transactionService.GetAllTransactions();
            return Ok(transactions);
        }
        [Authorize(Roles = "App_BankOfficer"), HttpGet("All-Bank-Transactions")]
        public async Task<IActionResult> GetTransactions([FromQuery] Guid bankId, [FromQuery] PageRequest request)
        {
            var transactions = await transactionService.GetAllTransactions(request,bankId);
            return Ok(transactions);
        }


    }
}
