using Mediator.Ex.Chakad.Deactivation.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.Deactivation.Models
{
    public class OutputRequest
    {

        [JsonProperty("customer")]
        public CustomerOutputRequest Customer { get; set; }

        [JsonProperty("organization", NullValueHandling = NullValueHandling.Ignore)]
        public OrganizationOutputRequest Organization { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("requestDateTime")]
        public string RequestDateTime { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                BankCode = inputRequest.BankCode,
                LegalStamp = inputRequest.LegalStamp,
                RequestDateTime = inputRequest.RequestDateTime,
                TokenType = inputRequest.TokenType,
                Customer = CustomerOutputRequest.Set(inputRequest.Customer),
                Organization = OrganizationOutputRequest.Set(inputRequest.Organization),
            };
        }
    }
}
