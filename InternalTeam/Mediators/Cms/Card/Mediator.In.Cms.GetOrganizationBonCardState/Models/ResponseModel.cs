
using System.Xml.Serialization;

namespace Mediator.In.Cms.GetOrganizationBonCardState.Models
{

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBonCard")]
    public class ResponseModel {
    [XmlElement(ElementName = "rsCode")]
    public string RsCode { get; set; }
    [XmlElement(ElementName = "inputData")]
    public string InputData { get; set; }
    [XmlElement(ElementName = "message")]
    public string Message { get; set; }
    [XmlElement(ElementName = "coreRSCode")]
    public string CoreRSCode { get; set; }
    [XmlElement(ElementName = "cardPAN")]
    public string CardPAN { get; set; }
    [XmlElement(ElementName = "cardHolderFullName")]
    public string CardHolderFullName { get; set; }
    [XmlElement(ElementName = "cardHolderPersonnelNo")]
    public string CardHolderPersonnelNo { get; set; }
    [XmlElement(ElementName = "issueDate")]
    public string IssueDate { get; set; }
    [XmlElement(ElementName = "cardState")]
    public string CardState { get; set; }
}


}
