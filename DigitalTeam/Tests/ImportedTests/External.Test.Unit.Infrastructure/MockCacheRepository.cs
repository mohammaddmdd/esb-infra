
using ServiceBus.ApiGateway.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business.Cache;

namespace External.Test.Unit.Infrastructure
{
    public class MockCacheRepository : CacheRepository
    {

        public static MockBackendService Cache { get; set; }

        public MockCacheRepository(IBackendCacheService cacheService) : base(cacheService)
        {
        }

        public static CacheRepository Initialize()
        {
            return new CacheRepository(Cache);
        }
    }

}
