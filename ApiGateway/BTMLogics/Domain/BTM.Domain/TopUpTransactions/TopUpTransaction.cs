using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.TopUpTransactions
{
    public class TopUpTransaction : BaseTransactionModel
    {
        public string RefillTransactionId { get; set; }
        public string Amount { get; set; }
        public string MobileNumber { get; set; }
        public string TransactionDate { get; set; }
        public string ChargeType { get; set; }
        public string TerminalType { get; set; }
        public string TerminalName { get; set; }
        public string ErrorCode { get; set; }
        //for Topup RayanMehr
        public string EchargeId { get; set; }
        public string UserTid { get; set; }
        public string ReferenceId { get; set; }

    }
}
