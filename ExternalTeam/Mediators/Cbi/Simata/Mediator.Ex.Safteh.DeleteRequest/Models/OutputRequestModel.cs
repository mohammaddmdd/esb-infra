using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.DeleteRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("operationType")]
        public string OperationType { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }

        internal static OutputRequest Create(InputRequest request)
        {
            if (request == null) return null;

            return new OutputRequest
            {
                OperationType=request.OperationType,
                RequestId=request.RequestId,
                SignedPdf=request.SignedPdf
            };
        }
    }
}
