using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BusinessRuleMapExportModel
    {
        public List<string> BusinessRuleMapIds { get; set; }
        public int ModuleApiId { get; set; }
        public int SubscriptionApiId { get; set; }
    }
}
