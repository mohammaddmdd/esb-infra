using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Model
{
    public class SubscriptionApiMasterInfoDTO
    {
        public string ClientName { get; set; }
        public int ClientId { get; set; }
        public string CustomerName { get; set; }
        public int CustomerId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ModuleApiId { get; set; }
        public string ModuleApiPath { get; set; }
        public string ModuleApiName { get; set; }
    }
}