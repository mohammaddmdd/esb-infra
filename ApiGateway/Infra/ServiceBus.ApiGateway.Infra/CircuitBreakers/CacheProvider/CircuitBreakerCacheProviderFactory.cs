//using Infrastructures.CircuitBreaker.Infra.CacheProviders;
//using Infrastructures.CircuitBreaker.Infra.Configs;
//using Infrastructures.DateTimeTravelProvider;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business.Cache;
//using System;

//namespace Infrastructures.CircuitBreaker.CacheProvider
//{
//    public class CircuitBreakerCacheProviderFactory : ICircuitBreakerCacheProviderFactory
//    {
//        private IServiceProvider _serviceProvider;
//        protected readonly CircuitBreakerConfigurations CircuitBreakerConfigurations;
//        protected readonly IClock _clock;
//        //private readonly ILogger<CircuitBreakerCacheProviderWithLocalCacheDecorator> _logger;
//        protected IMemoryCache MemoryCache;

//        public CircuitBreakerCacheProviderFactory(CircuitBreakerConfigurations circuitBreakerConfigurations,
//            IClock clock, IMemoryCache memoryCache, IServiceProvider serviceProvider,
//            ILogger<CircuitBreakerCacheProviderWithLocalCacheDecorator> logger)
//        {
//            CircuitBreakerConfigurations = circuitBreakerConfigurations;
//            _clock = clock;
//            MemoryCache = memoryCache;
//            _serviceProvider = serviceProvider;
//            _logger = logger;
//        }

//        public ICircuitBreakerCacheProvider Get()
//        {
//            var remoteCache = CreateRemoteCache();

//            if (!CircuitBreakerConfigurations.UseLocalCacheAdditionToReddis)
//                return remoteCache;

//            return CreateCacheProviderWithLocalCacheDecorator(remoteCache);
//        }

//        protected virtual ICircuitBreakerCacheProvider CreateCacheProviderWithLocalCacheDecorator(ICircuitBreakerCacheProvider remoteCache)
//        {
//            return new CircuitBreakerCacheProviderWithLocalCacheDecorator(remoteCache, _clock, MemoryCache, CircuitBreakerConfigurations, _logger);
//        }

//        protected virtual ICircuitBreakerCacheProvider CreateRemoteCache()
//        {
//            using (var scope = _serviceProvider.CreateScope())
//            {
//                var backendCacheService = scope.ServiceProvider.GetRequiredService<IBackendCacheService>();
//                return new CircuitBreakerRedisCacheProvider(backendCacheService);
//            }
//        }
//    }

//}

