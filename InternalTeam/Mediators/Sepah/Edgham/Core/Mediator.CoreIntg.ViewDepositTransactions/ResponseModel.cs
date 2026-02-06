using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.ViewDepositTransactions
{
    public class ViewDepositTransactionsResponse
    {
        [Description("تاریخ تراکنش")]
        public string TransactionDate { get; set; }
        [Description("ساعت تراکنش")]
        public string TransactionTime { get; set; }
        [Description("کد تراکنش")]
        public string TransactionCode { get; set; }
        [Description("شرح کد تراکنش")]
        public string TransactionCodeDescription { get; set; }
        [Description("شعبه انجام دهنده تراکنش")]
        public string BranchCode { get; set; }
        [Description("شماره ترتیب تراکنش")]
        public string TransactionSequenceNumber { get; set; }
        [Description("مبلغ بستانکار")]
        public long CreditorAmount { get; set; }
        [Description("مبلغ بدهکار")]
        public long DebtorAmount { get; set; }
        [Description("مانده حساب")]
        public long Amount { get; set; }
        [Description("شرح دلخواه تراکنش ")]
        public string Description { get; set; }
        [Description("شماره پیگیری شتاب")]
        public string ShetabReferenceNumber { get; set; }
        [Description("شماره کارت مبدا")]
        public string OriginCardNumber { get; set; }
        [Description("شماره کارت مقصد")]
        public string DestinationCardNumber { get; set; }
        [Description("شناسه پرداخت")]
        public string TransferMoneyBillNumber { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositLogVO")]
    public class DepositLogVO
    {
        [XmlElement(ElementName = "userName")]
        public string UserName { get; set; }
        [XmlElement(ElementName = "debtorAmount")]
        public string DebtorAmount { get; set; }
        [XmlElement(ElementName = "creditorAmount")]
        public string CreditorAmount { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "machineIP")]
        public string MachineIP { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "eventTypeName")]
        public string EventTypeName { get; set; }
        [XmlElement(ElementName = "transactionAmount")]
        public string TransactionAmount { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "time")]
        public string Time { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "userCode")]
        public string UserCode { get; set; }
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        //[XmlElement(ElementName = "otherValues")]
        //public Map<String, String> otherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "logs")]
    public class Log
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositLogVO")]
        public List<DepositLogVO> DepositLogVOs { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositTransactionLogs")]
    public class Response : GeneralVO
    {
        [XmlElement(ElementName = "logs")]
        public Log Logs { get; set; }
        [XmlElement(ElementName = "uid")]
        public string Uid { get; set; }
    }
}
