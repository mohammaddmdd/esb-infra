using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Proxy.Chakad.DigitalSignatureReq.Models.SubModels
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

    public class Signers
    {
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string Owner { get; set; }

        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string Holder { get; set; }

        public string Provider { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public string CertificateAlias { get; set; }

        public string MobileNumber { get; set; }

        public string CertificateType { get; set; }

        public bool Required { get; set; }
    }
}
