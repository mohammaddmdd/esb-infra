using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
