using FakeItEasy;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    internal class WrapperClosedCircuitState : ClosedCircuitState
    {
        public WrapperClosedCircuitState(ApiCircuitBreaker circuitBreaker, IEventPublisher eventPublisher, IClock clock)
            : base(circuitBreaker, 
                  eventPublisher, 
                  clock, 
                  A.Fake<ILogger<ApiCircuitBreaker>>(),
                  A.Fake<ICircuitBreakerConfigableLogger<ApiCircuitBreaker>>()) 
                    { FailureCount = 1; }
    }
}
