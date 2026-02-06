using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("requestType")]
        public int RequestType { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("simlessIdentifier")]
        public string SimlessIdentifier { get; set; }

        [JsonProperty("customer")]
        public CustomerOutputRequestTest Customer { get; set; }

        [JsonProperty("organization")]
        public OrganizationOutputRequestTest Organization { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("requestDateTime")]
        public string RequestDateTime { get; set; }

        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }

        [JsonProperty("activationTicketId")]
        public string ActivationTicketId { get; set; }

        [JsonProperty("sign")]
        public SignOutputRequestTest Sign { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                ActivationTicketId = inputRequest.ActivationTicketId,
                ChallengeCode = inputRequest.ChallengeCode,
                BankCode = inputRequest.BankCode,
                LegalStamp = inputRequest.LegalStamp,
                MobileNumber = inputRequest.MobileNumber,
                RequestDateTime = inputRequest.RequestDateTime,
                RequestType = inputRequest.RequestType,
                SimlessIdentifier = inputRequest.SimlessIdentifier,
                TokenType = inputRequest.TokenType,
                Customer = CustomerOutputRequestTest.Set(inputRequest.Customer),
                Organization = OrganizationOutputRequestTest.Set(inputRequest.Organization),
                Sign = SignOutputRequestTest.Set(inputRequest.Sign)
            };
        }
    }
}
