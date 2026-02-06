using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BusinessRuleItemModel
    {
        public Guid Id { get; set; }
        public Guid BusinessRuleId { get; set; }
        public Guid? BrtPropId { get; set; }
        public Guid? BrtPropOperatorId { get; set; }
        public InputPlace InputPlace { get; set; }
        public string InputSelectorString { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string ExpectedValue { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
    }
}
