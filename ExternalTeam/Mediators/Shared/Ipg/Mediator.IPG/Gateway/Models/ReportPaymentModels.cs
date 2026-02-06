using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IPG.Gateway.Models
{
   


        
    public class TrxPaymentHelper
    {
        public string CardNumber { get; set; }
        public int ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public int SeqCounter { get; set; }
        public bool? IsSuccess { get; set; }
        public decimal Amount { get; set; }
        public long InvoiceUID { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public int? VerificationState { get; set; }
        public string MerchantName { get; set; }
        public string MaskedCardNumber { get; set; }
        public int? MTerminalTyp { get; set; }
    }

    internal class TrxCyberCardHelper
    {
        public int ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public int SeqCounter { get; set; }
        public string CardNumber { get; set; }
        public int? MTerminalTyp { get; set; }
        public string DesDepositNumber { get; set; }
        public decimal Amount { get; set; }
        public string DesDepositName { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string MaskedCardNumber { get; set; }
        public string CyberCardNumber { get; set; }
        public string Cvv2 { get; set; }
        public string ExpDate { get; set; }
        public string Name { get; set; }
        public int? Action { get; set; }
        public bool? IsSuccess { get; set; }
    }
    public class TrxTransferHelper
    {
        public int ID { get; set; }
        public int ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public int SeqCounter { get; set; }
        public string CardNumber { get; set; }
        public int? MTerminalTyp { get; set; }
        public string DesDepositNumber { get; set; }
        public decimal Amount { get; set; }
        public string DesDepositName { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string MaskedCardNumber { get; set; }
        public bool? IsSuccess { get; set; }
        public string DesCardNumber { get; set; }
        public string DesCardName { get; set; }
        public string UnqReferenceNumber { get; set; }
    }
    internal class TrxChargeHelper
    {
        public string ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public int SeqCounter { get; set; }
        public decimal Amount { get; set; }
        public string CardNumber { get; set; }
        public int? MTerminalTyp { get; set; }
        public int? TransKind { get; set; }
        public string CardPin { get; set; }
        public decimal? CardRealAmount { get; set; }
        public string CardSerial { get; set; }
        public string Mobile { get; set; }
        public string MaskedCardNumber { get; set; }
        public decimal CardAmount { get; set; }
        public int? ModernTerminal { get; set; }
        public string RealCardNumber { get; set; }
        public int? Transkind { get; set; }
        public object ID { get; set; }
        public int? Company { get; set; }
        public bool? IsSuccess { get; set; }
        public string UnqReferenceNumber { get; set; }

        //public string HashedCardNumber { get; set; }
        //public int? VerificationState { get; set; }
    }
    internal class TrxPayOrderHelper
    {
        public int ReferenceNumber { get; set; }
        public System.DateTime TransactionDate { get; set; }
        public System.Nullable<long> InvoiceUID { get; set; }
        public System.Nullable<int> TransKind { get; set; }
        public System.Nullable<bool> IsSuccess { get; set; }
        public string CardNumber { get; set; }
        public string Data { get; set; }
        public int SeqCounter { get; set; }
        public decimal Amount { get; set; }
        public string ClientIP { get; set; }
        public System.Nullable<int> Result { get; set; }
        public System.Nullable<int> MTerminalTyp { get; set; }
        public System.Nullable<int> TermID { get; set; }
        public string UnqReferenceNumber { get; set; }
        public string TransactionId { get; set; }
        public string MaskedCardNumber { get; set; }
        public string HashedCardNumber { get; set; }

        public string DesCardNumber { get; set; }
        public string DesCardName { get; set; }
        public string TransferToDesc { get; set; }
        public string TransferFromDesc { get; set; }
    }
    internal class TrxBillHelper
    {
        public string ReferenceNumber { get; set; }
        public System.DateTime TransactionDate { get; set; }
        public System.Nullable<long> InvoiceUID { get; set; }
        public System.Nullable<int> TransKind { get; set; }
        public System.Nullable<bool> IsSuccess { get; set; }
        public string CardNumber { get; set; }
        public string Data { get; set; }
        public int SeqCounter { get; set; }
        public decimal Amount { get; set; }
        public string ClientIP { get; set; }
        public System.Nullable<int> Result { get; set; }
        public System.Nullable<int> MTerminalTyp { get; set; }
        public System.Nullable<int> TermID { get; set; }
        public string UnqReferenceNumber { get; set; }
        public string TransactionId { get; set; }
        public string MaskedCardNumber { get; set; }
        public string HashedCardNumber { get; set; }

        public string DesCardNumber { get; set; }
        public string DesCardName { get; set; }
        public string TransferToDesc { get; set; }
        public string TransferFromDesc { get; set; }
        public string BillIdentification { get; set; }
        public string PaymentIdentification { get; set; }
        //public int VerificationState { get; set; }
        //public int MTerminalType { get; set; }
    }

    
    
}