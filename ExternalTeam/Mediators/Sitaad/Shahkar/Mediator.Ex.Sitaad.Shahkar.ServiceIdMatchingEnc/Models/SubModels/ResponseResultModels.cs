using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
