using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Application.Service
{
    public class LoanPenaltyService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<LoanPenaltyService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromHours(24); // Daily

        public LoanPenaltyService(IServiceScopeFactory scopeFactory, ILogger<LoanPenaltyService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }
      

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var loanService = scope.ServiceProvider.GetRequiredService<Interfaces.Service.ILoanService>();

                try
                {
                    _logger.LogInformation("Running loan penalty service...");
                    await loanService.ApplyLateRepaymentPenalties();
                    _logger.LogInformation("Loan penalty service completed.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error applying loan penalties.");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }
    }

}
