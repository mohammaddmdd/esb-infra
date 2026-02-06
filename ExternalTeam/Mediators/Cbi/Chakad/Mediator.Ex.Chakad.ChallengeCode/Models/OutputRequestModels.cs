using Mediator.Ex.Chakad.ChallengeCode.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.ChallengeCode.Models
{
    public class OutputRequest
    {
        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("requestType")]
        public int RequestType { get; set; }

        [JsonProperty("customer")]
        public CustomerOutput Customer { get; set; }

        [JsonProperty("organization")]
        public OrganizationOutput Organization { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("simlessIdentifier")]
        public string SimlessIdentifier { get; set; }
        
        [JsonProperty("requestDateTime")]
        public string RequestDateTime { get; set; }

        internal static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;

            return new OutputRequest()
            {
                TokenType = input.TokenType,
                RequestType = input.RequestType,
                Customer = CustomerOutput.Set(input.Customer),
                Organization = OrganizationOutput.Set(input.Organization),
                LegalStamp = input.LegalStamp,
                BankCode = input.BankCode,
                MobileNumber = input.MobileNumber,
                SimlessIdentifier = input.SimlessIdentifier,
                RequestDateTime = input.RequestDateTime,
            };
        }
    }
}
