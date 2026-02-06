using System.Xml.Serialization;

namespace Mediator.In.Cms.CancelMacnaCodeForIssueSecondaryCard.Models
{
    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.macna.CancelMacnaForIssueSecondaryCardResponseVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; } 
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "macnaCode")]
        public string MacnaCode { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }
    }
}
