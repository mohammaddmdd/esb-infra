//using Infrastructures.CircuitBreaker.Circuits;
//using Infrastructures.CircuitBreaker.Infra.Configs;
//using Infrastructures.DateTimeTravelProvider;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Threading.Tasks;

//namespace Infrastructures.CircuitBreaker.CacheProvider
//{
//    public class CircuitBreakerCacheProviderWithLocalCacheDecorator : ICircuitBreakerCacheProvider
//    {
//        #region properties & constructors
//        private const string circuitPreFix = "CircuitBreaker_";
//        //private CircuitBreakerConfigurations _config;

//        protected readonly IMemoryCache MemoryCache;
//        //protected readonly ICircuitBreakerCacheProvider Decoratee;
//        protected readonly IClock Clock;
//        private readonly ILogger _logger;


//        public CircuitBreakerCacheProviderWithLocalCacheDecorator(//ICircuitBreakerCacheProvider distributedCacheProvider,
//            IClock clock,
//            IMemoryCache memoryCache, 
//            //CircuitBreakerConfigurations config,
//            ILogger<CircuitBreakerCacheProviderWithLocalCacheDecorator> logger)
//        {
//            //Decoratee = distributedCacheProvider;
//            Clock = clock;
//            MemoryCache = memoryCache;
//            //_config = config;
//            _logger = logger;
//        }
//        #endregion

//        public async Task<ICircuitBreaker> Get(string id, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config)
//        {
//            string circuitKey = GetKey(id);

//            var isCircuiteAvailableInLocalCache = MemoryCache.TryGetValue<ApiCircuitBreaker>(circuitKey, out var localCache);
//            //if (!isCircuiteAvailableInLocalCache)
//            //{
//            //    //if (_config.UseLocalCacheAdditionToReddis)
//            //    //    return null;
//            //    //else
//            //    //    return await GetRemoteCacheAndUpdateLocal(circuitKey);
//            //}

//            //if (IsCircuiteUptodate(localCache))
//                return localCache;

//            //return await FetchRmoteCacheAndSyncLoclaAndRemoteCacheThenGetFresherOne(circuitKey, localCache);

//        }

//        public async Task AddOrUpdate(ApiCircuitBreaker ciruit)
//        {
//            try
//            {
//                MemoryCache.Set(GetKey(ciruit.Id), ciruit);
//                //Decoratee.AddOrUpdate(ciruit);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"error on addOrupdae circuiCache with id :{ciruit.Id}-{ex.Message}");
//            }

//        }
//        public async Task Remove(string ciruitId)
//        {
//            try
//            {
//                MemoryCache.Remove(GetKey(ciruitId));
//                //Decoratee.Remove(ciruit);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"error on remove circuiCache with id :{ciruitId}-{ex.Message}");
//            }
//        }

//        #region private methods

//        //private bool IsCircuiteUptodate(ApiCircuitBreaker circuit)
//        //{
//        //    return circuit.CreationDateTime.AddMilliseconds(circuit.TimeNeededToRefreshCircuitInfoInMilliSeconds) > Clock.Now;
//        //}

//        private static string GetKey(string id)
//        {
//            return $"{circuitPreFix}{id}";
//        }

//        //private async Task<ApiCircuitBreaker> FetchRmoteCacheAndSyncLoclaAndRemoteCacheThenGetFresherOne(string circuiKey, ApiCircuitBreaker localCache)
//        //{
//        //    var remoteCache = await Decoratee.Get(circuiKey);
//        //    if (remoteCache == null)
//        //    {
//        //        MemoryCache.Remove(circuiKey);
//        //        return null;
//        //    }

//        //    if (localCache.LastUpdateDateTime > remoteCache.LastUpdateDateTime)
//        //    {
//        //        Decoratee.AddOrUpdate(localCache);
//        //        return localCache;
//        //    }
//        //    else
//        //    {
//        //        MemoryCache.Set(circuiKey, remoteCache);
//        //        return remoteCache;
//        //    }

//        //}

//        //private async Task<ApiCircuitBreaker> GetRemoteCacheAndUpdateLocal(string circuitKey)
//        //{
//        //    var remoteCache = await Decoratee.Get(circuitKey);
//        //    if (remoteCache != null)
//        //        MemoryCache.Set(circuitKey, remoteCache);

//        //    return remoteCache;
//        //}

//        #endregion
//    }
//}

