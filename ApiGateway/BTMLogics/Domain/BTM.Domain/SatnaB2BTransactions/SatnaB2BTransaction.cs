using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.SatnaB2BTransactions
{
    public class SatnaB2BTransaction : BaseTransactionModel
    {
        public string MoneySourceAccount { get; set; }
        public string Amount { get; set; }
        public string DestBankCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string Branch { get; set; }
        public bool? IsNewSatna { get; set; } 

    }
}
