using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainChargingTransaction
    {
        public string TransactionId { get; set; }
        public string SerialNum { get; set; }
        public string Pin { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public int ProductId { get; set; }
        public string ProductItems { get; set; }
        public string CompanyCode { get; set; }
        public int ChargeCount { get; set; }
        public long ChargeAmt { get; set; }
        public string PAN { get; set; }
        public string BranchIndex { get; set; }
        public string RegionIndex { get; set; }
        public string RequestDate { get; set; }
        public string RequestTime { get; set; }
        public string TerminalType { get; set; }
        public bool IsSuccess { get; set; }
        public string jwtToken { get; set; }
        public int DataKind { get; set; }
        public string DataKindName { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public string TerminalId { get; set; }
        public string EndPointAddress { get; set; }
    }
}
