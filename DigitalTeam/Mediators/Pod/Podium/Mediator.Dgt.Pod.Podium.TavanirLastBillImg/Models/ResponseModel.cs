using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models
{
    public class Response //خروجی سرویس دهنده
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("count")]
        public int? Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("scProductId")]
        public long? ScProductId { get; set; }

        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

       
    }
}
