using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
        
        [JsonProperty("statusText")]
        public string StatusText { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("result")]
        public ResponseStatusInformation Result { get; set; } 
    }
}
