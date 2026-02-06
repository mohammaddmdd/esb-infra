using Mediator.Ex.Sahand.Provisioning.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.Provisioning.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("panUniqueReference")]
        public string PanUniqueReference { get; set; }

        [JsonProperty("encCvv2", NullValueHandling = NullValueHandling.Ignore)]
        public DigitalEnvelope EncCvv2 { get; set; }

        [JsonProperty("termsAndConditionsAcceptance")]
        public int? TermsAndConditionsAcceptance { get; set; }

        [JsonProperty("paymentAppInstanceId")]
        public string PaymentAppInstanceId { get; set; }

        [JsonProperty("encTokenUniqueReference", NullValueHandling = NullValueHandling.Ignore)]
        public DigitalEnvelope EncTokenUniqueReference { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, DigitalEnvelope cvv2DigitalEnvelop = null, DigitalEnvelope tokenDigitalEnvelop = null)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                EncCvv2 = cvv2DigitalEnvelop,
                PanUniqueReference = inputRequest.PanUniqueReference,
                TermsAndConditionsAcceptance = inputRequest.TermsAndConditionsAcceptance,
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                PaymentAppInstanceId = inputRequest.PaymentAppInstanceId,
                EncTokenUniqueReference = tokenDigitalEnvelop,
            };
        }
    }
}
