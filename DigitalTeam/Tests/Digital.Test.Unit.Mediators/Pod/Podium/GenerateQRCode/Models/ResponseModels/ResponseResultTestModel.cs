using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResponseModels
{
    public class ResponseResultTest
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }
    }
}