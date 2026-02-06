using Digital.Test.Unit.Infrastructure;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Infra.Cache;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Mocks
{
    public class MockService : MockBackendService
    {
        public MockService(ICacheStore cacheStore, ILogger<MockService> logger) : base(redis, logger)
        {
        }

        public new static MockService Initialize()
        {

            var backendLogger = new Mock<ILogger<MockService>>().Object;
            redis = new RedisMock();
            return new MockService(redis, backendLogger);
        }
    }
}