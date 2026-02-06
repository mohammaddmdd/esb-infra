using Newtonsoft.Json;

namespace Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public ResponseData Data { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
