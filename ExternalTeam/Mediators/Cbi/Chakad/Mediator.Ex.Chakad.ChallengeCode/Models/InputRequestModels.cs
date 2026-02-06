using Mediator.Ex.Chakad.ChallengeCode.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChallengeCode.Models
{
    public class InputRequest
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TokenType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int RequestType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public CustomerInput Customer { get; set; }

        public OrganizationInput Organization { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int LegalStamp { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(:14)=>1114")]
        public string MobileNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:256)=>1114")]
        public string SimlessIdentifier { get; set; }        

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(14:14)=>1114;NumericString=>1194;PDateTime(yyyyMMddHHmmss)=>1207;")]
        public string RequestDateTime { get; set; }
    }
}
