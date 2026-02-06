using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ReChequeIssue.Order.Models
{   
    public class ChequeIssueCachedInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<string, string> RequestHeaders { get; set; }
    }
}
