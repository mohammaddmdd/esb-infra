using Newtonsoft.Json;

namespace Mediator.In.Core.InquiryLoanFileNumber.Models
{
    public class EsbResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }
    }
}
