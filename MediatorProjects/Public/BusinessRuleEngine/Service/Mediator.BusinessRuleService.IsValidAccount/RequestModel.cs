using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BusinessRuleService.IsValidAccount
{
    public class RequestModel
    {
        public RuleEngineServiceMediatorModel CustomerNumber { get; set; }
        public RuleEngineServiceMediatorModel AccountNumber { get; set; }
        public RuleEngineServiceMediatorModel BusinessToken { get; set; }

    }

    public class PureRequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString()=>1038")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString()=>1038")]
        public string AccountNumber { get; set; }

        public string UserId { get; set; }
    }

}
