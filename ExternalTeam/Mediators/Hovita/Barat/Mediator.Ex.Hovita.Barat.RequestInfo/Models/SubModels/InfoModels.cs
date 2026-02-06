using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.RequestInfo.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
        
        [JsonProperty("requestType")]
        public string RequestType { get; set; }

        [JsonProperty("requesterNN")]
        public string RequestNN { get; set; }

    }
}
