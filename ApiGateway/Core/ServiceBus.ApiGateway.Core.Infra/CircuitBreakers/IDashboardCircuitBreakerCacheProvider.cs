using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public interface IDashboardCircuitBreakerCacheProvider
    {
        Task<ICircuitBreaker> GetDashboard(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config);
        //Task AddOrUpdateDashboard(ApiCircuitBreaker ciruit);
        Task RemoveDashboard(string ciruitId);
    }
}

