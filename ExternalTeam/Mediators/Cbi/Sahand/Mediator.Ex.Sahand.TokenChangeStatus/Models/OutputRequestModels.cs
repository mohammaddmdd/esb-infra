using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models
{
    public class OutputRequest
    {

        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        public static OutputRequest CreateOutputRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Status = inputRequest.Status,
                TokenRequestorId = inputRequest.TokenRequestorId,
                TokenUniqueReference = inputRequest.TokenUniqueReference,
                Trace = inputRequest.Trace,
            };
        }
    }
}
