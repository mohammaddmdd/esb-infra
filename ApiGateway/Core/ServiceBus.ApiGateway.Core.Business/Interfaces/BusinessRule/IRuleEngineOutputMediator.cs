using System.Collections.Generic;
using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{
    public interface IRuleEngineOutputMediator
    {
        string OriginalResponseBody { get; set; }
        string Title { get; set; }
        string GeneralError { get; set; }
        string SpecialError { get; set; }
        int? ErrorStatusCode { get; set; }
        List<string> Items { get; set; }
        bool IsBlackList { get; set; }
    }
}
