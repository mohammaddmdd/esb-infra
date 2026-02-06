using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.OpeningLongTermDepositTransactions
{
    public class OpeningLongTermDepositTransaction : BaseTransactionModel
    {
        public string CustomerNumber { get; set; }
        public string DeposType { get; set; }
        public string SourceDeposit { get; set; }
        public string DestDeposit { get; set; }
        public string Amount { get; set; }
        public string PayaTransactionId { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }
        public string ErrorCode { get; set; }
        public string MetaData { get; set; }
    }
}
