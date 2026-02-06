using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels
{
    public class ResponseConfidenceStatus
    {
        [JsonProperty("confidence")]
        public long? Confidence { get; set; }

        [JsonProperty("verifyStatus")]
        public long? VerifyStatus { get; set; }

        [JsonProperty("isLive")]
        public bool? IsLive { get; set; }

        [JsonProperty("liveConfidence")]
        public decimal? LiveConfidence { get; set; }
    }
}
