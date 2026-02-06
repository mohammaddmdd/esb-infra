using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models.ResponseModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models
{
    internal class ResponseTest
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public ResponseResultTest Result { get; set; }
    }
}
