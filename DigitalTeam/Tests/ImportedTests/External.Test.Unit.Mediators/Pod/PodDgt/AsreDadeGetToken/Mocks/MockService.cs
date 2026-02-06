using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;


namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Mocks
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
