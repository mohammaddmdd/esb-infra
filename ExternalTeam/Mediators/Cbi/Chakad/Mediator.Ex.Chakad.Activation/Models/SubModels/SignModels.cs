using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Chakad.Activation.Models.SubModels
{
    public partial class SignInputRequest
    {
        [JsonProperty("Cms")]
        public string Cms { get; set; }

        [JsonProperty("SigningStatus", Required = Required.Always)]
        public int SigningStatus { get; set; }

        [JsonProperty("SignerShahabId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string SignerShahabId { get; set; }

        [JsonProperty("TokenType", Required = Required.Always)]
        public int TokenType { get; set; }

        [JsonProperty("SignerOrganizationShahabId")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty("LegalStamp", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int LegalStamp { get; set; }

        [JsonProperty("SignDate", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(14:14)=>1114;NonEmptyString=>1313;NumericString=>1194;PDateTime(yyyyMMddHHmmss)=>1207")]

        public string SignDate { get; set; }
    }

    public partial class SignOutputRequest
    {
        [JsonProperty("cms")]
        public string Cms { get; set; }

        [JsonProperty("signingStatus")]
        public int SigningStatus { get; set; }

        [JsonProperty("signerShahabId")]
        public string SignerShahabId { get; set; }

        [JsonProperty("tokenType")]
        public string TokenType { get; set; }

        [JsonProperty("signerOrganizationShahabId")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("signDate")]
        public string SignDate { get; set; }

        public static SignOutputRequest Set(SignInputRequest signInputRequest)
        {
            if (signInputRequest == null) return null;
            return new SignOutputRequest
            {
                Cms = signInputRequest.Cms,
                LegalStamp = signInputRequest.LegalStamp,
                TokenType = signInputRequest.TokenType.ToSafeString(),
                SignDate = signInputRequest.SignDate,
                SignerOrganizationShahabId = string.IsNullOrEmpty(signInputRequest.SignerOrganizationShahabId) ? string.Empty : signInputRequest.SignerOrganizationShahabId,
                SignerShahabId = signInputRequest.SignerShahabId,
                SigningStatus = signInputRequest.SigningStatus
            };
        }
    }
}
