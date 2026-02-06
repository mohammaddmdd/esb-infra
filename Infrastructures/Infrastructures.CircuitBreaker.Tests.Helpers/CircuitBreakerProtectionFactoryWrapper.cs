using FakeItEasy;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerProtectionFactoryWrapper : CircuitBreakerProtectionFactory
    {
        private string _failureCode = "505";
        public CircuitBreakerProtectionFactoryWrapper
            (ICircuitBreakerContainer circuitBreakerContainer,
            ILogger<CircuitBreakerProtectionSterategy> logger,
            ICircuitBreakerConfigableLoggerFactory configableFactory, string failureCode) 
            : base(circuitBreakerContainer, logger, configableFactory, A.Fake<ILogger<CircuitBreakerProtectionFactory>>())
        {
            _failureCode = failureCode;
        }

        public override string GetConfigCodes()
        {
            return _failureCode;
        }

        public override ICircuitBreakerConfigableLogger CreateConfiggableLoggerForProtectionSterategy()
        {
            return A.Fake<ICircuitBreakerConfigableLogger>();
        }

        public override ICircuitBreakerConfigableLogger CreateConfigableLogger()
        {
            return A.Fake<ICircuitBreakerConfigableLogger>();
        }
    }

}
