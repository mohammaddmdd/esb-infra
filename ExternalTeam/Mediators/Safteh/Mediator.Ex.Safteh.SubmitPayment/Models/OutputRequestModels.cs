using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.SubmitPayment.Models
{
    public class OutputRequest
    {
        [JsonProperty("payment_id")]
        public long PaymentId { get; set; }
        
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest 
            {
                PaymentId = inputRequest.PaymentId
            };
        }
    }
}
