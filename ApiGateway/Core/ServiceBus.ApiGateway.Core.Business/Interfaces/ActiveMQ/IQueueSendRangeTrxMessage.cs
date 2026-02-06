using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueSendRangeTrxMessage
    {
        IList<IQueueTrxMessage> QueueMessages { get; set; }
        QueueExecutorZone QueueName { get; set; }
    }
}
