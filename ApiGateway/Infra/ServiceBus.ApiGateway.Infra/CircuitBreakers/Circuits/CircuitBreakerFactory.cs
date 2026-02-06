using Infrastructures.CircuitBreaker.Infra.Configs;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Log;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits
{
    public class CircuitBreakerFactory : ICircuitBreakerFactory
    {
        #region properties & constructors
        protected IClock _clock;
        protected readonly IEventPublisher _eventPublisher;
        private readonly CurrentNodeIdProvider _currentNodeIdProvider;
        private readonly ILogger _logger;
        private readonly ILogger<ApiCircuitBreaker> _apiCircuitBreakerLogger;
        private readonly ICircuitBreakerConfigableLoggerFactory _configableLoggerFactory;

        public CircuitBreakerFactory(IEventPublisher eventPublisher,
            IClock clock, CurrentNodeIdProvider currentNodeIdProvider, ILogger<CircuitBreakerFactory> logger,
             ILogger<ApiCircuitBreaker> apiCircuitBreakerLogger, ICircuitBreakerConfigableLoggerFactory configableLoggerFactory)
        {
            _eventPublisher = eventPublisher;
            _clock = clock;
            _currentNodeIdProvider = currentNodeIdProvider;
            _logger = logger;
            _apiCircuitBreakerLogger = apiCircuitBreakerLogger;
            _configableLoggerFactory = configableLoggerFactory;
        }
        #endregion

        public virtual ICircuitBreaker Create(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config, LogState? logState)
        {
            var configedLogger = CreateConfigableLogger();

            configedLogger.LogTrace($"try to create cb with id: {id}, timeToWaitInSeconds:{timeToWaitInSeconds}, treshhold:{treshhold}");
            var timeTowaite = timeToWaitInSeconds == 0 ? config.TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds : timeToWaitInSeconds;
            var closedStateTreshhold = treshhold == 0 ? config.FailureTreshhold : treshhold;

            var circuit = new ApiCircuitBreaker(id, _clock, _eventPublisher, _currentNodeIdProvider,
                closedStateTreshhold, timeTowaite, _apiCircuitBreakerLogger,
                GetConfiggableLoggerForCircuitBreaker());

            _logger.LogWithState($"cb created with id: {id}, decidedTimeToWaitInSeconds:{timeTowaite}, DecidedTreshhold:{closedStateTreshhold}" , logState);
            return circuit;

        }

        public virtual ICircuitBreaker ConvertFromCache(CircuiteCacheTemplate cacheTemplate, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config, LogState? logState)
        {
            var configedLogger = CreateConfigableLogger();
            try
            {
                configedLogger.LogTrace($"try to import cb from cache with: {cacheTemplate.Id}, state:{cacheTemplate.CircuitState}, timeToWaitInSeconds:{timeToWaitInSeconds}, treshhold:{treshhold}");

                var timeTowaite = timeToWaitInSeconds == 0 ? config.TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds : timeToWaitInSeconds;
                var closedStateTreshhold = treshhold == 0 ? config.FailureTreshhold : treshhold;

                var circuitConfigableLogger = GetConfiggableLoggerForCircuitBreaker();
                var state = ConvertToState(cacheTemplate.CircuitState, cacheTemplate.Id, circuitConfigableLogger);

                var circuit = new ApiCircuitBreaker(cacheTemplate.Id,
                    cacheTemplate.CreationDateTime,
                    cacheTemplate.LastUpdateDateTime,
                    // cacheTemplate.TimeNeededToRefreshCircuitInfoInMilliSeconds,
                    cacheTemplate.ReporterNodeId,
                    cacheTemplate.BrokenMediator,
                    state,
                    _clock,
                    _eventPublisher,
                    timeTowaite,
                    closedStateTreshhold,
                    cacheTemplate.circuitBreakerStateChanger,
                    _apiCircuitBreakerLogger,
                    circuitConfigableLogger);

                state.SetCircuit(circuit);
                _logger.LogWithState($"cb imported from cache with: {cacheTemplate.Id}, decidedTimeToWaitInSeconds:{timeTowaite}, decidedTreshhold:{closedStateTreshhold}", logState);
                return circuit;
            }
            catch (InvalidStateException ex)
            {
                _logger.LogError(ex, $"{ ex.Message}- Invalid circuite in Cache State with id:{ex.CircuitId} - stateVaue{ex.StateInJsonFormat}");
                return null;
            }
        }

        public virtual ICircuitBreakerConfigableLogger GetConfiggableLoggerForCircuitBreaker()
        {
            return _configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<ApiCircuitBreaker>, ApiCircuitBreaker>();
        }

        public virtual ICircuitBreakerConfigableLogger CreateConfigableLogger()
        {
            return _configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<CircuitBreakerFactory>, CircuitBreakerFactory>();

        }

        #region private methods
        private ICircuitState ConvertToState(string stateInJonFormatt, string id, ICircuitBreakerConfigableLogger configableLogger)
        {
            if (string.IsNullOrWhiteSpace(stateInJonFormatt))
                return new HalfOpenCircuitState(_eventPublisher, _clock, _apiCircuitBreakerLogger, configableLogger);

            var state = JsonConvert.DeserializeObject<CircuitStateCacheTemplate>(stateInJonFormatt);

            if (state == null)
                throw new InvalidStateException(id, stateInJonFormatt);

            if (state.FailureCount != 0)
                return new ClosedCircuitState(state.FailureCount, _eventPublisher, _clock, _apiCircuitBreakerLogger, configableLogger);

            if (state.Interval != DateTime.MinValue)
                return new OpenCircuitState(state.Interval, _clock, _eventPublisher, _apiCircuitBreakerLogger, configableLogger);

            throw new InvalidStateException(id, stateInJonFormatt);
        }
        #endregion

    }
}

