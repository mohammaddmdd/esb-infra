using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.FaceVerification.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }
}
