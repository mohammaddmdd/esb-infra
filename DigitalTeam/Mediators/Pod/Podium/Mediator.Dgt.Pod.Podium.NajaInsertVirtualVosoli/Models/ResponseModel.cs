using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models
{
    public class Response
    {
        [JsonProperty(PropertyName = "hasError")]
        public bool? HasError { get; set; }

        [JsonProperty(PropertyName = "messageId")]
        public long? MessageId { get; set; }

        [JsonProperty(PropertyName = "referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty(PropertyName = "errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty(PropertyName = "count")]
        public int? Count { get; set; }

        [JsonProperty(PropertyName = "ott")]
        public string Ott { get; set; }

        [JsonProperty(PropertyName = "result")]
        public ResponseResult Result { get; set; }

        [JsonProperty(PropertyName = "message")]
        public string Message { get; set; }
    }
}
