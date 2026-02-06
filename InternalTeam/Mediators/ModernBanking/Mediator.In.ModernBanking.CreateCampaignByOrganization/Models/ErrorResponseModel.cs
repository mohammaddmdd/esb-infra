using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.CreateCampaignByOrganization.Models
{
    public class ErrorResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
