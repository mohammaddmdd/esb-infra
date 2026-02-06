using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Fanap.IPG.Common
{
    public class TerminalTransactionCriticalResult
    {
        public TerminalTransactionCriticalResult()
        {

        }

        public TerminalTransactionCriticalResult(object item)
        {
            AccState = item.GetType().GetProperty("accState").GetValue(item, null).ToSafeString().ToSafeInt();
            AccStateSpecified = item.GetType().GetProperty("accStateSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            ActionCode = item.GetType().GetProperty("actionCode").GetValue(item, null).ToSafeString().ToSafeInt();
            ActionCodeSpecified = item.GetType().GetProperty("actionCodeSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            Amount = item.GetType().GetProperty("amount").GetValue(item, null).ToSafeString().ToSafeInt();
            AmountSpecified = item.GetType().GetProperty("amountSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            AppPan = item.GetType().GetProperty("app_pan").GetValue(item, null).ToSafeString();
            BillID = item.GetType().GetProperty("billID").GetValue(item, null).ToSafeString();
            BillPaymentID = item.GetType().GetProperty("billPaymentID").GetValue(item, null).ToSafeString();
            CardPanHash = item.GetType().GetProperty("cardPanHash").GetValue(item, null).ToSafeString();
            InvoiceDate = item.GetType().GetProperty("invoice_date").GetValue(item, null).ToSafeString();
            InvoiceNumber = item.GetType().GetProperty("invoice_number").GetValue(item, null).ToSafeString();
            RefrenceId = item.GetType().GetProperty("refrenceId").GetValue(item, null).ToSafeString();
            RsCode = item.GetType().GetProperty("rsCode").GetValue(item, null).ToSafeString();
            SequenceCounter = item.GetType().GetProperty("sequenceCounter").GetValue(item, null).ToSafeString();
            SettleDate = item.GetType().GetProperty("settle_date").GetValue(item, null).ToSafeString();
            TerminalID = item.GetType().GetProperty("terminalID").GetValue(item, null).ToSafeString().ToSafeInt();
            TerminalIDSpecified = item.GetType().GetProperty("terminalIDSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            TerminalType = item.GetType().GetProperty("terminalType").GetValue(item, null).ToSafeString().ToSafeInt();
            TerminalTypeSpecified = item.GetType().GetProperty("terminalTypeSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            TotalAmount = item.GetType().GetProperty("totalAmount").GetValue(item, null).ToSafeString().ToSafeInt();
            TotalAmountSpecified = item.GetType().GetProperty("totalAmountSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            TotalFee = item.GetType().GetProperty("totalFee").GetValue(item, null).ToSafeString().ToSafeDecimal();
            TotalFeeSpecified = item.GetType().GetProperty("totalFeeSpecified").GetValue(item, null).ToSafeString().ToSafeBool();
            TransactionDatePr = item.GetType().GetProperty("transactionDatePr").GetValue(item, null).ToSafeString();
            Enabled = item.GetType().GetProperty("enabled").GetValue(item, null).ToSafeBool();
            OrganizationCode = item.GetType().GetProperty("organizationCode").GetValue(item, null).ToSafeString();
            OrganizationName = item.GetType().GetProperty("organizationName").GetValue(item, null).ToSafeString();
            PIDN = item.GetType().GetProperty("identifiedData").GetValue(item, null).ToSafeString();
            ShaparakSettleDate= item.GetType().GetProperty("shaparakSettleDate").GetValue(item, null).ToSafeString();
            TrxState= item.GetType().GetProperty("trxState").GetValue(item, null).ToSafeString().ToSafeBool() ? "موفق" :"ناموفق";

        }
        public int AccState { get; set; }
        public Boolean AccStateSpecified { get; set; }
        public int ActionCode { get; set; }
        public Boolean ActionCodeSpecified { get; set; }
        public decimal Amount { get; set; }
        public Boolean AmountSpecified { get; set; }
        public string AppPan { get; set; }
        public string BillID { get; set; }
        public string BillPaymentID { get; set; }
        public string CardPanHash { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceNumber { get; set; }
        public string RefrenceId { get; set; }
        public string RsCode { get; set; }
        public string SequenceCounter { get; set; }
        public string SettleDate { get; set; }
        public int TerminalID { get; set; }
        public Boolean TerminalIDSpecified { get; set; }
        public int TerminalType { get; set; }
        public Boolean TerminalTypeSpecified { get; set; }
        public decimal TotalAmount { get; set; }
        public Boolean TotalAmountSpecified { get; set; }
        public decimal TotalFee { get; set; }
        public Boolean TotalFeeSpecified { get; set; }
        public string TransactionDatePr { get; set; }
        public bool Enabled { get; set; }
        public string OrganizationCode { get; set; }
        public string OrganizationName { get; set; }

        public string PIDN { get; set; }//its  identifiedData  in switch
        public string IdentifiedData { get; set; }
        public string TrxState{ get; set; }
        public string ShaparakSettleDate{ get; set; }
    }
}
