using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.GetListOTPCards
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardWithOTPInfoVO")]
    public class CardWithOTPInfoVO
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "pin1ValidationType")]
        public long Pin1ValidationType { get; set; }
        [XmlElement(ElementName = "pin2ValidationType")]
        public long Pin2ValidationType { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "pin2State")]
        public string Pin2State { get; set; }
    }

    [XmlRoot(ElementName = "cards")]
    public class Cards
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardWithOTPInfoVO")]
        public List<CardWithOTPInfoVO> CardWithOTPInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardWithOTPInfoListVO")]
    public class CardWithOTPInfoListVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cards")]
        public Cards Cards { get; set; }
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