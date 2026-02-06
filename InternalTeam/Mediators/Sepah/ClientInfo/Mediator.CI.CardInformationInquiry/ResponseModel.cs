using System.Collections.Generic;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Cms;

namespace Mediator.CI.CardInformationInquiry
{
    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public string SubsidiaryAccountNumber { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardInfoVO")]
    public class CardInfoVO : CmsBaseResponseObject
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "customerFullName")]
        public string CustomerFullName { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }
        [XmlElement(ElementName = "mainAccountNumber")]
        public string MainAccountNumber { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "nin")]
        public string Nin { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "mobile")]
        public string Mobile { get; set; }
        [XmlElement(ElementName = "cardType")]
        public string CardType { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public List<SubsidiaryAccountNumbers> SubsidiaryAccountNumbers { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO : CmsBaseResponseObject
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}
