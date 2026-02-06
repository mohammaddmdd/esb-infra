using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.QueueProvider.Models
{
    public sealed class ActiveMqSendTrxMessageRange : IQueueSendRangeTrxMessage
    {
        public IList<IQueueTrxMessage> QueueMessages { get; set; }
        public QueueExecutorZone QueueName { get; set; }

        public ActiveMqSendTrxMessageRange(IList<IQueueTrxMessage> queueMessages, QueueExecutorZone queueName)
        {
            QueueMessages = queueMessages;
            QueueName = queueName;
        }

        public static IQueueSendRangeTrxMessage Create(IList<IQueueTrxMessage> queueMessages, QueueExecutorZone queueName)//ActiveMqQueueName.Transactions)
        {
            return new ActiveMqSendTrxMessageRange(queueMessages, queueName);
        }
    }
}
