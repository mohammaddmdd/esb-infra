using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.MerchantReport
{
    public class GetTransactionByRefIdAndDateResponse
    {
        public int AccState { get; set; }// = reportResult[0].GetType().GetProperty("accState").GetValue(reportResult[0], null).ToSafeString().ToSafeInt(),
        public Boolean AccStateSpecified { get; set; }//= reportResult[0].GetType().GetProperty("accStateSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public int ActionCode { get; set; }//= reportResult[0].GetType().GetProperty("actionCode").GetValue(reportResult[0], null).ToSafeString().ToSafeInt(),
        public Boolean ActionCodeSpecified { get; set; }//= reportResult[0].GetType().GetProperty("actionCodeSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public int Amount { get; set; }//= reportResult[0].GetType().GetProperty("amount").GetValue(reportResult[0], null).ToSafeString().ToSafeInt(),
        public Boolean AmountSpecified { get; set; }//= reportResult[0].GetType().GetProperty("amountSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public string AppPan { get; set; }//= reportResult[0].GetType().GetProperty("app_pan").GetValue(reportResult[0], null).ToSafeString(),
        public string BillID { get; set; }//= reportResult[0].GetType().GetProperty("billID").GetValue(reportResult[0], null).ToSafeString(),
        public string BillPaymentID { get; set; }//= reportResult[0].GetType().GetProperty("billPaymentID").GetValue(reportResult[0], null).ToSafeString(),
        public string CardPanHash { get; set; }//= reportResult[0].GetType().GetProperty("cardPanHash").GetValue(reportResult[0], null).ToSafeString(),
        public string InvoiceDate { get; set; }//= reportResult[0].GetType().GetProperty("invoice_date").GetValue(reportResult[0], null).ToSafeString(),
        public string InvoiceNumber { get; set; }//= reportResult[0].GetType().GetProperty("invoice_number").GetValue(reportResult[0], null).ToSafeString(),
        public string RefrenceId { get; set; }//= reportResult[0].GetType().GetProperty("refrenceId").GetValue(reportResult[0], null).ToSafeString(),
        public string RsCode { get; set; }//= reportResult[0].GetType().GetProperty("rsCode").GetValue(reportResult[0], null).ToSafeString(),
        public string SequenceCounter { get; set; }//= reportResult[0].GetType().GetProperty("sequenceCounter").GetValue(reportResult[0], null).ToSafeString(),
        public string SettleDate { get; set; }//= reportResult[0].GetType().GetProperty("settle_date").GetValue(reportResult[0], null).ToSafeString(),
        public int TerminalID { get; set; }//= reportResult[0].GetType().GetProperty("terminalID").GetValue(reportResult[0], null).ToSafeString().ToSafeInt(),
        public Boolean TerminalIDSpecified { get; set; }//= reportResult[0].GetType().GetProperty("terminalIDSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public int TerminalType { get; set; }//= reportResult[0].GetType().GetProperty("terminalType").GetValue(reportResult[0], null).ToSafeString().ToSafeInt(),
        public Boolean TerminalTypeSpecified { get; set; }//= reportResult[0].GetType().GetProperty("terminalTypeSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public int TotalAmount { get; set; }//= reportResult[0].GetType().GetProperty("totalAmount").GetValue(reportResult[0], null).ToSafeString().ToSafeInt(),
        public Boolean TotalAmountSpecified { get; set; }//= reportResult[0].GetType().GetProperty("totalAmountSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public Decimal TotalFee { get; set; }//= reportResult[0].GetType().GetProperty("totalFee").GetValue(reportResult[0], null).ToSafeString().ToSafeDecimal(),
        public Boolean TotalFeeSpecified { get; set; }//= reportResult[0].GetType().GetProperty("totalFeeSpecified").GetValue(reportResult[0], null).ToSafeString().ToSafeBool(),
        public string TransactionDatePr { get; set; }//= reportResult[0].GetType().GetProperty("transactionDatePr").GetValue(reportResult[0], null).ToSafeString(),
        public Boolean Enabled { get; set; }//= reportResult[0].GetType().GetProperty("enabled").GetValue(reportResult[0], null).ToSafeBool(),
        public string OrganizationCode { get; set; }//= reportResult[0].GetType().GetProperty("organizationCode").GetValue(reportResult[0], null).ToSafeString(),
        public string OrganizationName { get; set; }//= reportResult[0].GetType().GetProperty("organizationName").GetValue(reportResult[0], null).ToSafeString(),
        public string ClearingState { get; set; }//= reportResult[0].GetType().GetProperty("clearingState")?.GetValue(reportResult[0], null).ToSafeString(),
    }
}
