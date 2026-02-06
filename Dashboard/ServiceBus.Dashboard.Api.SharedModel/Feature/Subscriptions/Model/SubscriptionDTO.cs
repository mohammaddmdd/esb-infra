using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{
    public class SubscriptionDTO
    {
        public int SubscriptionId { get; set; }

        public string CustomerName { get; set; }
        public int CustomerId { get; set; }

        public string ClientName { get; set; }
        public int ClientId { get; set; }

        public string ModuleName { get; set; }
        public int ModuleId { get; set; }

        public bool IsActive { get; set; }
    }
}