using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InsertVosoli.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }
    }
}