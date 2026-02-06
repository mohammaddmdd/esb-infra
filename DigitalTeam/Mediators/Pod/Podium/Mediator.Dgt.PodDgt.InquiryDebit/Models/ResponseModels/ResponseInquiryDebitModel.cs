using Newtonsoft.Json;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels
{
    public class ResponseInquiryDebit
    {
        [JsonProperty("inquiryDebitResult")]
        public ResponseInquiryDebitResult InquiryDebitResult { get; set; }
    }
}
