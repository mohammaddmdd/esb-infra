using Apache.NMS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
   public interface IActiveMqEsbHandler
    {
        Task<(string Response, long ResponseTime)> SendToQueueSync(IQueueSendProxyMessage model);
        Task<bool> SendToQueueAsync(IQueueSendProxyMessage model);
        IDestination DestinationQueue(string queueName);

    }
}
