using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sahand.TokenDelete.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }
       
        [JsonProperty("tokenRequestorId")]
        public long TokenRequestorId { get; set; }
        
        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                TokenRequestorId = inputRequest.TokenRequestorId.ToSafeLong(),
                TokenUniqueReference=inputRequest.TokenUniqueReference  
            };
        }
    }
}
