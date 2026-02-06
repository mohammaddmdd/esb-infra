using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Sahand.TokenKeyReplenishment.Models.SubModels;

namespace Mediator.Ex.Sahand.TokenKeyReplenishment.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("encLastAtc")]
        public DigitalEnvelope EncLastAtc { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, DigitalEnvelope digitalEnvelope)
        {
            if (inputRequest is null || digitalEnvelope is null)
                return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                TokenUniqueReference= inputRequest.TokenUniqueReference,
                EncLastAtc = digitalEnvelope,
            };
        }
    }
}
