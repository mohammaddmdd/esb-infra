using Newtonsoft.Json;

namespace Mediator.Ex.Walex.Confirm.Models
{
    public class OutputRequest
    {
        [JsonProperty("identifier")]
        public string Identifier { get; set; }

        [JsonProperty("identifier_type")]
        public int IdentifierType { get; set; }

        [JsonProperty("payment_id")]
        public string PaymentId { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }


        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest {
                Amount=inputRequest.Amount,
                Source=inputRequest.Source,
                PaymentId=inputRequest.PaymentId, 
                Identifier= inputRequest.Identifier,
                Description=inputRequest.Description,   
                IdentifierType=inputRequest.IdentifierType,
            };
        }
    }
}
