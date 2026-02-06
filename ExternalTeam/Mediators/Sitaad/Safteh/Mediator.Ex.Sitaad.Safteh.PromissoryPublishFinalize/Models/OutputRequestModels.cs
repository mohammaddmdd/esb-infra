using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                RequestId = input.RequestId,
                SignedPdf = input.SignedPdf,
                PaymentId = input.PaymentId.ToSafeString()
            };
        }
    }
}