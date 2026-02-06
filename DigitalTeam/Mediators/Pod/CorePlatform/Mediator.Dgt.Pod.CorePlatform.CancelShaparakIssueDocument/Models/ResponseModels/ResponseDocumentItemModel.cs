using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models.ResponseModels
{
    public class ResponseDocumentItem
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("accountName")]
        public string AccountName { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("debtor")]
        public bool? Debtor { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("afterTxAmount")]
        public decimal? AfterTxAmount { get; set; }

        [JsonProperty("withdrawableAccountAmount")]
        public decimal? WithdrawableAccountAmount { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }
    }
}
