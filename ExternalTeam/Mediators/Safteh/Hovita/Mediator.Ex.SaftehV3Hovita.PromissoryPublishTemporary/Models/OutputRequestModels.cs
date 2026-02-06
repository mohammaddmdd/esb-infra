using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("paymentId")]
        public long PaymentId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest { 
                RequestId= inputRequest.RequestId,
                PaymentId= inputRequest.PaymentId,
            };
        }
    }
}
