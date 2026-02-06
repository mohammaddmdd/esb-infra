using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.KafkaRequest
{
    public interface IKafkaRequestModel
    {
        KafkaRequestBody Body { get; set; }
        string Password { get; set; }
        string ServerAddress { get; set; }
        string TopicName { get; set; }
        string Username { get; set; }
    }
}
