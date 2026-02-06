using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels
{
    public class ResponseStatusInformation
    {
        [JsonProperty("businessId")]
        public string BusinessId { get; set; }

        [JsonProperty("comparisonState")]
        public string ComparisonState { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("requestStatusCode")]
        public long? RequestStatusCode { get; set; }

        [JsonProperty("requestStatusText")]
        public string RequestStatusText { get; set; }

        [JsonProperty("requestTime")]
        public string RequestTime { get; set; }

        [JsonProperty("responseTime")]
        public string ResponseTime { get; set; }

        [JsonProperty("retryCount")]
        public long? RetryCount { get; set; }

        [JsonProperty("tracker")]
        public string Tracker { get; set; }

        [JsonProperty("result")]
        public ResponseAiResult Result { get; set; } //=>ResponseAiResult
    }
}
