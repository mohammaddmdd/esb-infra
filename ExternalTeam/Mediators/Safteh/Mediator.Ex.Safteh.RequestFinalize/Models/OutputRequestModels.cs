using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.RequestFinalize.Models
{
    public class OutputRequest
    {
        [JsonProperty("signed_issue_pdf")]
        public string SignedIssuePdf { get; set; }

        [JsonProperty("payment_id")]
        public long? PaymentId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            return new OutputRequest
            {
                SignedIssuePdf = inputRequest.SignedIssuePdf,
                PaymentId = inputRequest.PaymentId
            };
        }
    }
}
