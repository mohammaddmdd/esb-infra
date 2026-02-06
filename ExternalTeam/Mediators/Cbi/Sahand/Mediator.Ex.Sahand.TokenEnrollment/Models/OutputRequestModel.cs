using Mediator.Ex.Sahand.TokenEnrollment.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.TokenEnrollment.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("paymentAppInstanceId")]
        public string PaymentAppInstanceId { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("encCardInfo")]
        public DigitalEnvelope EncCardInfo { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest, DigitalEnvelope digitalEnvelope)
        {
            if (inputRequest is null || digitalEnvelope is null)
                return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                PaymentAppInstanceId = inputRequest.PaymentAppInstanceId,
                NationalCode = inputRequest.NationalCode,
                EncCardInfo = digitalEnvelope,
            };
        }
    }
}
