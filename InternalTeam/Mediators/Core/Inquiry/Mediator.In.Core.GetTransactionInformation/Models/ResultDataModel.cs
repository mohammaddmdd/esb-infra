using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;


namespace Mediator.In.Core.GetTransactionInformation.Models
{
  
    public class   ResultDataModel
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("TransactionDate")]
        public DateTime? TransactionDate { get; set; }

        [JsonProperty("TRANSACTIONSTATUS")]
        private decimal? TransactionStatus1
        {
            set { TransactionStatus = (value == null ? (TransactionState?)null : (TransactionState)Convert.ToInt32(value)); }
        }
        public TransactionState? TransactionStatus { get; set; }

        [JsonProperty("TransactionKind")]
        public string TransactionKind { get; set; }
        [JsonProperty("DocumentNumber")]
        public string DocumentNumber { get; set; }
        [JsonProperty("ModuleApiId")]
        public long? ModuleApiId { get; set; }
    }
    
}
