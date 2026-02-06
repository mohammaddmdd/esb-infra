using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events
{
    public class CircuiteHalfOpened : CircuiteEvents
    {
        public CircuiteHalfOpened(ApiCircuitBreaker circuitBreaker)
            : base(circuitBreaker) { }
    }
}
