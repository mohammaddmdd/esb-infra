using Newtonsoft.Json;
using Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models
{
    internal class Response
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
        public ResponseResult Result { get; set; }
    }
}
