using Newtonsoft.Json;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels
{
    public class SignInputRequestTest
    {
        public string Cms { get; set; }
        public int SigningStatus { get; set; }
        public string SignerShahabId { get; set; }
        public int TokenType { get; set; }
        public string SignerOrganizationShahabId { get; set; }
        public int LegalStamp { get; set; }
        public string SignDate { get; set; }
    }

    public class SignOutputRequestTest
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

        public static SignOutputRequestTest Set(SignInputRequestTest signInputRequest)
        {
            if (signInputRequest == null) return null;
            return new SignOutputRequestTest
            {
                Cms = signInputRequest.Cms,
                LegalStamp = signInputRequest.LegalStamp,
                TokenType = signInputRequest.TokenType.ToSafeString(),
                SignDate = signInputRequest.SignDate,
                SignerOrganizationShahabId = signInputRequest.SignerOrganizationShahabId,
                SignerShahabId = signInputRequest.SignerShahabId,
                SigningStatus = signInputRequest.SigningStatus
            };
        }
    }
}
