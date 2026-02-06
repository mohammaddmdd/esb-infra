using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models
{
    public class BusinessRuleOutputDto
    {
        public Guid Id { get; set; }
        public Guid BrId { get; set; }
        public string Items { get; set; }
        public bool IsBlackList { get; set; }
    }
}
