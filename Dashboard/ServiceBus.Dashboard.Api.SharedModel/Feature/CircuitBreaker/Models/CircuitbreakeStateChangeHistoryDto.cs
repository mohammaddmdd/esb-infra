using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.CircuitBreaker.Models
{
    public class CircuitbreakeStateChangeHistoryDto
    {
        public int Id { get; set; }
        public string CircuitState { get; set; }
        public string CircuitBreaker { get; set; }
        public string CircuiteId { get; set; }
        public DateTime LastChangeState { get; set; }
        public string ReporterNodeId { get; set; }
        public string FailureCode { get; set; }
        public string FailureContent { get; set; }
        public CircuitBreakerStateChanger circuitBreakerStateChanger { get; set; }
    }
}
