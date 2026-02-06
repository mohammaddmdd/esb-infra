using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.OfflineTransferReport.Models
{
    public class ResponseModel
    {
        [JsonProperty("items")]
        public List<BatchOfflineTransferReportResponse> Items { get; set; }
    }

    public class BatchOfflineTransferReportResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("sourceDepositNumber")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty("commitssionDepositNumber")]
        public string CommitssionDepositNumber { get; set; }

        [JsonProperty("returnDepositNumber")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty("totalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("transactionCount")]
        public string TransactionCount { get; set; }

        [JsonProperty("creationDateTime")]
        public string CreationDateTime { get; set; }

        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("bankerComment")]
        public string BankerComment { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("branchName")]
        public string BranchName { get; set; }

        [JsonProperty("documentId")]
        public string DocumentId { get; set; }
    }
}