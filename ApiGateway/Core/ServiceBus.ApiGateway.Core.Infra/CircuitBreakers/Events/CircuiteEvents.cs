using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events
{
    public abstract class CircuiteEvents : IEvent
    {
        public ApiCircuitBreaker CircuitBreaker { get; private set; }

        protected CircuiteEvents(ApiCircuitBreaker circuitBreaker)
        {
            CircuitBreaker = circuitBreaker;
        }
    }

}
