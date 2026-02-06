using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public long RequestId { get; set; }

        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                RequestId = input.RequestId,
                SignedPdf = input.SignedPdf
            };
        }
    }
}
// Note: Adapted to match the OpenAPI for Promissory Endorsement Finalize. The code search result is for a different API.