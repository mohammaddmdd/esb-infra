using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels
{
    public class ResponseAiResult
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("callbackTracker")]
        public string CallbackTracker { get; set; }

        [JsonProperty("businessId")]
        public string BusinessId { get; set; }

        [JsonProperty("callbackUrl")]
        public string CallbackUrl { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("videoUrl")]
        public string VideoUrl { get; set; }

        [JsonProperty("imageContentUse")]
        public bool? ImageContentUse { get; set; }

        [JsonProperty("response")]
        public ResponseConfidenceStatus Response { get; set; } 
    }
}
