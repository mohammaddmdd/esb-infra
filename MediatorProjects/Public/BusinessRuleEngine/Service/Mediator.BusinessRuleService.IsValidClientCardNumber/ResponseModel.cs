using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.BusinessRuleService.IsValidClientCardNumber
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
    public class CardVO
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "readyToDeliver")]
        public string ReadyToDeliver { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
    }

    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "cardVOs")]
    public class CardVOs
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
        public List<CardVO> CardVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardsOfCustomerVO")]
    public class CardsOfCustomerVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "cardVOs")]
        public CardVOs CardVOs { get; set; }
    }

    [XmlRoot(ElementName = "cardsOfCustomerVOs")]
    public class CardsOfCustomerVOs
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardsOfCustomerVO")]
        public CardsOfCustomerVO CardsOfCustomerVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardsOfCustomerListVO")]
    public class CardsOfCustomerListVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cardsOfCustomerVOs")]
        public CardsOfCustomerVOs CardsOfCustomerVOs { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }

}