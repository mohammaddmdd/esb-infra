using Confluent.Kafka;
using ServiceBus.QueueProvider.Models;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IEventBusHandler<T> where T : class
    {
        IProducer<Null, T> CreatePublisher(string serverAddress, string topicName);
        Task CreateConsumer(string serverAddress, string topicName, string groupId, string username, string password, EventBusMessageListener<T> messageRecived, string clientId, bool UseSchemaRegistry = true);
        Task<bool> PublishMessage(Headers MessageHeader, T MessageValue, string topicName, string serverAddress, string username, string password, string clientId, bool UseSchemaRegistry = true);
        bool GetConsumer(string topicName, string groupId, out object consumer);
        bool RemoveConsumer(string groupId);
    }
}
