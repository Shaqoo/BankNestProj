using Application.Interfaces.Service;
using Microsoft.AspNetCore.SignalR;

namespace Host.Hubs
{
    // In Host project:
    public class LoanNotificationService : ILoanNotificationService
    {
        private readonly IHubContext<LoanNotificationHub> _hubContext;

        public LoanNotificationService(IHubContext<LoanNotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }
        public async Task NotifyRepaymentAsync(Guid accountId, decimal amount)
        {
            await _hubContext.Clients.User(accountId.ToString())
                .SendAsync("RepaymentNotification", new
                {
                    amount,
                    message = "Your loan repayment was successful."
                });
        }


        public async Task NotifyPenaltyAsync(Guid accountId, decimal amount, string message)
        {
            await _hubContext.Clients.User(accountId.ToString())
                .SendAsync("PenaltyIssued", new
                {
                    amount,
                    message
                });
        }
    }

}
