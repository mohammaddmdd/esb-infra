using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionIpLimitationUpdateModel
    {
        public int SubscriptionIpLimitationId { get; set; }
        public string FromIpAddress { get; set; }
        public string ToIpAddress { get; set; }
    }
}