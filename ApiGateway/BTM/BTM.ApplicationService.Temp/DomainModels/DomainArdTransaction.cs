using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainArdTransaction
    {
        public string InvoiceId { get; set; }
        public int ClientId { get; set; }
        public long Amount { get; set; }
        public string DocNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ErrorCode { get; set; }
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }
        public ArdInvoiceTransferState TransferState { get; set; }
        public string SrcAccNo { get; set; }
        public string DestAccList { get; set; }
        public string EscrowAccNo { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string Message { get; set; }
        public string ClientName { get; set; }
        public string TokenId { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public List<ArdPaymentDocumentItem> DocumentItemList { get; set; }
        public int Version { get; set; }
        public string EndPointAddress { get; set; }
    }

    public class ArdPaymentDocumentItem
    {
        public string DestinationAccountNumber { get; set; }
        public string DestinationComment { get; set; }
        public long Amount { get; set; }
        public string EscrowAccountNumber { get; set; }
        public string EscrowComment { get; set; }
        public string PaymentId { get; set; }
    }
}
