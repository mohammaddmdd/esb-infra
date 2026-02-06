using System;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public class CircuiteCacheTemplate
    {
        public string Id { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public DateTime CreationDateTime { get; set; }
        public string ReporterNodeId { get; set; }
        public string CircuitState { get; set; }
        public string BrokenMediator { get; set; }
        public CircuitBreakerStateChanger circuitBreakerStateChanger { get; set; }
        // public long TimeNeededToRefreshCircuitInfoInMilliSeconds { get; set; }
    }
}

