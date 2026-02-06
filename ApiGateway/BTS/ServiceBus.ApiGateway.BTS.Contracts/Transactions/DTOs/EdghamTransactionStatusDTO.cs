using Newtonsoft.Json;
using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs
{
    public class EdghamTransactionStatusDTO
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("TransactionDate")]
        public DateTime TransactionDate { get; set; }
        [JsonProperty("TransactionStatus")]
        public string TransactionStatus { get; set; }  
        [JsonProperty("TransactionRefNumber")]
        public string TransactionRefNumber { get; set; }
    }
}
