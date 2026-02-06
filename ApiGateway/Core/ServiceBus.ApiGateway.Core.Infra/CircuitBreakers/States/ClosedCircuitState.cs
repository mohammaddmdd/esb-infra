using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using SharedLibrary_Temp;


namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States
{
    public class ClosedCircuitState : ICircuitState
    {
        #region properties & constructors
        public IEventPublisher EventPublisher { get; private set; }
        public int FailureCount { get; protected set; } = 0;
        private ApiCircuitBreaker _circuitBreaker;
        private readonly IClock _clock;
        private readonly ILogger _logger;
        private ICircuitBreakerConfigableLogger _configableLogger;

        public ClosedCircuitState(ApiCircuitBreaker circuitBreaker, IEventPublisher eventPublisher, IClock clock,
            ILogger logger, ICircuitBreakerConfigableLogger configableLogger)
        {
            _circuitBreaker = circuitBreaker;
            _circuitBreaker.CircuitState = this;
            EventPublisher = eventPublisher;
            _clock = clock;
            _logger = logger;
            _configableLogger = configableLogger;
            _configableLogger.LogTrace($"new closed state created. cid : {circuitBreaker.Id}, treshhold : {circuitBreaker.FailureTreshholdOnClosedState}");
        }

        public ClosedCircuitState(int failureCount, IEventPublisher eventPublisher, IClock clock,
            ILogger logger, ICircuitBreakerConfigableLogger configableLogger)
        {
            FailureCount = failureCount;
            EventPublisher = eventPublisher;
            _clock = clock;
            _logger = logger;
            _configableLogger = configableLogger;
            _configableLogger.LogTrace($"cached circuit state impored. failureCount : {failureCount}");
        }

        #endregion

        public ICircuitState Gaurd(Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphore = null)
        {
            _configableLogger.LogTrace($"Gaurd is called. cbId : {_circuitBreaker.Id} failureCount : {FailureCount}");
            return this;
        }

        public ICircuitState Succed()
        {
            _configableLogger.LogTrace($"Succed is called. cbId : {_circuitBreaker.Id} failureCount : {FailureCount}");

            _circuitBreaker.LastUpdateDateTime = _clock.Now;
            if (FailureCount != 0)
            {
                EventPublisher.Publish(new CircuiteClosedAndStabled(_circuitBreaker));
                _configableLogger.LogTrace($"Succed method finished. Event raised to remove cb from cache. cbId : {_circuitBreaker.Id} failureCount : {FailureCount}");
            }

            return this;
        }

        public ICircuitState Trip()
        {
            _circuitBreaker.LastUpdateDateTime = _clock.Now;
            FailureCount++;
            _logger.LogDebug($"Trip is called. cbId : {_circuitBreaker.Id} failureCount reached to : {FailureCount}");

            if (FailureCount >= _circuitBreaker.FailureTreshholdOnClosedState)
            {
                var state = new OpenCircuitState(_circuitBreaker, _clock, EventPublisher, _logger, _configableLogger);
                _logger.LogWarning($"cb reached to treshholed. event raised to change state as open. brokenMediator : {_circuitBreaker.BrokenMediator}, treshholed: {_circuitBreaker.FailureTreshholdOnClosedState}, cbId : {_circuitBreaker.Id} failureCount reached to : {FailureCount}");
                return state;
            }

            EventPublisher.Publish(new CircuiteClosedStateGoesInUnstableCondition(_circuitBreaker));
            _logger.LogWithState($"Trip is called. stableClosed cb goes in unstable condition. cbId : {_circuitBreaker.Id}, brokenMediator : {_circuitBreaker.BrokenMediator}, failureCount reached to : {FailureCount}", (LogState)_circuitBreaker.LogState);
            return this;

        }

        public string GetSummaryForHistory()
        {
            var currentState = FailureCount == 0 ? "StabledClosed" : "UnstableClosed";
            return $"CurrentState: {currentState} - FailureCount:{FailureCount}";
        }

        public string GetSummaryForCache()
        {
            return new
            {
                FailureCount
            }.ToJson();
        }
        public void SetCircuit(ICircuitBreaker circuit)
        {
            _circuitBreaker = (ApiCircuitBreaker)circuit;
        }
    }
}
