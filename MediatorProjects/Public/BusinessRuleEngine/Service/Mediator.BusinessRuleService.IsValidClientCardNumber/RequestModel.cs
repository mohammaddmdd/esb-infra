using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BusinessRuleService.IsValidClientCardNumber
{
    public class RequestModel
    {
        public RuleEngineServiceMediatorModel CardNumber { get; set; }
        public RuleEngineServiceMediatorModel CustomerNumber { get; set; }

    }

    public class PureRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString()=>1038")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString()=>1038")]
        public string CustomerNumber { get; set; }
    }
}
