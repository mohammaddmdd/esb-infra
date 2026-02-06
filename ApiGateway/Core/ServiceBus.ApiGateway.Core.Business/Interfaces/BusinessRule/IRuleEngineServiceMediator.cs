using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{
    public interface IRuleEngineServiceMediator
    {
        RuleEngineBasicMediatorModel Common { get; set; }
        string SpecificError { get; set; }
        int? ErrorStatusCode { get; set; }
        string PropName { get; set; }
        string PropTypeName { get; set; }
        List<object> Values { get; set; }
    }
}
