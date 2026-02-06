using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionEndpointAddModel
    {
        public int ModuleEndpointId { get; set; }
        public int Order { get; set; }
        public int Weight { get; set; }
    }
}