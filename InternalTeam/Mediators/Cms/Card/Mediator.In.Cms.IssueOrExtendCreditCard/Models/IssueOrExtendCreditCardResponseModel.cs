using System.Xml.Serialization;

namespace Mediator.In.Cms.IssueOrExtendCreditCard.Models
{
    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.card.IssueOrExtendCreditCardResponseVO")]
    public class IssueOrExtendCreditCardResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cardAccountState")]
        public string CardAccountState { get; set; }
    }
}