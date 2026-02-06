using Infrastructures.CircuitBreaker.Infra.Configs;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits
{
    public interface ICircuitBreakerConfigableLoggerFactory
    {
        ICircuitBreakerConfigableLogger GetInstance<TLogger, T>() where TLogger : ICircuitBreakerConfigableLogger<T>;
    }
}

