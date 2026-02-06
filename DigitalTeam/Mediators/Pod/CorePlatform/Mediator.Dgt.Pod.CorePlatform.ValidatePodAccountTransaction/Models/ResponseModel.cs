using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("count")]
        public int? Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public ResponsePodValidationAccount Result { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }


    }
}