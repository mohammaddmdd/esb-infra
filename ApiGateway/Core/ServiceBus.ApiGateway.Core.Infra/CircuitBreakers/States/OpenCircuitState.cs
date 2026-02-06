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
    public class OpenCircuitState : ICircuitState
    {
        #region properties & constructors
        private DateTime _intervalStartTime;
        private readonly IClock _clock;
        private ApiCircuitBreaker _circuitBreaker;
        private readonly ILogger _logger;
        private ICircuitBreakerConfigableLogger _configableLogger;
        public IEventPublisher EventPublisher { get; private set; }

        public OpenCircuitState(ApiCircuitBreaker circuitBreaker, IClock clock, IEventPublisher eventPublisher,
            ILogger logger, ICircuitBreakerConfigableLogger configableLogger)
        {
            _clock = clock;
            _circuitBreaker = circuitBreaker;
            ResetInterval();
            _circuitBreaker.CircuitState = this;
            EventPublisher = eventPublisher;
            _logger = logger;
            _configableLogger = configableLogger;
            EventPublisher.Publish(new CircuiteOpened(circuitBreaker));
            _logger.LogWarning($"event raise as circuite opened. cbId : {_circuitBreaker.Id}.");

        }
        public OpenCircuitState(DateTime interval, IClock clock, IEventPublisher eventPublisher,
            ILogger logger, ICircuitBreakerConfigableLogger configableLogger)
        {
            _clock = clock;
            EventPublisher = eventPublisher;
            _intervalStartTime = interval;
            _logger = logger;
            _configableLogger = configableLogger;
            _logger.LogWarning($"opene state imported from cache. interval : {interval}");

        }
        #endregion

        public ICircuitState Gaurd(Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphore = null)
        {
            _configableLogger.LogTrace($"Gaurd is called. cbId : {_circuitBreaker.Id} interval : {_intervalStartTime}");

            if (!IsIntervalTimePassed(intervalLastUpdateTime, semaphore))
            {
                _logger.LogWithState($"cb is still in open state. interval not passed yet. cbId : {_circuitBreaker.Id}, interval : {_intervalStartTime}, Now : {_clock.Now}" , (LogState)_circuitBreaker.LogState);
                throw new CircuitIsOpenException(_circuitBreaker.Id);
            }

            _circuitBreaker.LastUpdateDateTime = _clock.Now;
            var state = new HalfOpenCircuitState(EventPublisher, _clock, _circuitBreaker, _logger, _configableLogger);
            _logger.LogDebug($"interval passed. event raised to change state as halfOpen. cbId : {_circuitBreaker.Id}, interval : {_intervalStartTime}, Now : {_clock.Now}");
            return state;
        }

        public ICircuitState Succed()
        {
            _logger.LogWithState($"Succed is called. NOT supported action! cbId : {_circuitBreaker.Id}", (LogState)_circuitBreaker.LogState);
            throw new NotSupportedException();
        }

        public ICircuitState Trip()
        {
            _logger.LogWithState($"Trip is called. NOT supported action! cbId : {_circuitBreaker.Id}, brokenMediator : {_circuitBreaker.BrokenMediator}", (LogState)_circuitBreaker.LogState);
            throw new NotSupportedException();
        }

        public string GetSummaryForCache()
        {
            return new
            {
                Interval = _intervalStartTime
            }.ToJson();
        }

        public string GetSummaryForHistory()
        {
            return $"CurrentState: Open - interval start at:{_intervalStartTime}";
        }
        public void SetCircuit(ICircuitBreaker circuit)
        {
            _circuitBreaker = (ApiCircuitBreaker)circuit;
        }

        private void ResetInterval()
        {
            _intervalStartTime = _clock.Now;
        }

        private bool IsIntervalTimePassed(Dictionary<string, DateTime> intervalLastUpdateTime, Semaphore semaphore)
        {
            var interval = _intervalStartTime.AddSeconds(_circuitBreaker.TimeToWaitToChangeStateAsHalfOpenInSeconds);
            if (interval > _clock.Now)
                return false;

            return CuncurrencyGaurd(intervalLastUpdateTime, semaphore, interval);
           
        }

        public virtual bool CuncurrencyGaurd(Dictionary<string, DateTime> intervalLastUpdateTime, Semaphore semaphore, DateTime interval)
        {
            if (intervalLastUpdateTime == null || semaphore == null)
                return true;

            var exist = intervalLastUpdateTime.ContainsKey(_circuitBreaker.Id);

            if (exist)
            {
                if (intervalLastUpdateTime[_circuitBreaker.Id] >= interval)
                    return false;

                semaphore.WaitOne();
                if (intervalLastUpdateTime[_circuitBreaker.Id] >= interval)
                {
                    semaphore.Release();
                    return false;
                }
                intervalLastUpdateTime[_circuitBreaker.Id] = interval;
                semaphore.Release();
                return true;
            }
            else
            {
                semaphore.WaitOne();
                if (intervalLastUpdateTime.ContainsKey(_circuitBreaker.Id))
                {
                    semaphore.Release();
                    return false;
                }

                intervalLastUpdateTime.Add(_circuitBreaker.Id, interval);
                semaphore.Release();
                return true;

            }
        }
    }
}
