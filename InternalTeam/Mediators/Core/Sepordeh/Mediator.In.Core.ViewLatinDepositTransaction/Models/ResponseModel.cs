using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.ViewLatinDepositTransaction.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.LatinTransactionLogInfoVO")]
    public class LatinTransactionLogInfoVO
    {
        [XmlElement(ElementName = "debtorAmount")]
        public string DebtorAmount { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "balance")]
        public string Balance { get; set; }
        [XmlElement(ElementName = "transactionAmount")]
        public string TransactionAmount { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "time")]
        public string Time { get; set; }
        [XmlElement(ElementName = "voucherNumber")]
        public string VoucherNumber { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "chequeNumbers")]
        public string ChequeNumbers { get; set; }
        [XmlElement(ElementName = "transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }
    }

    [XmlRoot(ElementName = "logs")]
    public class Logs
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.LatinTransactionLogInfoVO")]
        public List<LatinTransactionLogInfoVO> LatinTransactionLogInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.LatinDepositTransactionInfoVO")]
    public class LatinDepositTransactionInfoVO
    {
        [XmlElement(ElementName = "bankName")]
        public string BankName { get; set; }
        [XmlElement(ElementName = "reportDate")]
        public string ReportDate { get; set; }
        [XmlElement(ElementName = "reportTime")]
        public string ReportTime { get; set; }
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "reportTitle")]
        public string ReportTitle { get; set; }
        [XmlElement(ElementName = "fromDate")]
        public string FromDate { get; set; }
        [XmlElement(ElementName = "toDate")]
        public string ToDate { get; set; }
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "depositStatus")]
        public string DepositStatus { get; set; }
        [XmlElement(ElementName = "periodInitAmount")]
        public string PeriodInitAmount { get; set; }
        [XmlElement(ElementName = "periodEndAmount")]
        public string PeriodEndAmount { get; set; }
        [XmlElement(ElementName = "periodAvgAmount")]
        public string PeriodAvgAmount { get; set; }
        [XmlElement(ElementName = "blockAmount")]
        public string BlockAmount { get; set; }
        [XmlElement(ElementName = "sumCreditor")]
        public string SumCreditor { get; set; }
        [XmlElement(ElementName = "sumDebtor")]
        public string SumDebtor { get; set; }
        [XmlElement(ElementName = "teller")]
        public string Teller { get; set; }
        [XmlElement(ElementName = "logs")]
        public Logs Logs { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

}

