using System.Xml.Serialization;

namespace Mediator.Cms.IssuePin.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.request.IssuePinResponseVO")]
    public class SuccessResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; } = "";
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; } = "";
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; } = "";
        [XmlElement(ElementName = "cardHolderFullName")]
        public string CardHolderFullName { get; set; } = "";
        [XmlElement(ElementName = "pin1")]
        public string Pin1 { get; set; } = "";
        [XmlElement(ElementName = "pin2")]
        public string Pin2 { get; set; } = "";
        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; } = "";
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; } = "";
        [XmlElement(ElementName = "authorityId")]
        public string AuthorityId { get; set; } = "";
    }
}
