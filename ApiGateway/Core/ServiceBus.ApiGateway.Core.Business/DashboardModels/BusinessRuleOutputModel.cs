using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BusinessRuleOutputModel
    {
        public Guid Id { get; set; }
        public Guid BrId { get; set; }
        public string Items { get; set; }
        public bool IsBlackList { get; set; }
        public int ModuleApiId { get; set; }
        public int SubscriptionApiId { get; set; }
    }
}
