using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResponseModels
{
    public class ResponseInnerResultTest
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("base64")]
        public string Base64 { get; set; }
    }
}