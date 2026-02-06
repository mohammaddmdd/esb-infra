using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }
    }
}
