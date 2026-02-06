using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.Token.Mock
{
    public class MockBackendServiceTokenWithCache : MockBackendService
    {
        public MockBackendServiceTokenWithCache(ICacheStore cacheStore, ILogger<MockBackendServiceTokenWithCache> logger) : base(redis, logger)
        {
        }

        public static new MockBackendServiceTokenWithCache Initialize()
        {
            var backendLogger = new Mock<ILogger<MockBackendServiceTokenWithCache>>().Object;
            redis = new MockRedisCacheStoreToken();
            return new MockBackendServiceTokenWithCache(redis, backendLogger);
        }
    }

    public class MockBackendServiceTokenWithoutCache : MockBackendService
    {
        public MockBackendServiceTokenWithoutCache(ICacheStore cacheStore, ILogger<MockBackendServiceTokenWithoutCache> logger) : base(redis, logger)
        {
        }

        public static new MockBackendServiceTokenWithoutCache Initialize()
        {
            var backendLogger = new Mock<ILogger<MockBackendServiceTokenWithoutCache>>().Object;
            redis = new MockRedisCacheStoreTokenUnSucsses();
            return new MockBackendServiceTokenWithoutCache(redis, backendLogger);
        }

    }
}
