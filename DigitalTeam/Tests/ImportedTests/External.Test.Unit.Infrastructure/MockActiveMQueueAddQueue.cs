using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;

namespace External.Test.Unit.Infrastructure
{
    public class MockActiveMQueueAddQueue : ActiveMQueueInternalHandler
    {
        public MockActiveMQueueAddQueue(ILogger<ActiveMQueueInternalHandler> logger
            , QueueConfiguration options, IActiveMqInternalCommon activeMq
            , IMemoryCache memoryCache) : base(logger, options, activeMq, null)
        {
        }

        public static ActiveMQueueInternalHandler Initialize()
        {
            var sharingConnectionLogger = new Mock<ILogger<ActiveMqInternalCommon>>().Object;
            var activeMQAddQueue = new Mock<ILogger<MockActiveMQueueAddQueue>>().Object; 
            return new ActiveMQueueInternalHandler(activeMQAddQueue,
                                      new MockQueueConfiguration(),
                                     new ActiveMqInternalCommon(sharingConnectionLogger)
                                      , null);
        }
    }

}
