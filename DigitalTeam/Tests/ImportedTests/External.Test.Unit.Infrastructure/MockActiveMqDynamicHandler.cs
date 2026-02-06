using Moq;
using ServiceBus.QueueProvider;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace External.Test.Unit.Infrastructure
{
    public class MockActiveMqDynamicHandler : ActiveMqDynamicHandler
    {
        public MockActiveMqDynamicHandler(ILogger<ActiveMqDynamicHandler> logger, QueueConfiguration options) : base(logger, options)
        {
        }

        public static ActiveMqDynamicHandler Initialize()
        {
            var activeMqDynamicHandler = new Mock<ILogger<ActiveMqDynamicHandler>>().Object;
            return new ActiveMqDynamicHandler(activeMqDynamicHandler,
                                      new MockQueueConfiguration()
                                     );
        }
    }
}
