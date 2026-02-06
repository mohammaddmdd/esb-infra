using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels
{
    internal class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }
}
