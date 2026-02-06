using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Models.SubModels
{
    public partial class SignInputRequestTest
    {
        [JsonProperty("Cms")]
        public string Cms { get; set; }

        [JsonProperty("SigningStatus")]
        public int SigningStatus { get; set; }

        [JsonProperty("SignerShahabId", Required = Required.Always)]
        public string SignerShahabId { get; set; }

        [JsonProperty("TokenType", Required = Required.Always)]
        public int TokenType { get; set; }

        [JsonProperty("SignerOrganizationShahabId")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty("LegalStamp", Required = Required.Always)]
        public int LegalStamp { get; set; }

        [JsonProperty("SignDate")]
        public string SignDate { get; set; }
    }

    public partial class SignOutputRequestTest
    {
        [JsonProperty("cms")]
        public string Cms { get; set; }

        [JsonProperty("signingStatus")]
        public int SigningStatus { get; set; }

        [JsonProperty("signerShahabId")]
        public string SignerShahabId { get; set; }

        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("signerOrganizationShahabId")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("signDate")]
        public string SignDate { get; set; }

        public static SignOutputRequestTest Set(SignInputRequestTest signInputRequest)
        {
            if (signInputRequest == null) return null;
            return new SignOutputRequestTest
            {
                Cms = signInputRequest.Cms,
                LegalStamp = signInputRequest.LegalStamp,
                TokenType = signInputRequest.TokenType,
                SignDate = signInputRequest.SignDate,
                SignerOrganizationShahabId = signInputRequest.SignerOrganizationShahabId,
                SignerShahabId = signInputRequest.SignerShahabId,
                SigningStatus = signInputRequest.SigningStatus
            };
        }
    }
}
