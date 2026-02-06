using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Interfaces
{
    public interface IEventProcessor
    {
        public Task ProccessMessage(KafkaMessageModel kafkaMessage, string mediatorName);
        public void Init();
    }
}
