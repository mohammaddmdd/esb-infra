using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.GetStatementByAccountNumber
{

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
        public string GetValue(string key)
        {
            return Entry.FirstOrDefault(e => e.String.Count == 2 && e.String?.FirstOrDefault()?.ToLower() == key.ToLower())?.String?.LastOrDefault() ?? string.Empty;
        }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO")]
    public class ViewDepositTransactionsInfoVO
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "balanceAmount")]
        public string BalanceAmount { get; set; }
        [XmlElement(ElementName = "bed")]
        public string Bed { get; set; }
        [XmlElement(ElementName = "bes")]
        public string Bes { get; set; }
        [XmlElement(ElementName = "transactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "transactionTime")]
        public string TransactionTime { get; set; }
        [XmlElement(ElementName = "transactionDescriptionCode")]
        public string TransactionDescriptionCode { get; set; }
        [XmlElement(ElementName = "sideNationalCode")]
        public string SideNationalCode { get; set; }
        [XmlElement(ElementName = "docNumber")]
        public string DocNumber { get; set; }
        [XmlElement(ElementName = "operatorCode")]
        public string OperatorCode { get; set; }
        [XmlElement(ElementName = "specialNumber")]
        public string SpecialNumber { get; set; }
        [XmlElement(ElementName = "optionalDescription")]
        public string OptionalDescription { get; set; }
        [XmlElement(ElementName = "eventTypeName")]
        public string EventTypeName { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.ViewDepositTransactionsInfoVO")]
        public List<ViewDepositTransactionsInfoVO> ViewDepositTransactionsInfoVOList { get; set; }
    }

}
