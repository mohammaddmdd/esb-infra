using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.GetOrganizationBonCards.Models
{
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute("com.fanap.cms.service.valueobjects.OrganizationBonCardsVO", Namespace = "", IsNullable = false)]

    public class ResponseModel
    {

        public string rsCode { get; set; }
        public string inputData { get; set; }
        public string message { get; set; }
        public string coreRSCode { get; set; }
        [System.Xml.Serialization.XmlArrayItemAttribute("com.fanap.cms.service.valueobjects.OrganizationBonCard", IsNullable = false)]
        public List<bonCards> bonCards { get; set; }
        public string organizationName { get; set; }
        public string organizationId { get; set; }
    }
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class bonCards
    {

        public string message { get; set; }
        public string coreRSCode { get; set; }
        public string cardPAN { get; set; }
        public string cardHolderFullName { get; set; }
        public string cardHolderPersonnelNo { get; set; }
        public string issueDate { get; set; }
        public int cardState { get; set; }
        public string openToBuy { get; set; }

        [XmlElement(ElementName = "routingAccountVOS")]
        public RoutingAccountVOS RoutingAccountVOS { get; set; }
    }

    [XmlRoot(ElementName = "routingAccountVOS")]
    public class RoutingAccountVOS
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.RoutingAccountVO")]
        public List<RoutingAccountVO> RoutingAccountVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.RoutingAccountVO")]
    public class RoutingAccountVO
    {
        [XmlElement(ElementName = "desc")]
        public string Desc { get; set; }

        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }

        [XmlElement(ElementName = "openToBuy")]
        public string OpenToBuy { get; set; }
    }
}
