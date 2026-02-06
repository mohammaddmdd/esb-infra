using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCustomerCardsList.Models
{

    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
    public class CardVO
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "state")]
        public int State { get; set; }
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
        [XmlElement(ElementName = "hotCardRequestSrc")]
        public string HotCardRequestSrc { get; set; }
        [XmlElement(ElementName = "readyToDeliver")]
        public bool ReadyToDeliver { get; set; }
        [XmlElement(ElementName = "hasPhysicalCard")]
        public string HasPhysicalCard { get; set; }
        [XmlElement(ElementName = "cardType")]
        public string CardType { get; set; }
        [XmlElement(ElementName = "changeStateCause")]
        public string ChangeStateCause { get; set; }
        [XmlElement(ElementName = "cardHolderFullName")]
        public string CardHolderFullName { get; set; }
        [XmlElement(ElementName = "cardOwnerFullName")]
        public string CardOwnerFullName { get; set; }
        [XmlElement(ElementName = "physicalCardState")]
        public string PhysicalCardState { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }
        [XmlElement(ElementName = "providerType")]
        public string ProviderType { get; set; }
        [XmlElement(ElementName = "cardHolderNameOnCard")]
        public string CardHolderNameOnCard { get; set; }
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
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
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

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
    }
}