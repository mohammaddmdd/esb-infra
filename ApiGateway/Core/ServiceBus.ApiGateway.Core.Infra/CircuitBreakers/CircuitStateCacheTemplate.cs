using System;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public class CircuitStateCacheTemplate
    {
        public int FailureCount { get; set; }
        public DateTime Interval { get; set; }
    }
}

