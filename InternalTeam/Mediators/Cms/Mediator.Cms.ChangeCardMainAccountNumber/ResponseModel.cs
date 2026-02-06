using System.Xml.Serialization;

namespace Mediator.Cms.ChangeCardMainAccountNumber
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
    }
}
