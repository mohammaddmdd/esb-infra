using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Interfaces
{
    public interface IEventListener
    {
        Task EventBusMessageListener(ConsumeResult<Null, string> result, IConsumer<Null, string> consumer);
    }
}
