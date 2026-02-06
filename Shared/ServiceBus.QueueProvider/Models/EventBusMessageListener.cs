using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider.Models
{
    public delegate Task EventBusMessageListener<T>(ConsumeResult<Null, T> result, IConsumer<Null, T> consumer);

}
