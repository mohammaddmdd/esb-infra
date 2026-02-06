using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models.ResponseModels
{
    public class ResponseInnerResultTest
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }
}
