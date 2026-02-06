using SharedLibrary_Temp;
using Microsoft.Extensions.Logging;
using Infrastructures.CircuitBreaker.Infra.Configs;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits
{
    public class ApiCircuitBreaker : ICircuitBreaker
    {
        private readonly ILogger _logger;
        private readonly ICircuitBreakerConfigableLogger _configableLog;

        public string Id { get; protected set; }
        public DateTime LastUpdateDateTime { get; set; }
        public string ReporterNodeId { get; set; }
        public int FailureTreshholdOnClosedState { get; protected set; }
        public int TimeToWaitToChangeStateAsHalfOpenInSeconds { get; protected set; }
        public DateTime CreationDateTime { get; protected set; }
        public string BrokenMediator { get; protected set; } = string.Empty;
        public int LogState { get; set; }
        public string ReqId { get; set; }
        public string FailureCode { get; set; }
        public string FailureContent { get; set; }
        public bool UseConnectionPool { get; set; }
        public ICircuitState CircuitState { get; set; }
        public CircuitBreakerStateChanger CircuitBreakerStateChanger { get; protected set; }
        private readonly IClock _clock;
        private readonly IEventPublisher _eventPublisher;


        public ApiCircuitBreaker(string id, DateTime creationDateTime, DateTime lastUpdateDateTime,
            string reporterNodeId, 
            string brokenMediator, ICircuitState state, IClock clock, IEventPublisher eventPublisher,
            int timeToWaitToChangeStateAsHalfOpenInSeconds, int failureTreshholdOnClosedState,
            CircuitBreakerStateChanger circuitBreakerStateChanger, ILogger<ApiCircuitBreaker> logger,
            ICircuitBreakerConfigableLogger configableLog)
        {
            Id = id;
            FailureTreshholdOnClosedState = failureTreshholdOnClosedState;
            TimeToWaitToChangeStateAsHalfOpenInSeconds = timeToWaitToChangeStateAsHalfOpenInSeconds;
            CreationDateTime = creationDateTime;
            LastUpdateDateTime = lastUpdateDateTime;
            ReporterNodeId = reporterNodeId;
            BrokenMediator = brokenMediator;
            CircuitState = state;
            CircuitBreakerStateChanger = circuitBreakerStateChanger;
            _clock = clock;
            _eventPublisher = eventPublisher;
            _logger = logger;
            _configableLog = configableLog;
            _configableLog.LogTrace($"cbId: {Id} - imported from cache.");
        }

        public ApiCircuitBreaker(string id, IClock clock, IEventPublisher eventPublisher,
        CurrentNodeIdProvider currentNodeIdProvider, int failureTreshhold,
        int timeToWaitToSwitchFromOpenStateToHalfOpenInSeconds, ILogger<ApiCircuitBreaker> logger,
         ICircuitBreakerConfigableLogger configableLog)
        {
            Id = id;
            FailureTreshholdOnClosedState = failureTreshhold;
            TimeToWaitToChangeStateAsHalfOpenInSeconds = timeToWaitToSwitchFromOpenStateToHalfOpenInSeconds;
            CreationDateTime = clock.Now;
            LastUpdateDateTime = CreationDateTime;
            ReporterNodeId = currentNodeIdProvider.CurrentNodeId;
            CircuitBreakerStateChanger = CircuitBreakerStateChanger.Automated;
            _logger = logger;
            _configableLog = configableLog;

            CircuitState = new ClosedCircuitState(this, eventPublisher, clock, _logger, _configableLog);

            _configableLog.LogTrace($"cbId: {Id} - created.");

        }

        public void Gaurd(Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphore = null)
        {
            _configableLog.LogTrace($"cbId: {Id} - Gaurd is called.");
            CircuitState = CircuitState.Gaurd(intervalLastUpdateTime, semaphore);
            _configableLog.LogTrace($"cbId: {Id} - Gaurd is finished.");
        }

        public void Succed()
        {
            _configableLog.LogTrace($"cbId: {Id} - Succed is called.");
            CircuitState = CircuitState.Succed();
            _configableLog.LogTrace($"cbId: {Id} - Succed is finished.");
        }
        public void Trip(string brokenMediator = "")
        {
            _configableLog.LogTrace($"cbId: {Id} - Trip is called. brokenMediator : {brokenMediator}");
            BrokenMediator = brokenMediator;
            CircuitState = CircuitState.Trip();
            _configableLog.LogTrace($"cbId: {Id} - Trip is finished.");
        }

        public void SetStateAsClosedManually(string userId)
        {
            CircuitBreakerStateChanger = CircuitBreakerStateChanger.Manual;
            ReporterNodeId = userId;
            CircuitState = new ClosedCircuitState(this, _eventPublisher, _clock, _logger, _configableLog);
        }

        public string GetSummary()
        {
            return new
            {
                SateDetailes = CircuitState.GetSummaryForHistory(),
                BrokenMediator,
                CreationDateTime,
                LastUpdateDateTime,
            }.ToSafeJson();
        }

    }
}

