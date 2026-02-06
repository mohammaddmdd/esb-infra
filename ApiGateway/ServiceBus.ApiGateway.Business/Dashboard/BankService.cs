using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class BankService : IBankService
    {
        private readonly BaseContext context;
        private readonly ILogger<BankService> _logger;

        public BankService(BaseContext context, ILogger<BankService> logger)
        {
            this.context = context;
            _logger = logger;
        }

        public async Task<List<Bank>> GetBanksAsync()
        {
            _logger.LogInformation($"{nameof(GetBanksAsync)} started");

            try
            {
                var banks = await context.Banks.ToListAsync();

                if (banks != null && banks.Any())
                    _logger.LogInformation($"{nameof(GetBanksAsync)} completed successfully, Total Banks: {banks.Count}");

                return banks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in {nameof(GetBanksAsync)}");
                throw;
            }
        }

    }
}