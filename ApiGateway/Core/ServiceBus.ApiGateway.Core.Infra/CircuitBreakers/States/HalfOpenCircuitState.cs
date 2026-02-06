using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States
{
    public class HalfOpenCircuitState : ICircuitState
    {
        #region properties & constructors
        public IEventPublisher EventPublisher { get; private set; }
        private readonly IClock _clock;
        private ApiCircuitBreaker _circuitBreaker;
        private ILogger _logger;
        private ICircuitBreakerConfigableLogger _configableLogger;

        public HalfOpenCircuitState(IEventPublisher eventPublisher, IClock clock, ApiCircuitBreaker circuitBreaker,
            ILogger logger, ICircuitBreakerConfigableLogger configableLogger)
        {
            _clock = clock;
            _circuitBreaker = circuitBreaker;
            _circuitBreaker.CircuitState = this;
            EventPublisher = eventPublisher;
            _logger = logger;
            _configableLogger = configableLogger;
            _configableLogger.LogTrace($"halfOpen state is created. cbId : {_circuitBreaker.Id}");
            EventPublisher.Publish(new CircuiteHalfOpened(circuitBreaker));

        }

        public HalfOpenCircuitState(IEventPublisher eventPublisher, IClock clock,
            ILogger logger, ICircuitBreakerConfigableLogger configableLogger)
        {
            _clock = clock;
            EventPublisher = eventPublisher;
            _logger = logger;
            _configableLogger = configableLogger;
            _configableLogger.LogTrace($"halfOpen state is imported from cache.");
        }
        #endregion

        public ICircuitState Gaurd(Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphore = null)
        {
            _configableLogger.LogTrace($"Gaurd is called. cbId : {_circuitBreaker.Id}");
            return this;
        }

        public ICircuitState Succed()
        {
            _configableLogger.LogTrace($"Succed is called. cbId : {_circuitBreaker.Id}");

            _circuitBreaker.LastUpdateDateTime = _clock.Now;
            var state = new ClosedCircuitState(_circuitBreaker, EventPublisher, _clock, _logger, _configableLogger);
            _circuitBreaker.CircuitState = state;
            EventPublisher.Publish(new CircuiteClosedAndStabled(_circuitBreaker));

            _logger.LogDebug($"event raised to set state as closed and remove cb from cache and db. cbId : {_circuitBreaker.Id}");
            return state;
        }

        public ICircuitState Trip()
        {
            _logger.LogWithState($"Trip is called. cbId : {_circuitBreaker.Id}", (LogState)_circuitBreaker.LogState);
            _circuitBreaker.LastUpdateDateTime = _clock.Now;
            var state = new OpenCircuitState(_circuitBreaker, _clock, EventPublisher, _logger, _configableLogger);
            _logger.LogWarning($"event raised to set state as opend and add cb to cache and db. cbId : {_circuitBreaker.Id}, brokenMediator : {_circuitBreaker.BrokenMediator}");
            return state;
        }

        public string GetSummaryForHistory()
        {
            return string.Empty;
        }

        public string GetSummaryForCache()
        {
            return string.Empty;
        }
        public void SetCircuit(ICircuitBreaker circuit)
        {
            _circuitBreaker = (ApiCircuitBreaker)circuit;
        }
    }
}
