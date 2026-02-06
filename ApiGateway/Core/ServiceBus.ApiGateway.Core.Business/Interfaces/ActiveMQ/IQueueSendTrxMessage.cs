using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueSendTrxMessage: IQueueBaseSendMessage
    {
        IQueueTrxMessage QueueMessage { get; set; }
        QueueExecutorZone QueueName { get; set; }
    }
}
