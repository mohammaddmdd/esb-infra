using Newtonsoft.Json;

namespace Mediator.Ex.Walex.Rollback.Models
{
    public class OutputRequest
    {
        [JsonProperty("payment_id")]
        public string PaymentId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest()
            {
                PaymentId = inputRequest.PaymentId,
                Description = inputRequest.Description
            };
        }
    }
}
