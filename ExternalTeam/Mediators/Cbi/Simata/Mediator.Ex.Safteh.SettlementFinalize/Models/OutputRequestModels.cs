using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.SettlementFinalize.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("signedPdf")]        
        public string SignedPdf { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        { 
            if(inputRequest == null) return null;

            return new OutputRequest
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = inputRequest.SignedPdf
            };
        }
    }
}
