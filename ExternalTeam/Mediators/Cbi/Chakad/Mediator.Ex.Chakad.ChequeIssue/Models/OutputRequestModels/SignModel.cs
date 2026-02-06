using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputSign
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

        internal static OutputSign Set(InputSign inputSign)
        {
            if (inputSign == null)
                return null;

            return new OutputSign
            {
                Cms = inputSign.Cms,
                SigningStatus = inputSign.SigningStatus,
                SignerShahabId = inputSign.SignerShahabId,
                TokenType = inputSign.TokenType,
                SignerOrganizationShahabId = string.IsNullOrEmpty(inputSign.SignerOrganizationShahabId) ? string.Empty : inputSign.SignerOrganizationShahabId,
                LegalStamp = inputSign.LegalStamp,
                SignDate = inputSign.SignDate
            };
        }
    }
}
