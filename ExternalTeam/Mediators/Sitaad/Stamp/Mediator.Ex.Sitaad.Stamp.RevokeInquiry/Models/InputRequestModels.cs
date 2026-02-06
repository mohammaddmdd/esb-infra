using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;


namespace Mediator.Ex.Sitaad.Stamp.RevokeInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string UsedNationalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ContractNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string StampSerial { get; set; }
    }
}
