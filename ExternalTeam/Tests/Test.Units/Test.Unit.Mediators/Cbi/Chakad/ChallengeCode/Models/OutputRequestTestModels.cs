using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models.SubTestModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("requestType")]
        public int RequestType { get; set; }

        [JsonProperty("customer")]
        public CustomerTestOutput Customer { get; set; }

        [JsonProperty("organization")]
        public OrganizationTestOutput Organization { get; set; }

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

        internal static OutputRequestTest Create(InputRequestTest input)
        {
            if (input == null) return null;

            return new OutputRequestTest()
            {
                TokenType = input.TokenType,
                RequestType = input.RequestType,
                Customer = CustomerTestOutput.Set(input.Customer),
                Organization = OrganizationTestOutput.Set(input.Organization),
                LegalStamp = input.LegalStamp,
                BankCode = input.BankCode,
                MobileNumber = input.MobileNumber,
                SimlessIdentifier = input.SimlessIdentifier,
                RequestDateTime = input.RequestDateTime,
            };
        }
    }
}
