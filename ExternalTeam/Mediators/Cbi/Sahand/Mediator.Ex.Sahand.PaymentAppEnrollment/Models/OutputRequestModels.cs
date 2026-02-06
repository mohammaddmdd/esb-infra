using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Sahand.PaymentAppEnrollment.Models.SubModels;

namespace Mediator.Ex.Sahand.PaymentAppEnrollment.Models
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

        [JsonProperty("encDeviceInfo")]
        public DigitalEnvelope EncDeviceInfo { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, DigitalEnvelope encryptedDeviceInfo)
        {
            if (inputRequest is null || encryptedDeviceInfo is null)
                return null;

            return new OutputRequest()
            {
                EncDeviceInfo = encryptedDeviceInfo,
                NationalCode = inputRequest.NationalCode,
                PaymentAppInstanceId = inputRequest.PaymentAppInstanceId,
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong()

            };
        }
    }
}
