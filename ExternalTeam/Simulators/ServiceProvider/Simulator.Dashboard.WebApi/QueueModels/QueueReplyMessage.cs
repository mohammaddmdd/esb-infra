using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.QueueModels
{
    public sealed class QueueReplyMessage : IQueueReplyMessage
    {
        public string ReplyMessage { get; set; }
        public string RequestId { get; set; }
        public string NMSCorrelationID { get; set; }
        public IDestination NMSReplyTo { get; set; }
        public MsgDeliveryMode DeliveryMode { get; set; }
        public List<ActiveMqProperty> Properties { get; set; }
    }  
}
