using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class NotifTransaction : TransactionObject
    {
        public string Id { get; set; }
        public NotificationKind NotifKind { get; set; }
        public string Body { get; set; }
        public int RetryCount { get; set; }        
    }
}
