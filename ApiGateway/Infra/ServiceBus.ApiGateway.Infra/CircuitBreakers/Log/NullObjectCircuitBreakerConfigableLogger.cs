using Infrastructures.CircuitBreaker.Infra.Configs;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Log
{
    public class NullObjectCircuitBreakerConfigableLogger : ICircuitBreakerConfigableLogger
    {
        public void LogTrace(string content) { }

    }
}
