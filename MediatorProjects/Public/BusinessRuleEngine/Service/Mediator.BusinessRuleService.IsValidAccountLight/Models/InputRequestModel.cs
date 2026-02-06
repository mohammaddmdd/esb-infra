using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BusinessRuleService.IsValidAccountLight.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public RuleEngineServiceMediatorModel CustomerNumber { get; set; }
        public RuleEngineServiceMediatorModel AccountNumber { get; set; }
        public RuleEngineServiceMediatorModel BusinessToken { get; set; }
    }
}