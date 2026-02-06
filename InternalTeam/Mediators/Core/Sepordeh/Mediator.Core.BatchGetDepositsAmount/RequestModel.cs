using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.BatchGetDepositsAmount
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> DepositList { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]

        public string SwiftCode { get; set; }
    }
}
