using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events
{
    public class CircuiteClosedStateGoesInUnstableCondition : CircuiteEvents
    {
        public CircuiteClosedStateGoesInUnstableCondition(ApiCircuitBreaker circuitBreaker)
            : base(circuitBreaker) { }
    }
}
