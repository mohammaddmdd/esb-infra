using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider;
using ServiceBus.QueueProvider.Models;

namespace UnitTest.Infrastructure
{
    public class MockActiveMQueueAddQueue : ActiveMqDynamicHandler
    {
        public MockActiveMQueueAddQueue(ILogger<ActiveMqDynamicHandler> logger
            , QueueConfiguration options) : base(logger, options)
        {
        }

        public static ActiveMqDynamicHandler Initialize()
        {
            var sharingConnectionLogger = new Mock<ILogger<ActiveMqInternalCommon>>().Object;
            var activeMQAddQueue = new Mock<ILogger<MockActiveMQueueAddQueue>>().Object;
            return new ActiveMqDynamicHandler(activeMQAddQueue,
                                      new MockQueueConfiguration());
        }
    }

}
