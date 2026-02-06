using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.MilitaryAdvocacy.CancelAccount.Models.SubModels;

namespace Mediator.Ex.MilitaryAdvocacy.CancelAccount.Models
{
    public class InputRequest
    {
        public long? BlockedAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AdvocacyDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public PersonInputRequest Person { get; set; }               
    }
}
