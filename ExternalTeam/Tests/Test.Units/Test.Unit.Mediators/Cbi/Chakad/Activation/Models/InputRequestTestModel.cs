using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Models
{
    public class InputRequestTest
    {
        [JsonProperty("RequestType")]
        public int RequestType { get; set; }

        [JsonProperty("MobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("SimlessIdentifier")]
        public string SimlessIdentifier { get; set; }

        [JsonProperty("Customer")]
        public CustomerInputRequestTest Customer { get; set; }

        [JsonProperty("Organization")]
        public OrganizationInputRequestTest Organization { get; set; }

        [JsonProperty("LegalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("TokenType")]
        public int TokenType { get; set; }

        [JsonProperty("BankCode")]
        public string BankCode { get; set; }

        [JsonProperty("RequestDateTime")]
        public string RequestDateTime { get; set; }

        [JsonProperty("ChallengeCode")]
        public string ChallengeCode { get; set; }

        [JsonProperty("ActivationTicketId")]
        public string ActivationTicketId { get; set; }

        [JsonProperty("Sign")]
        public SignInputRequestTest Sign { get; set; }
    }
}
