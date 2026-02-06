using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache;

namespace UnitTest.Infrastructure
{
    public class MockBackendService : BackendCacheService
    {

        public static ICacheStore Store { get; set; }
        public static ICacheStore redis { get; set; }
        private static readonly IMemoryCache _memChache;

        public MockBackendService(ICacheStore cacheStore, ILogger<BackendCacheService> logger) : base(redis, logger)
        {
            cacheStore = MockRedisCacheStore.Initialize();
        }

        public static BackendCacheService Initialize()
        {

            var backendLogger = new Mock<ILogger<BackendCacheService>>().Object;
            Store = MockRedisCacheStore.Initialize();

            redis = new RedisCacheStore(MockRedisProvider.Initalize(), new Mock<ILogger<RedisCacheStore>>().Object, MockSystemSetting.RedisConfigurations, _memChache); 
            return new MockBackendService(MockRedisCacheStore.Initialize(), backendLogger);
        }

    }

}
