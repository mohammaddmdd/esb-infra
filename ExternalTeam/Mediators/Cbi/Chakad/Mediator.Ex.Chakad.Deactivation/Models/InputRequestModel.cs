using Mediator.Ex.Chakad.Deactivation.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.Deactivation.Models
{
    public class InputRequest
    {
        [JsonProperty("Customer", Required = Required.Always)]
        public CustomerInputRequest Customer { get; set; }

        [JsonProperty("Organization")]
        public OrganizationInputRequest Organization { get; set; }

        [JsonProperty("LegalStamp", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int LegalStamp { get; set; }

        [JsonProperty("TokenType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TokenType { get; set; }

        [JsonProperty("BankCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty("RequestDateTime", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string RequestDateTime { get; set; }


    }
}
