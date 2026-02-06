using Moq;
using ServiceBus.QueueProvider;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Interfaces;
using System.Threading.Tasks;
using ServiceBus.QueueProvider.Models;
using Confluent.Kafka;

namespace Digital.Test.Unit.Infrastructure
{
    public class MockEventBusHandler : KafkaHandler
    {
        public MockEventBusHandler(EventBusOptions eventBusOptions, ILogger<KafkaHandler> logger) : base(eventBusOptions, logger)
        {
        }

        public static KafkaHandler Initialize()
        {
            var kafkaHandler = new Mock<ILogger<KafkaHandler>>().Object;
            return new KafkaHandler(new MockEventBusOptions(), kafkaHandler);
        }
    }
}
