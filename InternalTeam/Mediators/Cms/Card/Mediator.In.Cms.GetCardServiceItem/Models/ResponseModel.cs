using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Cms.GetCardServiceItem.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO")]
    public class CardServiceTransactionLimitVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "amountOrCount")]
        public string AmountOrCount { get; set; }
        [XmlElement(ElementName = "cycleCount")]
        public string CycleCount { get; set; }
        [XmlElement(ElementName = "currencyDesc")]
        public string CurrencyDesc { get; set; }
        [XmlElement(ElementName = "valueOfOnUs")]
        public string ValueOfOnUs { get; set; }
        [XmlElement(ElementName = "cycle")]
        public string Cycle { get; set; }
        [XmlElement(ElementName = "currency")]
        public string Currency { get; set; }
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "ifxTypeFilters")]
        public string IfxTypeFilters { get; set; }
        [XmlElement(ElementName = "terminalTypeFilters")]
        public string TerminalTypeFilters { get; set; }
        [XmlElement(ElementName = "applyTransactionFilter")]
        public bool ApplyTransactionFilter { get; set; }

        [XmlElement(ElementName = "applyPinValidationTypeFilter")]
        public bool ApplyPinValidationTypeFilter { get; set; }

        [XmlElement(ElementName = "isAllowedPinValidation")]
        public bool IsAllowedPinValidation { get; set; }

        [XmlElement(ElementName = "pinValidationTypeFilter")]
        public string PinValidationTypeFilter { get; set; }
    }

    [XmlRoot(ElementName = "cardServices")]
    public class CardServices
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardServiceTransactionLimitVO")]
        public List<CardServiceTransactionLimitVO> CardServiceTransactionLimitVO { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardServiceTransactionLimitList")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "serviceRsCode")]
        public string ServiceRsCode { get; set; }
        [XmlElement(ElementName = "serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cardServices")]
        public CardServices CardServices { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "serviceRsCode")]
        public string ServiceRsCode { get; set; }
        [XmlElement(ElementName = "serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }

}

