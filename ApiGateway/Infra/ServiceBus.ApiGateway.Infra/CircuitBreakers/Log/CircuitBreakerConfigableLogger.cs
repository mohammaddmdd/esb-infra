using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Log
{
    public class CircuitBreakerConfigableLogger<T> : ICircuitBreakerConfigableLogger<T>
    {
        private readonly ILogger _logger;

        public CircuitBreakerConfigableLogger(ILogger<T> logger)
        {
            _logger = logger;
        }

        public void LogTrace(string content)
        {
            _logger.LogTrace(content);
        }
    }
}
