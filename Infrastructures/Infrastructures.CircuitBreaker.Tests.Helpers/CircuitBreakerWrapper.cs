using FakeItEasy;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerWrapper : ApiCircuitBreaker
    {
        public CircuitBreakerConfigurations Configurations { get; set; }
        public IEventPublisher EventPublisher { get; private set; }
        private readonly IClock _clock;

        public CircuitBreakerWrapper(string id, CircuitBreakerConfigurations Configurations, IClock clock, IEventPublisher eventPublisher)
           : base(id, clock, eventPublisher, A.Fake<CurrentNodeIdProvider>(), Configurations.FailureTreshhold, 
                 Configurations.TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds, A.Fake<ILogger<ApiCircuitBreaker>>(),
                A.Fake<ICircuitBreakerConfigableLogger<ApiCircuitBreaker>>())
        {
            EventPublisher = eventPublisher;
            _clock = clock;
        }

        public void SetStateAsOpen()
        {
            CircuitState = new OpenCircuitState(this, _clock, EventPublisher, 
                A.Fake<ILogger<ApiCircuitBreaker>>(), A.Fake<ICircuitBreakerConfigableLogger<ApiCircuitBreaker>>());
        }

        public void SetStateAsHalfOpen()
        {
            CircuitState = new HalfOpenCircuitState(EventPublisher, _clock, this,
                A.Fake<ILogger<ApiCircuitBreaker>>(), A.Fake<ICircuitBreakerConfigableLogger<ApiCircuitBreaker>>());
        }

        public void SetStateAsClosedWithFailure()
        {
            CircuitState = new WrapperClosedCircuitState(this, EventPublisher, _clock);

        }
    }
}
