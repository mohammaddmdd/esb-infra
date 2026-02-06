using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models
{
    public class InputRequestTest
    {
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

    }
}
