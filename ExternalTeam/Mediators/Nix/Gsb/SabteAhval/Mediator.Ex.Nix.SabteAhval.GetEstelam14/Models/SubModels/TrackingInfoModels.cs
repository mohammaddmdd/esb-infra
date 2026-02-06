using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels
{
    public class TrackingInfoResponse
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

    public class TrackingInfoResult
    {
        public string RequestTime { get; set; }

        public string ResponseTime { get; set; }

        public string ConversationId { get; set; }

        public string Signature { get; set; }

        public static TrackingInfoResult Create(TrackingInfoResponse trackingInfo)
        {
            if (trackingInfo is null)
                return null;

            return new TrackingInfoResult
            { 
                RequestTime = trackingInfo.RequestTime, 
                ResponseTime = trackingInfo.ResponseTime, 
                ConversationId = trackingInfo.ConversationId, 
                Signature = trackingInfo.Signature 
            };
        }
    }
}
