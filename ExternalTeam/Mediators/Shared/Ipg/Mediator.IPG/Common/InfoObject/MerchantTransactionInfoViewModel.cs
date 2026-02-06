using System;

namespace Fanap.IPG.Common.InfoObject
{
    public class MerchantTransactionInfoViewModel
    {
        public string TerminalId { get; set; }
        public Int64 MerchantId { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string Amount { get; set; }
        public string TransactionDate { get; set; }
        public string SeqCounter { get; set; }
        public string ReferenceNumber { get; set; }
        public string TerminalType { get; set; }
        public int RsCode { get; set; }
        public string Price { get; set; }
        public string MerchantName { get; set; }
        public string GroupName { get; set; }
        public string GroupId { get; set; }
        public string CardNumber { get; set; }
        public string HashedCardNumber { get; set; }
        public string TotalAmount { get; set; }
        public string TotalFee { get; set; }
        public bool Enabled { get; set; }


        public string TrxState { get; set; }
        public string ShaparakSettleDate{ get; set; }
    }


    public class MerchantTransactionInfoModel
    {
        public string sequenceCounter { get; set; }
        public string refrenceId { get; set; }
        public string actionCode { get; set; }
        public string transactionDatePr { get; set; }
        public string amount { get; set; }
        public string totalAmount { get; set; }
        public string totalFee { get; set; }
        public string terminalType { get; set; }
        public string app_pan { get; set; }
        public string settle_date { get; set; }
        public string invoice_date { get; set; }
        public string invoice_number { get; set; }
        public string cardPanHash { get; set; }
        public string TerminalID { get; set; }
        public string billID { get; set; }
        public string billPaymentID { get; set; }
        public string rsCode { get; set; }
        public string field63 { get; set; }
        public string accState { get; set; }
        public string merchantId { get; set; }
        public string enabled { get; set; }

        public Boolean trxState { get; set; }
        public string shaparakSettleDate{ get; set; }

    }

}


//"sequenceCounter"   :"6553",
//"refrenceId"        :"141171712493",
//"actionCode"        :1003,
//"transactionDatePr" :"1397/04/03 11:28:41",
//"amount"            :200000,
//"totalAmount"       :200000,
//"totalFee"          :0,
//"terminalType"      :14,
//"app_pan"           :"502229******3420",
//"settle_date"       :"1397/04/03 11:30:15",
//"invoice_date"      :null,
//"invoice_number"    :null,
//"cardPanHash"       :"a7fe478ffe3d5aa667be27ccbca2cb2927252edc6e7e8e99dba7e17eec8bd67b",
//"TerminalID"        :444,
//"billID"            :null,
//"billPaymentID"     :null,
//"rsCode"            :"1",
//"field63"           :null,
//"accState"          :4
