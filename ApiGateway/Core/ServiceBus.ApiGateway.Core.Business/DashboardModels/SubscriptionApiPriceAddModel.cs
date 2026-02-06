using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionApiPriceAddModel
    {
        public int SubscriptionApiId { get; set; }
        public DateTime FromDate { get; set; }
        public int Price { get; set; }
    }
}
