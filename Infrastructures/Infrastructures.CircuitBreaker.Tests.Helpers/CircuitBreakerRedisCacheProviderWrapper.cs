using FakeItEasy;
using Infrastructures.CircuitBreaker.CacheProvider;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerRedisCacheProviderWrapper : CircuitBreakerRedisCacheProvider
    {
        public IBackendCacheService BackendCacheService { get; set; } = A.Fake<IBackendCacheService>();
        public CircuitBreakerRedisCacheProviderWrapper(IScopedInstanceFactory scopedInstanceFactory,
            ICircuitBreakerFactory circuitBreakerFactory)
            : base(scopedInstanceFactory, circuitBreakerFactory, A.Fake<ILogger<CircuitBreakerRedisCacheProvider>>(),
                  A.Fake<ICircuitBreakerConfigableLoggerFactory>()) { }

        protected override IBackendCacheService GetBackendCacheService()
        {
            return BackendCacheService;
        }
    }
}
