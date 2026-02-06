using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.CanWithdrawDeposit
{
     public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> CustomerNumbers { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string Date { get; set; }
        public decimal Amount { get; set; }
    }
}
