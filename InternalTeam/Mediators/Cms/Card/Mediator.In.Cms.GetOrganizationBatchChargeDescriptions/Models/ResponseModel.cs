using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Models
{

    [XmlRoot(ElementName = "date")]
    public class Date
    {
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBonCardChargeDescVO")]
    public class OrganizationBonCardChargeDescVO {
[XmlElement(ElementName = "id")]
    public string Id { get; set; }
    [XmlElement(ElementName = "amount")]
    public string Amount { get; set; }
    [XmlElement(ElementName = "personnelCode")]
    public string PersonnelCode { get; set; }
    [XmlElement(ElementName = "routingAccountTypeId")]
    public string RoutingAccountTypeId { get; set; }
    [XmlElement(ElementName = "cardPAN")]
    public string CardPAN { get; set; }
    [XmlElement(ElementName = "reversed")]
    public string Reversed { get; set; }
    [XmlElement(ElementName = "date")]
    public Date Date { get; set; }
    [XmlElement(ElementName = "openToBuy")]
    public string OpenToBuy { get; set; }
    [XmlElement(ElementName = "trxNumber")]
    public string TrxNumber { get; set; }
}

[XmlRoot(ElementName = "bonCardChargeDescVOList")]
public class BonCardChargeDescVOList
{
    [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBonCardChargeDescVO")]
    public List<OrganizationBonCardChargeDescVO> OrganizationBonCardChargeDescVO { get; set; }
}

[XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBatchChargeDescReport")]
public class ResponseModel {
    [XmlElement(ElementName = "rsCode")]
    public string RsCode { get; set; }
    [XmlElement(ElementName = "serviceRsCode")]
    public string ServiceRsCode { get; set; }
    [XmlElement(ElementName = "serviceRsCodeString")]
    public string ServiceRsCodeString { get; set; }
    [XmlElement(ElementName = "inputData")]
    public string InputData { get; set; }
    [XmlElement(ElementName = "message")]
    public string Message { get; set; }
    [XmlElement(ElementName = "coreRSCode")]
    public string CoreRSCode { get; set; }
    [XmlElement(ElementName = "bonCardChargeDescVOList")]
    public BonCardChargeDescVOList BonCardChargeDescVOList { get; set; }
    [XmlElement(ElementName = "organizationName")]
    public string OrganizationName { get; set; }
    [XmlElement(ElementName = "routingAccountTypeId")]
    public string RoutingAccountTypeId { get; set; }
}



}
