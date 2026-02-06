using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.CommissionTransactions
{
    public class CommissionTransaction : BaseTransactionModel
    {
        public string DocumentitemType { get; set; }
        public string DocumentitemValue { get; set; }
        public string CommissionCode { get; set; }
        public string ReceiveOrReverse { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public string MetaData { get; set; }
        public bool? ReturnOnlyCommissionAmount { get; set; }
    }
}
