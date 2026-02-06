using Newtonsoft.Json;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels
{
    public class ResponseInquiryDebitResult
    {
        [JsonProperty("responseType")]
        public string ResponseType { get; set; }

        [JsonProperty("responseDesc")]
        public string ResponseDesc { get; set; }

        [JsonProperty("subscriber")]
        public string Subscriber { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("billId")]
        public string BillId { get; set; }

        [JsonProperty("payId")]
        public string PayId { get; set; }

        [JsonProperty("period")]
        public string Period { get; set; }

        [JsonProperty("refId")]
        public string RefId { get; set; }
    }
}
