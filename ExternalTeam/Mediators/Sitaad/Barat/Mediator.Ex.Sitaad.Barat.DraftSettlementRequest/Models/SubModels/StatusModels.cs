using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementRequest.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}