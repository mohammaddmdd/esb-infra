using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest {
               RequestId=inputRequest.RequestId,
               SignedPdf=inputRequest.SignedPdf
            };
        }
    }
}
