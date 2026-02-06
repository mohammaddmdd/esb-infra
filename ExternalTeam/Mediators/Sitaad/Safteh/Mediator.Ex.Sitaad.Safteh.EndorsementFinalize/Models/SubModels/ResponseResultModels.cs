using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
// This matches the code search result and project structure.