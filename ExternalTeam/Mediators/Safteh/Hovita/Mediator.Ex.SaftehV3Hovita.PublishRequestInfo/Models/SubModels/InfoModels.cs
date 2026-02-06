
using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PublishRequestInfo.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        
        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; }
        
        [JsonProperty("requestDTO")]
        public RequestDtoResponse RequestDTO { get; set; }
    }
}
