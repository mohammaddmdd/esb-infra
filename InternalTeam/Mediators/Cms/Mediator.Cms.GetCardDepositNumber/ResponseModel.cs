using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCardDepositNumber
{
    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardDepositsVO")]
    public class CardDepositsVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public List<SubsidiaryAccountNumbers> SubsidiaryAccountNumbers { get; set; }
    }
}
