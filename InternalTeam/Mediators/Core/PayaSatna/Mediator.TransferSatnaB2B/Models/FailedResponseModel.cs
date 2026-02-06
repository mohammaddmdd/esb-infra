using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.TransferSatnaB2B.Models

{
    [XmlRoot(ElementName = "currencyVO")]
    public class CurrencyVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencyISOCode")]
        public string CurrencyISOCode { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
    }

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
        public Entry Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO
    {

        [XmlElement(ElementName = "currencyVO")]
        public CurrencyVO CurrencyVO { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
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
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
    }
}

