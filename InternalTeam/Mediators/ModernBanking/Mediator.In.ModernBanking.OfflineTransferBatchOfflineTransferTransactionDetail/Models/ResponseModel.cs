using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.OfflineTransferBatchOfflineTransferTransactionDetail.Models
{
    public class ResponseModel
    {
        [JsonProperty("transactions")]
        public List<BatchTransferTransactionDetailResponse> Transactions { get; set; }
    }

    public class BatchTransferTransactionDetailResponse
    {
        [JsonProperty("destinationNumber")]
        public string DestinationNumber { get; set; }

        [JsonProperty("destinationHolderFullName")]
        public string DestinationHolderFullName { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("finalMessage")]
        public string FinalMessage { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("transactionDescription")]
        public string TransactionDescription { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
    }
}