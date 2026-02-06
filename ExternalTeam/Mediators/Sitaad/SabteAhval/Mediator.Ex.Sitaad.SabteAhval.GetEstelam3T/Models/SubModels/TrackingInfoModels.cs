using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class TrackingInfo
    {
        [JsonProperty("requestTime")]
        public string RequestTime { get; set; }

        [JsonProperty("responseTime")]
        public string ResponseTime { get; set; }

        [JsonProperty("conversationId")]
        public string ConversationId { get; set; }

        [JsonProperty("signature")]
        public string Signature { get; set; }
    }
}