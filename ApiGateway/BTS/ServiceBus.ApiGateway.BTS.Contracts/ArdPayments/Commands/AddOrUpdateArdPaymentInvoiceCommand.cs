using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Commands
{
    public class AddOrUpdateArdPaymentInvoiceCommand
    {
        public string TransactionId { get; set; }
        public int InvoiceId { get; set; }
        public int ClientId { get; set; }
        public long Amount { get; set; }
        public string ClientTimeStamp { get; set; }
        public string RedirectAddress { get; set; }
        public string SrcAccNo { get; set; }
        public string DestAccList { get; set; }
        public string EscrowAccNo { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public short TransferState { get; set; }
        public string DocNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ClientName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int Version { get; set; }
        public string TokenId { get; set; }
        public string SourceComment { get; set; }
        public string EscrowComment { get; set; }
        public int TransactionTimeout { get; set; }//seconds
        public DateTime TokenExpDate { get; set; }
        public short? OldState { get; set; }
        public List<ArdPaymentDocumentItem> DocumentItemList { get; set; }
        //public List<ArdPaymentDocumentItem> ArdPaymentInvoiceItems
        //{
        //    set
        //    {
        //        if (value != null && value.Any())
        //            DocumentItemList = value;
        //    }
        //}

        //todo: remove  - probably for cancell
        //public bool IsInvoiceCancelValid()
        //{
        //    return
        //        //TransferState == (short)ArdInvoiceTransferState.TransferFailed || reverse with system
        //        TransferState == (short)ArdInvoiceTransferState.TransferVerified ||
        //        TransferState == (short)ArdInvoiceTransferState.VerifyPending ||
        //        TransferState == (short)ArdInvoiceTransferState.TransferFromEscrowToDestFailed;
        //}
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
