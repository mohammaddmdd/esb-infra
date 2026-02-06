using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BusinessRuleService.IsValidClientAccountNumbers
{
    public class RequestModel
    {
        public RuleEngineServiceMediatorModel SourceAccountNumber { get; set; }
        public RuleEngineServiceMediatorModel DestinationAccountNumber { get; set; }
        public RuleEngineServiceMediatorModel AccountNumber { get; set; }
        public RuleEngineServiceMediatorModel IsSourceAccount { get; set; }
    }

    public class PureRequestModel
    {
        public string SourceAccountNumbers { get; set; }
        public string DestinationAccountNumbers { get; set; }
    }
}
