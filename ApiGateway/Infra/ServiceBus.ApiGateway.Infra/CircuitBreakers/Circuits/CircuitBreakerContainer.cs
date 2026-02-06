using Infrastructures.CircuitBreaker.CacheProvider;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using System.Collections.Concurrent;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits
{
    public class CircuitBreakerContainer : ICircuitBreakerContainer, IDisposable
    {
        #region properties & constructors
        protected ICircuitBreakerRepository CircuitBreakerRepository { get; set; }
        protected ICircuitBreakerCacheProvider CacheProvider { get; set; }
        private readonly ICircuitBreakerFactory _circuitBreakerFactory;
        private readonly IEventListener _listener;
        private readonly ILogger _logger;
        private readonly ICircuitBreakerConfigableLogger _configableLogger;
        protected readonly ConcurrentQueue<ApiCircuitBreaker> histories = new ConcurrentQueue<ApiCircuitBreaker>();
        private Timer _timer;

        public CircuitBreakerContainer(ICircuitBreakerFactory circuitBreakerFactory, IEventListener listener,
            ICircuitBreakerCacheProvider cacheProvider, ICircuitBreakerRepository circuitBreakerRepository,
            ILogger<CircuitBreakerContainer> logger, ICircuitBreakerConfigableLoggerFactory configableLoggerFactory)
        {
            _circuitBreakerFactory = circuitBreakerFactory;
            _listener = listener;
            CacheProvider = cacheProvider;
            CircuitBreakerRepository = circuitBreakerRepository;
            _logger = logger;
            _configableLogger = GetConfiableLogger(configableLoggerFactory);
            RegisterContainerToCircuitEvents();
            StartTimer();
        }

        #endregion

        public async Task<ICircuitBreaker> Get(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config , LogState? logState)
        {
            _configableLogger.LogTrace($"Try to get cb from cache with id :{id}");
            var cbFetchedFromCache = await CacheProvider.Get(id, timeToWaitInSeconds, treshhold, config , logState);
            if (cbFetchedFromCache != null)
            {
                _logger.LogWithState($"cb with id :{id} found in cache" , logState);
                cbFetchedFromCache.UseConnectionPool = config.UseConnectionPool;
                cbFetchedFromCache.LogState = (int)logState;
                return cbFetchedFromCache;
            }

            _logger.LogWithState($"cb with id :{id} NOT found in cache. Create new closed one", logState);
            var circuit = _circuitBreakerFactory.Create(id, timeToWaitInSeconds, treshhold, config , logState);
            circuit.UseConnectionPool = config.UseConnectionPool;
            circuit.LogState = (int)logState;
            _configableLogger.LogTrace($"new closed cb with id :{id} Created");
            return circuit;
        }

        #region protected & private methods

        private void RegisterContainerToCircuitEvents()
        {
            _listener.Register(new DelegateEventHandler<CircuiteOpened>(a =>
            {
                _logger.LogWarning($"cb's state with id :{a.CircuitBreaker.Id} changed as open");
                RunNewTask(() => CacheProvider.AddOrUpdate(a.CircuitBreaker));
                RunNewTask(() => CircuitBreakerRepository.AddState(a.CircuitBreaker));
                histories.Enqueue(a.CircuitBreaker);
                RunNewTask(() => CheckHistoryNumber());
            }));

            _listener.Register(new DelegateEventHandler<CircuiteClosedStateGoesInUnstableCondition>(a =>
            {
                _logger.LogWithState($"cb's state with id :{a.CircuitBreaker.Id} Goes In Unstable Condition", (LogState)a.CircuitBreaker.LogState);
                RunNewTask(() => CacheProvider.AddOrUpdate(a.CircuitBreaker));
                histories.Enqueue(a.CircuitBreaker);
                RunNewTask(() => CheckHistoryNumber());
            }));

            _listener.Register(new DelegateEventHandler<CircuiteClosedAndStabled>(a =>
            {
                _logger.LogDebug($"cb's state with id :{a.CircuitBreaker.Id} changed as stabled closed");
                RunNewTask(() => CacheProvider.Remove(a.CircuitBreaker.Id));
                RunNewTask(() => CircuitBreakerRepository.RemoveState(a.CircuitBreaker));
                histories.Enqueue(a.CircuitBreaker);
                RunNewTask(() => CheckHistoryNumber());
            }));

        }

        protected virtual void RunNewTask(Action action)
        {
            Task.Run(action);
        }

        protected virtual ICircuitBreakerConfigableLogger GetConfiableLogger(ICircuitBreakerConfigableLoggerFactory configableLoggerFactory)
        {
            return configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<CircuitBreakerContainer>, CircuitBreakerContainer>();
        }
        protected virtual void StartTimer()
        {
            _timer = new Timer(
                Persist,
                null,
                new TimeSpan(0),
                TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.CircuitBreakeTimerForPersistHistoryInSeconds * 1000));
        }

        protected async void Persist(object state)
        {
            await PersistHistories(GetHistoryNumber());
        }

        private async Task CheckHistoryNumber()
        {
            if (histories.Count < GetHistoryNumber())
                return;

            await PersistHistories(GetHistoryNumber());

        }

        private async Task PersistHistories(int historyCount)
        {
            var historiesToPersist = new List<ApiCircuitBreaker>();
            for (int i = 0; i < historyCount; i++)
                if (histories.TryDequeue(out var circuit))
                    historiesToPersist.Add(circuit);
                else
                    break;

            if (historiesToPersist.Count != 0)
                await CircuitBreakerRepository.AddHistory(historiesToPersist);
        }
        protected virtual int GetHistoryNumber()
        {
            return SystemSettings.RequestManagerOptions.CircuitBreakeNumberOfAccumulatedHistoriesToPersist;
        }

        public void Dispose()
        {
            _timer?.Dispose();
            PersistHistories(histories.Count).Wait();
        }
        #endregion
    }
}

