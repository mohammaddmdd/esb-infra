using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class BcpTopUpTransaction : TransactionObject
    {
        public string Guid { get; set; }
        public string Sender { get; set; }
        public string JwtToken { get; set; }
        public string ProductId { get; set; }
        public int? OperatorId { get; set; }
        public string PAN { get; set; }
        public int? ChargeType { get; set; }
        public long? Amount { get; set; }
        public string MobileNumber { get; set; }
        public string ChargeMobileNumber { get; set; }
        public int? TopupType { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string RequestDate { get; set; }
        public string RequestTime { get; set; }
        public string TerminalType { get; set; }
        public string TerminalCode { get; set; }
        public string ReceivedDt { get; set; }
        public string TransactionId { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
    }
}
