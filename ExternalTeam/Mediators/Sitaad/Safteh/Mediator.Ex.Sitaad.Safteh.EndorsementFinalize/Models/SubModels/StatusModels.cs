using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
// This matches the code search result and project structure.