using System.Xml.Serialization;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.SendEMVTokenActivationCodeResponseVO")]
    public class Response
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "trace")]
        public long Trace { get; set; }

        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }

        [XmlElement(ElementName = "uniqueReference")]
        public string UniqueReference { get; set; }             
    }   
}
