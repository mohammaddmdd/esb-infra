using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models
{
    public class OutputRequestTest
    {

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

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                BankCode = inputRequest.BankCode,
                LegalStamp = inputRequest.LegalStamp,
                RequestDateTime = inputRequest.RequestDateTime,
                TokenType = inputRequest.TokenType,
                Customer = CustomerOutputRequestTest.Set(inputRequest.Customer),
                Organization = OrganizationOutputRequestTest.Set(inputRequest.Organization),
            };
        }
    }
}
