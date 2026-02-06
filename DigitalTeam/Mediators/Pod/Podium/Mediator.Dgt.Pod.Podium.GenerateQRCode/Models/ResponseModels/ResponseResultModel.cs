using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResponseModels
{
    internal class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }
    }
}