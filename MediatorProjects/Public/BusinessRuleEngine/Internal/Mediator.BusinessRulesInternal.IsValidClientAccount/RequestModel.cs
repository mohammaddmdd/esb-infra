using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BusinessRulesInternal.IsValidClientAccount
{
    public class RequestModel
    {
        public RuleEngineServiceMediatorModel AccountNumber { get; set; }
    }

    public class PureRequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString()=>1038")]
        public string AccountNumber { get; set; }
    }

}
