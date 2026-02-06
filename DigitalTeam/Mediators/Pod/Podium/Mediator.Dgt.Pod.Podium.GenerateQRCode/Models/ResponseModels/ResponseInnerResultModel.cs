using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResponseModels
{
    internal class ResponseInnerResult
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("base64")]
        public string Base64 { get; set; }
    }
}