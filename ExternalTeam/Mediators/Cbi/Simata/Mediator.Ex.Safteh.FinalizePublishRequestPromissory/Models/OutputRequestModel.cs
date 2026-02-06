using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }
        [JsonProperty("paymentId")]
        public long PaymentId { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;
            return new OutputRequest
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = inputRequest.SignedPdf,
                PaymentId = inputRequest.PaymentId
            };
        }
    }
}
