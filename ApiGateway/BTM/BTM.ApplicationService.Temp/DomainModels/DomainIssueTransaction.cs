using BTM.Domain.IssueTransactions;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainIssueTransaction
    {
        public string InvoiceId { get; set; }
        public int ClientId { get; set; }
        public long Amount { get; set; }
        public string DocNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }    
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }
        public string SrcAccNo { get; set; }
        public string DestAccList { get; set; }
        public string EscrowAccNo { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string ClientName { get; set; }
        public string TokenId { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public int DataKind { get; set; }
        public string DataKindName { get; set; }
        public string Branch { get; set; }
        public string MetaData { get; set; }
        public List<IssueTransactionDetail> IssueTransactionDetails { get; set; }
        public string EndPointAddress { get; set; }
        public string TransferType { get; set; }
    }
}
