using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.QueueProvider.Models
{
    public sealed class ActiveMqProxyMessage: ActiveMqBaseMessageInternal, IQueueMessageInternal
    {
    }
}
