using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Sahand.DeliverActivationCode.Models.SubModels;

namespace Mediator.Ex.Sahand.DeliverActivationCode.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]        
        public long Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("encActivationCode")]
        public DigitalEnvelope EncActivationCode { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, DigitalEnvelope encActivationCode)
        {
            if (inputRequest is null || encActivationCode is null)
                return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                CorrelationId = inputRequest.CorrelationId,
                TokenUniqueReference = inputRequest.TokenUniqueReference,
                EncActivationCode = encActivationCode
            };
        }
    }
}
