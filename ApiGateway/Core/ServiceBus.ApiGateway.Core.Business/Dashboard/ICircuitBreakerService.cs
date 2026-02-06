using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ICircuitBreakerService
    {
        Task<List<CurrentCircuitBreakerState>> GetCurrentCircuitBreakerStateListAsync();
        Task<List<CircuitbreakeStateChangeHistory>> GetCircuitbreakeStateChangeHistoryListAsync();
        Task<string> GetCircuitbreakeStateChangeHistoryAsync(int id);
        Task CloseCircuitManually(string circuitId);
        Task<List<CircuitbreakeStateChangeHistory>> GetHistoryItemsAsync(DateTime fromDate, DateTime toDate);

        //Task OpenCircuitManually(ApiCircuitBreaker circuit);
    }
}
