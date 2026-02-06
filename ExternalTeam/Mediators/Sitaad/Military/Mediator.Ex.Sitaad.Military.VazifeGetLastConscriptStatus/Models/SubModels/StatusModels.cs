using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.VazifeGetLastConscriptStatus.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
