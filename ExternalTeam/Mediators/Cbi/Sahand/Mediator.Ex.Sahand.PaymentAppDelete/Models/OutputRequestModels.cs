using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sahand.PaymentAppDelete.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("paymentAppInstanceId")]
        public string PaymentAppInstanceId { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                PaymentAppInstanceId = inputRequest.PaymentAppInstanceId,
            };
        }
    }
}
