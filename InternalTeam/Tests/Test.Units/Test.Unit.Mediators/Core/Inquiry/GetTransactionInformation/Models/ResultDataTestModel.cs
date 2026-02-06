
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Models
{
    public class ResultDataTestModel
    {
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
        [JsonProperty("TransactionDate")]
        public DateTime TransactionDate { get; set; }
        [JsonProperty("TransactionStatus")]
        public TransactionState TransactionStatus { get; set; }
        [JsonProperty("TransactionKind")]
        public TransactionKind TransactionKind { get; set; }
        [JsonProperty("DocumentNumber")]
        public string DocumentNumber { get; set; }
    }
}
