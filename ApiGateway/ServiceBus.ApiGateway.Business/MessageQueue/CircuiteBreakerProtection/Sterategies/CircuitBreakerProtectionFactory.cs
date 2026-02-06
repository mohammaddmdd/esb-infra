using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using System;

namespace ServiceBus.ApiGateway.Business.MessageQueue
{
    public class CircuitBreakerProtectionFactory : ICircuitBreakerProtectionSterateyFactory, IApiCircuitBreakerProtectorFactory
    {
        #region properties & constructors
        private readonly ICircuitBreakerContainer _circuitBreakerContainer;
        private readonly ILogger<CircuitBreakerProtectionSterategy> _loggerForProtectionSterategy;
        private readonly ILogger<CircuitBreakerProtectionFactory> _logger;
        private readonly ICircuitBreakerConfigableLoggerFactory _configableLoggerFactory;

        public CircuitBreakerProtectionFactory(ICircuitBreakerContainer circuitBreakerContainer,
            ILogger<CircuitBreakerProtectionSterategy> loggerForProtectionSterategy, ICircuitBreakerConfigableLoggerFactory configableLoggerFactory,
            ILogger<CircuitBreakerProtectionFactory> logger)
        {
            _circuitBreakerContainer = circuitBreakerContainer;
            _loggerForProtectionSterategy = loggerForProtectionSterategy;
            _configableLoggerFactory = configableLoggerFactory;
            _logger = logger;
        }

        #endregion

        public ICircuitBreakerProtectionSteratey CreateCircuitBreakerProtectionSteratey()
        {
            return (ICircuitBreakerProtectionSteratey)Create();
        }

        public IApiCircuitBreakerProtector CreateApiCircuitBreakerProtector()
        {
            return (IApiCircuitBreakerProtector)Create();
        }

        private object Create()
        {
            var configaableLogger = CreateConfigableLogger();

            if (!SystemSettings.RequestManagerOptions.CircuitBreakerActivation)
            {
                _logger.LogTrace($"protection with cb is deactive.");
                return new NullObjectCircuitBreakerProtectionSteratey(CreateConfiggableLoggerForProtectionSterategy());
            }

            _logger.LogTrace($"protection with cb is active.");
            var config = new CircuitBreakerConfigurations()
            {
                Active = SystemSettings.RequestManagerOptions.CircuitBreakerActivation,
                FailureHttpStatusCodes = CircuitBreakerFailureHttpStatusCodeExtractor.Extract(GetConfigCodes()),
                FailureTreshhold = SystemSettings.RequestManagerOptions.CircuitBreakerFailureTreshhold,
                TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = SystemSettings.RequestManagerOptions.CircuitBreakeTimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds,
                UseConnectionPool = SystemSettings.RequestManagerOptions.CircuitBreakeUseConnectionPool
            };
            return new CircuitBreakerProtectionSterategy(
                _circuitBreakerContainer,
                config,
                _loggerForProtectionSterategy,
                CreateConfiggableLoggerForProtectionSterategy());
        }

        public virtual string GetConfigCodes()
        {
            return SystemSettings.RequestManagerOptions.CircuitBreakeFailureHttpStatusCodes;
        }

        public virtual ICircuitBreakerConfigableLogger CreateConfiggableLoggerForProtectionSterategy()
        {
            return _configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<CircuitBreakerProtectionSterategy>, CircuitBreakerProtectionSterategy>();
        }

        public virtual ICircuitBreakerConfigableLogger CreateConfigableLogger()
        {
            return _configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<CircuitBreakerProtectionFactory>, CircuitBreakerProtectionFactory>();
        }


    }
}

