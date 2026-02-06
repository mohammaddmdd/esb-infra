using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainDirectChargingTransaction
    {
        public string Guid { get; set; }
        public string ProductId { get; set; }
        public int? ChargeType { get; set; }
        public int? TopUpType { get; set; }
        public long? Amount { get; set; }
        public string PAN { get; set; }
        public string MobileNumber { get; set; }
        public string NationalCode { get; set; }
        public int? CompanyCode { get; set; }
        public string Desc { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string BranchIndex { get; set; }
        public string RegionIndex { get; set; }
        public string RequestDate { get; set; }
        public string RequestTime { get; set; }
        public string TerminalType { get; set; }
        public string TransactionId { get; set; }
        public string Sender { get; set; }
        public string ReceivedDt { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string JwtToken { get; set; }
        public string ErrorCode { get; set; }
        public string EndPointAddress { get; set; }

    }
}
