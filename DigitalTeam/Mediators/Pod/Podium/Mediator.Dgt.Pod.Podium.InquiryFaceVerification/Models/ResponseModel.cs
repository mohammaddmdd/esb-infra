using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models
{
    public class Response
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
        public int? Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public ResponseResult Result{ get; set; }
    }
}



