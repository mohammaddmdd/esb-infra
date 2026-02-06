using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.MandateTransaction.Models
{
    public class ResponseModel
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }
        [JsonProperty("transactionStatus")]
        public string TransactionStatus { get; set; }
        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }
    }
    public class ErrorResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("errors")]
        public Errors Errors { get; set; }

    }
    public class Errors
    {
        public string[] MandateUniqueNumber { get; set; }
        public string[] BillId { get; set; }
        public string[] DepositNumber { get; set; }
        public string[] Amount { get; set; }
    }
}