using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.BcpTopupTransactions
{
    public class BcpTopupTransaction : BaseTransactionModel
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
        public string ErrorCode { get; set; }
    }
}
