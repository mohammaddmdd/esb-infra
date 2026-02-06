using Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResponseModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    public class ResponseTest
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("count")]
        public int? Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public ResponseMatchedDeposit Result { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }
    }
}