using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.FaceVerification.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }
}
