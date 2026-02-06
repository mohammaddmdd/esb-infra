using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class UpdateSubscriptionCommand
    {
        public int SubscriptionId { get; set; }
        public bool IsActive { get; set; }
    }
}