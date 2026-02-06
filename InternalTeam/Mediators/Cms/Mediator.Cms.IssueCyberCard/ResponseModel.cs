using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.Cms.IssueCyberCard
{
    public interface IResponse
    {
        string RsCode { get; set; }
        string InputData { get; set; }
        string Message { get; set; }
        string CoreRSCode { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CyberCardInfoVO")]
    public class ResponseModel : IResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cardPAN")]
        public string CardPan { get; set; }
        [XmlElement(ElementName = "cvv2")]
        public string Cvv2 { get; set; }
        [XmlElement(ElementName = "expDate")]
        public string ExpDate { get; set; }

    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel : IResponse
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

