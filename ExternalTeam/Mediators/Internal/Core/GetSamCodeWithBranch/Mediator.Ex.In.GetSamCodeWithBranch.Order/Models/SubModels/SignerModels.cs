using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.In.GetSamCodeWithBranch.Order.Models.SubModels
{
    public class InputSigner
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string SignerNationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string SignGrantorNationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9)=>1194")]
        public int LegalStamp { get; set; }
    }
}
