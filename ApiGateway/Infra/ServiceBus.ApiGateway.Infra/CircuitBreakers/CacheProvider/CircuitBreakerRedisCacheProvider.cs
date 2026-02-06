using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace Infrastructures.CircuitBreaker.CacheProvider
{

    public class CircuitBreakerRedisCacheProvider : ICircuitBreakerCacheProvider, IDashboardCircuitBreakerCacheProvider
    {
        #region properties & constructors
        private const string circuitPreFix = "CircuitBreaker_";
        private readonly IScopedInstanceFactory _scopedInstanceFactory;
        private readonly ICircuitBreakerFactory _circuitBreakerFactory;
        private readonly ICircuitBreakerConfigableLoggerFactory _configableLoggerFactory;
        private ICircuitBreakerConfigableLogger _configableLogger;
        private readonly ILogger<CircuitBreakerRedisCacheProvider> _logger;

        public CircuitBreakerRedisCacheProvider(IScopedInstanceFactory scopedInstanceFactory,
            ICircuitBreakerFactory circuitBreakerFactory, ILogger<CircuitBreakerRedisCacheProvider> logger,
            ICircuitBreakerConfigableLoggerFactory configableLoggerFactory)
        {
            _scopedInstanceFactory = scopedInstanceFactory;
            _circuitBreakerFactory = circuitBreakerFactory;
            _logger = logger;
            _configableLoggerFactory = configableLoggerFactory;
        }
        #endregion

        public async Task<ICircuitBreaker> Get(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config, LogState? logState)
        {
            var configableLogger = GetConfigableLogger();
            configableLogger.LogTrace($"Try to get cb from cache with id: {id}");
            var backendCacheService = GetBackendCacheService();
            var cachedTemplate = await backendCacheService.GetCircuitBreakerAsync(GetKey(id));
            if (cachedTemplate == null)
            {
                _logger.LogWithState($"cb not found in cache with id : {id}", logState);
                return null;
            }

            _logger.LogWithState($"cb with id {id} found in cache", logState);
            return _circuitBreakerFactory.ConvertFromCache(cachedTemplate, timeToWaitInSeconds, treshhold, config, logState);
        }

        public async Task<ICircuitBreaker> GetDashboard(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config)
        {
            var dashboardCacheService = GetDashboardCacheService();
            var cachedTemplate = await dashboardCacheService.GetCircuitBreakerAsync(GetKey(id));

            return cachedTemplate == null
                ? null
                : _circuitBreakerFactory.ConvertFromCache(cachedTemplate, timeToWaitInSeconds, treshhold, config, 0);
        }

        public async Task Remove(string ciruitId)
        {
            var configableLogger = GetConfigableLogger();
            configableLogger.LogTrace($"Try to remove cb from cache with id: {ciruitId}");
            var backendCacheService = GetBackendCacheService();
            await backendCacheService.RemoveCircuitBreaker(GetKey(ciruitId));
            _logger.LogDebug($"cb removed from cache with id: {ciruitId}");
        }

        public async Task RemoveDashboard(string ciruitId)
        {
            var configableLogger = GetConfigableLoggerForDashboard();
            configableLogger.LogTrace($"Try to remove cb manually from cache  with id: {ciruitId}");

            var dashboardCacheService = GetDashboardCacheService();
            await dashboardCacheService.RemoveCircuitBreaker(GetKey(ciruitId));

            _logger.LogDebug($"cb manually removed from cache with id: {ciruitId}");
        }

        public async Task AddOrUpdate(ApiCircuitBreaker ciruit)
        {
            var configableLogger = GetConfigableLogger();
            configableLogger.LogTrace($"Try to AddOrUpdate cb in cache with id: {ciruit.Id}");

            var backendCacheService = GetBackendCacheService();
            var circuiteCacheTemplate = new CircuiteCacheTemplate
            {
                Id = ciruit.Id,
                CreationDateTime = ciruit.CreationDateTime,
                LastUpdateDateTime = ciruit.LastUpdateDateTime,
                //TimeNeededToRefreshCircuitInfoInMilliSeconds = ciruit.TimeNeededToRefreshCircuitInfoInMilliSeconds,
                ReporterNodeId = ciruit.ReporterNodeId,
                BrokenMediator = ciruit.BrokenMediator,
                circuitBreakerStateChanger = ciruit.CircuitBreakerStateChanger,
                CircuitState = ciruit.CircuitState.GetSummaryForCache()
            };
            await backendCacheService.AddOrUpdateCircuitBreaker(GetKey(ciruit.Id), circuiteCacheTemplate);
            _logger.LogWithState($"cb added or updated in cache with id: {ciruit.Id}", (LogState)ciruit.LogState);
        }

        //public Task AddOrUpdateDashboard(ApiCircuitBreaker ciruit)
        //{
        //    throw new System.NotImplementedException();
        //}

        #region protected and private
        protected virtual IBackendCacheService GetBackendCacheService()
        {
            return _scopedInstanceFactory.Create<IBackendCacheService>();
        }

        protected virtual IDashboardCacheService GetDashboardCacheService()
        {
            return _scopedInstanceFactory.Create<IDashboardCacheService>();
        }

        public virtual ICircuitBreakerConfigableLogger GetConfigableLogger()
        {
            if (_configableLogger != null)
                return _configableLogger;

            _configableLogger = _configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<CircuitBreakerRedisCacheProvider>, CircuitBreakerRedisCacheProvider>();
            return _configableLogger;
        }
        public virtual ICircuitBreakerConfigableLogger GetConfigableLoggerForDashboard()
        {
            if (_configableLogger != null)
                return _configableLogger;

            _configableLogger = _configableLoggerFactory.GetInstance<ICircuitBreakerConfigableLogger<CircuitBreakerRedisCacheProvider>, CircuitBreakerRedisCacheProvider>();
            return _configableLogger;
        }

        private string GetKey(string id)
        {
            return $"{circuitPreFix}{id}";
        }
        #endregion
    }
}

