using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionEndpointUpdateModel
    {
        public int SubscriptionEndpointId { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public int Weight { get; set; }
    }
}