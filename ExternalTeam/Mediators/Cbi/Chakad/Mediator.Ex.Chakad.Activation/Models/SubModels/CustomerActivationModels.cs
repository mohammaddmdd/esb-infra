using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.Activation.Models.SubModels
{
    public class CustomerActivationOutputRequest
    {
        [JsonProperty("requestType")]
        public int RequestType { get; set; }

        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("customer")]
        public CustomerOutputRequest Customer { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("simlessIdentifier")]
        public string SimlessIdentifier { get; set; }

        [JsonProperty("organization")]
        public OrganizationOutputRequest Organization { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("requestDateTime")]
        public string RequestDateTime { get; set; }

        [JsonProperty("challengeCode")]
        public string ChallengeCode { get; set; }

        [JsonProperty("activationTicketId")]
        public string ActivationTicketId { get; set; }

        public static CustomerActivationOutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;
            return new CustomerActivationOutputRequest
            {
                RequestType = inputRequest.RequestType,
                TokenType = inputRequest.TokenType,
                Customer = CustomerOutputRequest.Set(inputRequest.Customer),
                ActivationTicketId = inputRequest.ActivationTicketId,
                ChallengeCode = inputRequest.ChallengeCode,
                BankCode = inputRequest.BankCode,
                LegalStamp = inputRequest.LegalStamp,
                MobileNumber = inputRequest.MobileNumber,
                RequestDateTime = inputRequest.RequestDateTime,
                SimlessIdentifier = inputRequest.SimlessIdentifier,
                Organization = OrganizationOutputRequest.Set(inputRequest.Organization),
            };
        }
    }
}
