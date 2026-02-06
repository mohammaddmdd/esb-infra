using System;
using System.Collections.Generic;
using System.Text;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.QueueProvider.Models
{
    public class ActiveMqSendTrxMessage : IQueueSendTrxMessage
    {
        public ActiveMqSendTrxMessage()
        {
        }

        public ActiveMqSendTrxMessage(IQueueTrxMessage queueTrxMessage, QueueExecutorZone queueName, int timeOut, MsgPriority priority, int timeToLive)
        {
            QueueMessage = queueTrxMessage;
            QueueName = queueName;
            TimeOut=TimeSpan.FromMilliseconds(timeOut);
            Priority = priority;
            TimeToLive = TimeSpan.FromMilliseconds(timeToLive);
        }
        public IQueueTrxMessage QueueMessage { get; set; }
        public QueueExecutorZone QueueName { get; set; }
        public TimeSpan TimeOut { get; set; }
        public MsgPriority Priority { get; set; }
        public TimeSpan TimeToLive { get; set; }

        public static IQueueSendTrxMessage Create(IQueueTrxMessage queueTrxMessage, QueueExecutorZone queueName, int timeOut, MsgPriority priority, int timeToLive)
        {
            return new ActiveMqSendTrxMessage(queueTrxMessage, queueName, timeOut, priority, timeToLive);
        }
    }
}
