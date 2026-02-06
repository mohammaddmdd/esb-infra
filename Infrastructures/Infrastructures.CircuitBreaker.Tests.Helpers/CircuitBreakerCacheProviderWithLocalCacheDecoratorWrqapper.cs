//using FakeItEasy;
//using Infrastructures.CircuitBreaker.CacheProvider;
//using Infrastructures.CircuitBreaker.Circuits;
//using Infrastructures.CircuitBreaker.Infra.Configs;
//using Infrastructures.DateTimeTravelProvider;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Logging;

//namespace Infrastructures.CircuitBreaker.Tests.Helpers
//{

//    public class CircuitBreakerCacheProviderWithLocalCacheDecoratorWrqapper : CircuitBreakerCacheProviderWithLocalCacheDecorator
//    {
//        public ApiCircuitBreaker circuitBreaker { get; set; }
//        public CircuitBreakerCacheProviderWithLocalCacheDecoratorWrqapper(ICircuitBreakerCacheProvider distributedCacheProvider,
//            IClock clock, IMemoryCache memoryCache, CircuitBreakerConfigurations config) 
//            : base(distributedCacheProvider, clock, memoryCache, config, A.Fake<ILogger<CircuitBreakerCacheProviderWithLocalCacheDecorator>>()) { }
        
//        public bool IsCircuiteBreakerAvailableInCache(string id)
//        {
//            return base.MemoryCache.TryGetValue<ApiCircuitBreaker>(id, out var _);
//        }

//        protected ApiCircuitBreaker GetRemoteCache(string id)
//        {
//            if (base.MemoryCache.TryGetValue<ApiCircuitBreaker>(id, out var circuit))
//                return circuit;

//            return null;
//        }

//        public void Add(ApiCircuitBreaker circuitBreaker)
//        {
//            base.MemoryCache.Set(circuitBreaker.Id, circuitBreaker);
//        }
//    }
//}
