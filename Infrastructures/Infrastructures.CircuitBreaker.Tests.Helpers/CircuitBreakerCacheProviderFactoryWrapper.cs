//using FakeItEasy;
//using Infrastructures.CircuitBreaker.CacheProvider;
//using Infrastructures.CircuitBreaker.Infra.Configs;
//using Infrastructures.DateTimeTravelProvider;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Logging;
//using System;

//namespace Infrastructures.CircuitBreaker.Tests.Helpers
//{
//    public class CircuitBreakerCacheProviderFactoryWrapper : CircuitBreakerCacheProviderFactory
//    {
//        public CircuitBreakerCacheProviderFactoryWrapper(CircuitBreakerConfigurations circuitBreakerConfigurations, IClock clock, IMemoryCache memoryCache)
//            : base(circuitBreakerConfigurations, clock, memoryCache, A.Fake<IServiceProvider>(), A.Fake<ILogger<CircuitBreakerCacheProviderWithLocalCacheDecorator>>())
//        { }

//        protected override ICircuitBreakerCacheProvider CreateCacheProviderWithLocalCacheDecorator(ICircuitBreakerCacheProvider remoteCache)
//        {
//            return new CircuitBreakerCacheProviderWithLocalCacheDecoratorWrqapper(remoteCache, _clock, base.MemoryCache, base.CircuitBreakerConfigurations);
//        }

//        protected override ICircuitBreakerCacheProvider CreateRemoteCache()
//        {
//            return A.Fake<ICircuitBreakerCacheProvider>();
//        }
//    }
//}
