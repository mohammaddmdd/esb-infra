using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Core.Infra.Cache;

namespace Test.Unit.Infrastructure
{
    public class MockBackendService : BackendCacheService
    {        
        public static ICacheStore redis { get; set; }        

        public MockBackendService(ICacheStore cacheStore, ILogger<BackendCacheService> logger) : base(redis, logger)
        {            
        }

        public static MockBackendService Initialize()
        {
            var backendLogger = new Mock<ILogger<BackendCacheService>>().Object;           
            redis = new MockRedisCacheStore();
            return new MockBackendService(redis, backendLogger);
        }
    }
}
