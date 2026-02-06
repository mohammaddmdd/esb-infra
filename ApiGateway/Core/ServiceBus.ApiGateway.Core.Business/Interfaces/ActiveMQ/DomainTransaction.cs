using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IMessageToHandle { }

    public class ReverseInProgressTransaction : BatchTransaction { }

	public class BatchTransaction : IMessageToHandle
    {
        public BatchTransaction()
        {
            IsSync = false;
        }
        public string RequestId { get; set; }
        public string NMSCorrelationID { get; set; }
        public int RetryCount { get; set; }
        public int ClientId { get; set; }
        public int Zone { get; set; }
        public long Delay { get; set; }
        public List<SingleTransaction> ToProcess { get; set; }
        public bool IsProcessCompleted { get; set; }
        public bool IsSync { get; set; }
    }

    public class SingleTransaction
    {
        public string DataToProceed { get; set; }
        public DomainTransaction DomainTransaction { get; set; }
        public int ProcessId { get; set; }
    }

    [Serializable]
    public class DomainTransaction
    {
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("ClientId")]
        public int ClientId { get; set; }
        [JsonProperty("Index")]
        public int Index { get; set; }
        [JsonProperty("DataKind")]
        public int DataKind { get; set; }
        [JsonProperty("DataKindName")]
        public string DataKindName { get; set; }
        [JsonProperty("RequestId")]
        public string RequestId { get; set; }
        [JsonProperty("RequestZone")]
        public string RequestZone { get; set; }
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
        [JsonProperty("CreateDateTime")]
        public DateTime CreateDateTime { get; set; }
        [JsonProperty("SkipFailedReverse")]
        public bool SkipFailedReverse { get; set; }
        [JsonProperty("Irreversible")]
        public bool Irreversible { get; set; }
        [JsonProperty("PaymentTimeout")]
        public int PaymentTimeout { get; set; }
        [JsonProperty("ExtraData")]
        public string ExtraData { get; set; }
        [JsonProperty("IsAllSubTrxSuccess")]
        public bool IsAllSubTrxSuccess { get; set; }
        [JsonProperty("State")]
        public TransactionState? State { get; set; }
        [JsonProperty("SenderNodeKey")]
        public string SenderNodeKey { get; set; }
        //[JsonProperty("SenderNodeCreationDateTime")]
        //public DateTime? SenderNodeCreationDateTime { get; set; }
        public DateTime IssueDate { get; set; }
    }
}
