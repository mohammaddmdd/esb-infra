using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Cms.GetCardAllDepositNumber.Models
{

    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardDepositsVO")]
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
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
    }
}

