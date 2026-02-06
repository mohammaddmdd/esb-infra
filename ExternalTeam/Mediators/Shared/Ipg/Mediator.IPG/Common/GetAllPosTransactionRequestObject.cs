using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common
{

    //public int RequestKind { get; set; }
    //public int TerminalCode { get; set; }
    //public int MerchantCode { get; set; }
    //public string StartDate { get; set; }
    //public string EndDate { get; set; }
    //public string Sign { get; set; }
    public class GetAllPosTransactionRequestObject : BaseMerchantReport
    {
        public string MinAmount { get; set; }
        public string MaxAmount { get; set; }
        public string DesBankID { get; set; }
        public string CardPan { get; set; }
        public Boolean IncludeShaparakResStatus { get; set; }
        public string FromSettleDt { get; set; }
        public string ToSettleDt { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool HasAllTerminals { get; set; }
    }
    public class GetCommisionRequestObject : BaseMerchantReport
    {
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public string BankBin { get; set; }
        public string CardNumber { get; set; }
        //public Boolean XmlRequested { get; set; }
        public string SettleDatefrom { get; set; }
        public string SettleDateTo { get; set; }
        public int TerminalType { get; set; }
        public int Action { get; set; }
        public Boolean IncludeShaparakStatus { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool HasAllTerminals { get; set; }
    }
    public class GetInvoiceBydateRequestObject : BaseMerchantReport
    {

        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public int Action { get; set; }
        //public string ResultType { get; set; }
        //public bool XmlRequested { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool HasAllTerminals { get; set; }
    }
    public class BillInquiryRequestObject 
    {
        public string BillId { get; set; }
        public string PayId { get; set; }
        public int TerminalCode { get; set; }
        public int MerchantCode { get; set; }
        //public string Sign { get;set;}
        //public int RequestKind{ get;set;}

    }
    public class GetAllPosTransactionResponseObject
    {
        public string ReferenceNumber { get; set; }
        public string SeqCounter { get; set; }
        public string TransactionDate { get; set; }
        public string TotalFee { get; set; }
        public string TotalAmount { get; set; }
        public string Amount { get; set; }
        public string CardNumber { get; set; }
        public string TerminalType { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string TerminalID { get; set; }
        public string SettleDate { get; set; }
        public string CardHash { get; set; }
        public string ShaparakResStatus { get; set; }
        public int AccState { get; set; }
        public int ID { get; set; }
        public Boolean Enabled { get; set; }

        public string PIDN { get; set; }
    }

    public class BillPursuitByDateRequestObject : BaseMerchantReport
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public decimal FromAmount { get; set; }
        public decimal ToAmount { get; set; }
        //public bool XmlRequested { get; set; }
        //public string ResultType { get; set; }
        public bool HasAllTerminals { get; set; }


    }
    public class GetInvoiceStateRequestObject
    {
        public int TerminalCode { get; set; }
        public int MerchantCode { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string TimeStamp { get; set; }
    }

    public class GetSpecificTransactionByRefIdAndDateRequestObject
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ShaparakReferenceNumber { get; set; }
        public int TerminalCode { get; set; }
        public int MerchantCode { get; set; }
        public bool HasAllTerminals { get; set; }
    }


    public class GetTransactionWithOrgAndDate : BaseMerchantReport
    {
        public string OrganizationCode { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public bool HasAllTerminals { get; set; }
    }
    public class GetTransactionByRefIdAndDateRequestObject: BaseMerchantReport
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ShaparakReferenceNumber { get; set; }

    }


}
