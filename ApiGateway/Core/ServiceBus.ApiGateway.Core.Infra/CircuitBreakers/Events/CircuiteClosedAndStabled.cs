using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events
{
    public class CircuiteClosedAndStabled : CircuiteEvents
    {
        public CircuiteClosedAndStabled(ApiCircuitBreaker circuitBreaker)
            : base(circuitBreaker) { }
    }
}
