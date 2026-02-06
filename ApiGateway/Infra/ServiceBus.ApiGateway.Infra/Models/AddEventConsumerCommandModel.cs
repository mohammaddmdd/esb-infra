using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.ApiGateway.Infra.Models
{
    public class AddEventConsumerCommandModel
    {

        public IEventBusHandler<string> EventBusHandler { get; set; }
        public string ServerAddress { get; set; }
        public string TopicName { get; set; }
        public string TopicId { get; set; }
        public string GrroupId{ get; set; }
        public IEventListener EventListener { get; set; }
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
        public ProcessStrategy ProcessStrategy { get; set; }
        public int BatchCount { get; set; }
        public int BatchTime { get; set; }
        public bool IsBatch { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string EventModuleApiId { get; set; }
        public string ClientId { get; set; }
        public bool UseSchemaRegistry { get; set; }
    }
}
