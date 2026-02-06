using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace Infrastructures.CircuitBreaker.CacheProvider
{
    public interface ICircuitBreakerCacheProvider
    {
        Task<ICircuitBreaker> Get(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config , LogState? logState);
        Task AddOrUpdate(ApiCircuitBreaker ciruit);
        Task Remove(string ciruitId);
    }
}