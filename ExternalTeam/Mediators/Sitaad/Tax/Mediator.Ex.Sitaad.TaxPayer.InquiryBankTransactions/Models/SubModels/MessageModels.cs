using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models.SubModels
{
    public class ResponseMessage
    {
        [JsonProperty("mid")]
        public long? MessageId { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }
    }
}
