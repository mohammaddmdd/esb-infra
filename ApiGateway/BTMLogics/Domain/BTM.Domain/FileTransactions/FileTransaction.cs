using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.FileTransactions
{
    public class FileTransaction : BaseTransactionModel
    {
        public string TransactionId { get; set; }
        public string FileUniqueIdentifier { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string SenderDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string TransactionCode { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }
}

