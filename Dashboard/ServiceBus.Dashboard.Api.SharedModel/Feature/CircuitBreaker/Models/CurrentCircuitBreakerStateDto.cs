using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.CircuitBreaker.Models
{
    public class CurrentCircuitBreakerStateDto
    {
        public int Id { get; set; }
        public string CircuitId { get; set; }
        public DateTime CreationDateTime { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public string BrokenMediator { get; set; }
        public string ReporterNodeId { get; set; }
        public string CircuitState { get; set; }
        public string FailureCode { get; set; }
        public string FailureContent { get; set; }
        public CircuitBreakerStateChanger circuitBreakerStateChanger { get; set; }
    }
}
