using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CashingChequeTransactions
{
    public class CashingChequeTransaction : BaseTransactionModel
    {
        public string ErrorCode { get; set; }
        public string SayadId { get; set; }
        public string HolderIban { get; set; }
        public string DepositNumber { get; set; }
        public string DueDate { get; set; }
        public string Amount { get; set; }
        public string MetaData { get; set; }
    }
}
