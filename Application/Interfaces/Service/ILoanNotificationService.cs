using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Service
{
    public interface ILoanNotificationService
    {
        Task NotifyRepaymentAsync(Guid accountId, decimal amount);
        Task NotifyPenaltyAsync(Guid accountId, decimal amount, string message);
    }
}
