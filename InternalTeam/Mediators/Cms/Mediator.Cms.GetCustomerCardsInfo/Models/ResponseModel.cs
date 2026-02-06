using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;


namespace Mediator.Cms.GetCustomerCardsInfo
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
    public class CardVO
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "cvv2")]
        public string Cvv2 { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "hasPin3")]
        public bool HasPin3 { get; set; }
        [XmlElement(ElementName = "pin2State")]
        public string Pin2State { get; set; }
        [XmlElement(ElementName = "pin3ExpireDate")]
        public string Pin3ExpireDate { get; set; }
        [XmlElement(ElementName = "hotCardRequestSrc")]
        public string HotCardRequestSrc { get; set; }
        [XmlElement(ElementName = "pin1ValidationType")]
        public string Pin1ValidationType { get; set; }
        [XmlElement(ElementName = "pin2ValidationType")]
        public string Pin2ValidationType { get; set; }
        [XmlElement(ElementName = "supportQRCode")]
        public bool SupportQRCode { get; set; }
        [XmlElement(ElementName = "readyToDeliver")]
        public bool ReadyToDeliver { get; set; }
        [XmlElement(ElementName = "hasPhysicalCard")]
        public bool HasPhysicalCard { get; set; }
        [XmlElement(ElementName = "cardType")]
        public string CardType { get; set; }
        [XmlElement(ElementName = "changeStateCause")]
        public string ChangeStateCause { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
        [XmlElement(ElementName = "cardAccountCreditType")]
        public string CardAccountCreditType { get; set; }
        [XmlElement(ElementName = "physicalCardState")]
        public string PhysicalCardState { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }

        [XmlElement(ElementName = "providerType")]
        public string ProviderType { get; set; }
    }

    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "cards")]
    public class Cards
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
        public List<CardVO> CardVO { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardListVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cards")]
        public Cards Cards { get; set; }
    }

}


