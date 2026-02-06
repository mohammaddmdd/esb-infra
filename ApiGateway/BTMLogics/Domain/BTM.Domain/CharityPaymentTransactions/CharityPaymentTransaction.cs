using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CharityPaymentTransactions
{
    public class CharityPaymentTransaction : BaseTransactionModel
    {
        public string Guid { get; set; }
        public string Sender { get; set; }
        public string JwtToken { get; set; }
        public string ProductId { get; set; }
        public long? Amount { get; set; }
        public string PAN { get; set; }
        public string CompanyCode { get; set; }
        public long? ReferenceNo { get; set; }
        public long? TraceNo { get; set; }
        public string RequestDate { get; set; }
        public string RequestTime { get; set; }
        public string TerminalType { get; set; }
        public string ReceivedDt { get; set; }
        public string ErrorCode { get; set; }
    }
}
