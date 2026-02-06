using System.Collections.Generic;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.IssueTransactions
{
    public class IssueTransaction : BaseTransactionModel
    {
        public string SourceAccountNumber { get; set; }
        public string DocNumber { get; set; }
        public long TotalAmount { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string DestinationTransferInfoList { get; set; }
        public string SecondDocNumber { get; set; }
        public string TransactionCode { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string Branch { get; set; }
        public string MetaData { get; set; }
        public string ErrorCode { get; set; }
        public virtual List<IssueTransactionDetail> IssueTransactionDetails { get; set; }
        public string TransferType { get; set; }
    }
}
