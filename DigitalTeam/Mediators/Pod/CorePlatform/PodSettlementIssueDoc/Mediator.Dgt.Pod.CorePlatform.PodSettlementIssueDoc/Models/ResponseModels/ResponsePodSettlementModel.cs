using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels
{
    public class ResponsePodSettlement
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonProperty("customerProfileSrv")]
        public ResponceCustomerProfile CustomerProfileServer { get; set; }

        [JsonProperty("settleDate")]
        public long? SettleDate { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("currency")]
        public ResponseBaseCurrency Currency { get; set; }

        [JsonProperty("toolCode")]
        public string ToolCode { get; set; }

        [JsonProperty("toolId")]
        public string ToolId { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }

        [JsonProperty("doneDate")]
        public long? DoneDate { get; set; }

        [JsonProperty("settlementLogSrvs")]
        public List<ResponseSettlementLog> SettlementLogServer { get; set; }

        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonProperty("walletSrv")]
        public ResponseWallet WalletServer { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("detailType")]
        public ResponseDetailType DetailType { get; set; }

        [JsonProperty("sourceDescription")]
        public string SourceDescription { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("instant")]
        public bool? Instant { get; set; }

        [JsonProperty("sendToBankDate")]
        public long? SendToBankDate { get; set; }

        [JsonProperty("invoiceIds")]
        public List<string> InvoiceIds { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("caller")]
        public ResponseCaller Caller { get; set; }

        [JsonProperty("esbRequestTransactionId")]
        public string EsbRequestTransactionId { get; set; }

        [JsonProperty("returnDepositNumber")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty("documentItemId")]
        public long? DocumentItemId { get; set; }

    }
}
