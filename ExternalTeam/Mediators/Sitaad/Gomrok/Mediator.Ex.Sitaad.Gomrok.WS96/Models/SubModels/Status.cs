using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Models.Submodels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
