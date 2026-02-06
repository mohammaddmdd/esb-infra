using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueBaseSendMessage
    {
        TimeSpan TimeOut { get; set; }
        MsgPriority Priority { get; set; }
        TimeSpan TimeToLive { get; set; }
    }
}
