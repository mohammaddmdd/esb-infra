using FakeItEasy;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Log;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerFactoryWrapper : CircuitBreakerFactory
    {
        private CircuitBreakerConfigurations _configurations;
        public CircuitBreakerFactoryWrapper(CircuitBreakerConfigurations configurations, IEventPublisher eventPublisher, IClock clock)
            : base( eventPublisher, clock, A.Fake<CurrentNodeIdProvider>(),
                  A.Fake<ILogger<CircuitBreakerFactory>>(), A.Fake<ILogger<ApiCircuitBreaker>>(),
                   A.Fake<ICircuitBreakerConfigableLoggerFactory>()) 
        { _configurations = configurations; }

        public ICircuitBreaker Create(string id)
        {
            return CreateWrapper(id);
        }

        private CircuitBreakerWrapper CreateWrapper(string id)
        {
            return new CircuitBreakerWrapper(id, _configurations, _clock, _eventPublisher);
        }
        public void CreateInStateAsOpen(string id)
        {
            var circuit = CreateWrapper(id);
            circuit.SetStateAsOpen();
        }

        public void CreateInStateAsHalfOpen(string id)
        {
            var circuit = CreateWrapper(id);
            circuit.SetStateAsHalfOpen();
        }

        public override ICircuitBreakerConfigableLogger CreateConfigableLogger()
        {
            return A.Fake<ICircuitBreakerConfigableLogger>();
        }
        
        public override ICircuitBreakerConfigableLogger GetConfiggableLoggerForCircuitBreaker()
        {
            return A.Fake<ICircuitBreakerConfigableLogger>();
        }

    }
}
