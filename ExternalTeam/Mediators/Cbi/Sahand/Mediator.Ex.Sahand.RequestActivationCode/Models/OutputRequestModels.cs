using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Sahand.RequestActivationCode.Models.SubModels;

namespace Mediator.Ex.Sahand.RequestActivationCode.Models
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

        [JsonProperty("encActivationMethod")]
        public DigitalEnvelope EncActivationMethod { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, DigitalEnvelope encryptedActivationMethod)
        {
            if (inputRequest is null || encryptedActivationMethod is null)
                return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                CorrelationId = inputRequest.CorrelationId,
                TokenUniqueReference = inputRequest.TokenUniqueReference,
                EncActivationMethod = encryptedActivationMethod
            };
        }
    }
}
