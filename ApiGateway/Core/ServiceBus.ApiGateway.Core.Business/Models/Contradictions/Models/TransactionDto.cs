using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models
{
    public class TransactionDto
    {
        public string TransactionId { get; set; }
        public DateTime InsertDate { get; set; }
        public int ClientId { get; set; }
        public bool Irreversible { get; set; }
        public DateTime? PaymentTimeout { get; set; }
        public bool SkipFailedReverse { get; set; }
        public string EsbRequestZone { get; set; }
        public string EsbResponseTimes { get; set; }
        public int? ModuleApiId { get; set; }
        public int? ModuleId { get; set; }
        public string ProxyResponseTimes { get; set; }
        public DateTime? RequestDateTime { get; set; }
        public string RequestUrl { get; set; }
        public int? EsbResponseRsCode { get; set; }
        public string RequestBody { get; set; }
        public string RequestId { get; set; }
        public string ResponseBody { get; set; }
        public TransactionState? State { get; set; }
        public string TransactionKindStep { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public string ReversedObject { get; set; }
        public int ReusedCount { get; set; }
        public byte[] RowVersion { get; set; }

        public string ErrorData { get; set; }
    }
}
