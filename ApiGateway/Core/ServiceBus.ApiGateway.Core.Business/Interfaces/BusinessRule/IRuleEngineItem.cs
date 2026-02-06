using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{
    public interface IRuleEngineItem
    {
        string SpecificError { get; set; }
        int? ErrorStatusCode { get; set; }
        InputPlace InputPlace { get; set; }
        string InputSelectorString { get; set; }
        List<object> Values { get; set; }
        string DeletePath { get; set; }
        bool IsMandetory { get; set; }
        bool IsActive { get; set; }

    }
}
