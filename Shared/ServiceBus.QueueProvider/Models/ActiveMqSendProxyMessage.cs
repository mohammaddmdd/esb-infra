using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace ServiceBus.QueueProvider.Models
{
    public sealed class ActiveMqSendProxyMessage : IQueueSendProxyMessage
    {
        public IQueueMessageInternal QueueMessage { get; set; }
        public QueueExecutorZone QueueName { get; set; }
        public TimeSpan TimeOut { get; set; }
        public TimeSpan TimeToLive { get; set; }
        public MsgPriority Priority { get; set; }
        public ActiveMqSendProxyMessage(IQueueMessageInternal queueMessage, QueueExecutorZone queueName, TimeSpan timeOut, TimeSpan timeToLive, MsgPriority priority)
        {
            QueueMessage = queueMessage;
            QueueName = queueName;
            TimeOut = timeOut;
            TimeToLive = timeToLive;
            Priority = priority;
        }

        public static IQueueSendProxyMessage Create(IQueueMessageInternal queueMessage, QueueExecutorZone queueName, TimeSpan timeOut, TimeSpan? timeToLive = null, MsgPriority priority = MsgPriority.VeryHigh)
        {
            return new ActiveMqSendProxyMessage(queueMessage, queueName, timeOut, timeToLive ?? timeOut, priority);
        }
    }
}
