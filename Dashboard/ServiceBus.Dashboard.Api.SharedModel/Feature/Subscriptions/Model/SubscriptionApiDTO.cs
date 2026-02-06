using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{

    public class SubscriptionApiDTO
    {
        public int SubscriptionApiId { get; set; }
        public int SubscriptionId { get; set; }
        public int ModuleApiId { get; set; }
        public int? Port { get; set; }
        public bool IsResponseSignMandatory { get; set; }
        public bool IsRequestEncryptionMandatory { get; set; }
        public bool IsResponseEncryptionMandatory { get; set; }
        public bool IsActive { get; set; }
    }
}
