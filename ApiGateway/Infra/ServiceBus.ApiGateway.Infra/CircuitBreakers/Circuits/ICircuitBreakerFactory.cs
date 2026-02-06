using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits
{
    public interface ICircuitBreakerFactory
    {
        ICircuitBreaker Create(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config , LogState? logState);
        ICircuitBreaker ConvertFromCache(CircuiteCacheTemplate cacheTemplate, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config, LogState? logState);
    }
}

