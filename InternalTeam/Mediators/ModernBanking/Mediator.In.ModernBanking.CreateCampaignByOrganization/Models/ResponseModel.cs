using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.CreateCampaignByOrganization.Models
{
    public class ResponseModel
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("recordVersion")]
        public string RecordVersion { get; set; }
    }
}
